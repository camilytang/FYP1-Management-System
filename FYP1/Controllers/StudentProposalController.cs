using FYP1.Data;
using FYP1.Models;
using FYP1.Models.Enums;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FYP1.Controllers
{
  [Route("Student")]
  public class StudentProposalController : Controller
  {
    private readonly FYP1DbContext _context;
    private readonly ILogger<StudentProposalController> _logger;

    public StudentProposalController(FYP1DbContext context, ILogger<StudentProposalController> logger)
    {
      _context = context;
      _logger = logger;
    }

    // GET: Student/Proposal
    [Route("Proposal")]
    public IActionResult Index(string searchTerm, string supervisorApprovalStatusFilter)
    {
      var studentIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
      if (studentIdClaim == null) return Unauthorized();

      int studentId = int.Parse(studentIdClaim.Value);

      // Ensure the student has an approved agreement with a supervisor
      var latestAgreement = _context.Agreements
          .Where(a => a.StudentId == studentId)
          .OrderByDescending(a => a.AgtApprovalDate)
          .FirstOrDefault();

      bool canAddProposal = false;

      // If the student has an agreement and the agreement is approved with a supervisor assigned
      if (latestAgreement != null && latestAgreement.AgtApproveStatus == ApprovalStatus.Approved && latestAgreement.SupervisorId > 0)
      {
        // Fetch the latest proposal for the student
        var latestProposal = _context.Proposals
            .Include(p => p.EvaluatingProposals)     // Include evaluating proposals to get comments and status
            .ThenInclude(ep => ep.Evaluator)         // Include Evaluator details (name)
            .Where(p => p.StudentId == studentId && !p.ProposalIsWithdrawn)
            .OrderByDescending(p => p.ProposalDateTime)
            .FirstOrDefault();  // Get the most recent proposal

        // Now check the conditions for adding a proposal based on the proposal status
        if (latestProposal != null)
        {
          // If supervisor rejected, allow adding a proposal
          if (latestProposal.SupervisorApprovalStatus == ApprovalStatus.Rejected)
          {
            canAddProposal = true;
          }
          // If supervisor approved, check the evaluator's status
          else if (latestProposal.SupervisorApprovalStatus == ApprovalStatus.Approved)
          {
            // Check if any evaluator's status is not 'Accepted'
            canAddProposal = latestProposal.EvaluatingProposals
                .Any(ep => ep.EvaluationApproveStatus != ProposalStatus.Accepted);
          }
          // If supervisor status is Pending, don't allow adding proposal
          else if (latestProposal.SupervisorApprovalStatus == ApprovalStatus.Pending)
          {
            canAddProposal = false;
          }
        }
        else
        {
          // If no proposal exists yet, allow adding the first proposal
          canAddProposal = true;
        }
      }
      else
      {
        // Disable adding proposal if there's no approved agreement or no supervisor assigned
        canAddProposal = false;
      }

      // Set the flag in ViewBag to control whether the "Add Proposal" button is enabled
      ViewBag.CanAddProposal = canAddProposal;

      // Fetch proposals for the current student to display
      var proposalsQuery = _context.Proposals
          .Include(p => p.EvaluatingProposals)
              .ThenInclude(ep => ep.Evaluator)
          .Include(p => p.AssigningEvaluators) // <--- Add this line to include assigned evaluators
              .ThenInclude(ae => ae.Evaluator) // To get evaluator names if needed from AssigningEvaluator
          .Where(p => p.StudentId == studentId && !p.ProposalIsWithdrawn)
          .OrderByDescending(p => p.ProposalDateTime)
          .AsQueryable();

      // Apply search filter (if provided)
      if (!string.IsNullOrEmpty(searchTerm))
      {
        proposalsQuery = proposalsQuery.Where(p => p.ProposalTitle.Contains(searchTerm) || p.ProposalSvComment.Contains(searchTerm));
      }

      // Apply SupervisorApprovalStatus filter (if provided)
      if (!string.IsNullOrEmpty(supervisorApprovalStatusFilter))
      {
        ApprovalStatus status;
        if (Enum.TryParse(supervisorApprovalStatusFilter, out status))
        {
          proposalsQuery = proposalsQuery.Where(p => p.SupervisorApprovalStatus == status);
        }
      }

      var proposals = proposalsQuery.ToList();

      // Store filter values in ViewBag to persist them in the form
      ViewBag.SearchTerm = searchTerm;
      ViewBag.SupervisorApprovalStatusFilter = supervisorApprovalStatusFilter;

      return View("~/Views/Student/Proposal.cshtml", proposals);
    }


    // GET: Student/ProposalAdd
    [Route("ProposalAdd")]
    public IActionResult ProposalAdd()
    {
      var studentIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
      if (studentIdClaim == null) return Unauthorized();

      int studentId = int.Parse(studentIdClaim.Value);

      var supervisorSelection = _context.SelectingSupervisors
          .Where(s => s.StudentId == studentId && s.SelectionApproveStatus == ApprovalStatus.Approved)
          .OrderByDescending(s => s.SelectionDateTime)
          .FirstOrDefault();

      if (supervisorSelection == null)
      {
        TempData["SuccessMessage"] = "You must have an approved supervisor before submitting a proposal.";
        return RedirectToAction("Index");
      }

      var viewModel = new ProposalAddViewModel
      {
        SupervisorId = supervisorSelection.SupervisorId,
        StudentId = studentId,
        Domains = _context.Domains.Where(d => d.DomainIsEnabled).ToList(),
        // Populate ProposalIdeaOptions with dropdown values
        ProposalIdeaOptions = new List<SelectListItem>
        {
            new SelectListItem { Text = "My own idea", Value = "My own idea" },
            new SelectListItem { Text = "Proposed by the supervisor", Value = "Proposed by the supervisor" }
        }
      };

      return View("~/Views/Student/ProposalAdd.cshtml", viewModel);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("ProposalAdd")]
    public async Task<IActionResult> ProposalAdd(ProposalAddViewModel model)
    {
      _logger.LogInformation("POST /Student/ProposalAdd called.");

      if (!ModelState.IsValid)
      {
        _logger.LogWarning("ModelState is invalid.");
        foreach (var key in ModelState.Keys)
        {
          var errors = ModelState[key].Errors;
          foreach (var error in errors)
          {
            _logger.LogWarning($"Field '{key}' error: {error.ErrorMessage}");
          }
        }

        model.Domains = _context.Domains.Where(d => d.DomainIsEnabled).ToList();
        TempData["ErrorMessage"] = "Form validation failed.";
        return View("~/Views/Student/ProposalAdd.cshtml", model);
      }

      int studentId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value);
      _logger.LogInformation($"Student ID: {studentId}");

      var supervisorSelection = _context.SelectingSupervisors
          .Where(s => s.StudentId == studentId && s.SelectionApproveStatus == ApprovalStatus.Approved)
          .OrderByDescending(s => s.SelectionDateTime)
          .FirstOrDefault();

      if (supervisorSelection == null)
      {
        _logger.LogWarning("No approved supervisor found for student.");
        ModelState.AddModelError("", "No approved supervisor found.");
        model.Domains = _context.Domains.Where(d => d.DomainIsEnabled).ToList();
        return View("~/Views/Student/ProposalAdd.cshtml", model);
      }

      var proposal = new Proposal
      {
        ProposalTitle = model.ProposalTitle,
        ProposalIdea = model.ProposalIdea,
        ProposalProbBg = model.ProposalProbBg,
        ProposalObjectives = model.ProposalObjectives,
        ProposalScopes = model.ProposalScopes,
        ProposalSoftware = model.ProposalSoftware,
        ProposalHardware = model.ProposalHardware,
        ProposalTechnology = model.ProposalTechnology,
        ProposalNetwork = model.ProposalNetwork,
        ProposalSecurity = model.ProposalSecurity,
        ProposalProjArea = model.ProposalProjArea,
        DomainId = model.DomainId,
        StudentId = studentId,
        SupervisorId = supervisorSelection.SupervisorId,
        ProposalDateTime = DateTime.Now,
        SupervisorApprovalStatus = ApprovalStatus.Pending
      };

      _context.Proposals.Add(proposal);
      await _context.SaveChangesAsync();

      _logger.LogInformation("Proposal saved successfully.");
      TempData["SuccessMessage"] = "Proposal added successfully!";
      return RedirectToAction("Index");
    }


    // POST: Student/ProposalUpload
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("ProposalUpload")]
    public async Task<IActionResult> ProposalUpload(IFormFile proposalFile, int DomainId, string ProposalTitle)
    {
      var studentIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
      if (studentIdClaim == null) return Unauthorized();

      int studentId = int.Parse(studentIdClaim.Value);
      var student = _context.Students.FirstOrDefault(s => s.StudentId == studentId);
      if (student == null) return NotFound("Student not found.");

      var supervisorSelection = _context.SelectingSupervisors
        .Where(s => s.StudentId == studentId && s.SelectionApproveStatus == ApprovalStatus.Approved)
        .OrderByDescending(s => s.SelectionDateTime)
        .FirstOrDefault();

      if (supervisorSelection == null)
      {
        TempData["SuccessMessage"] = "You must have an approved supervisor before uploading.";
        return RedirectToAction("ProposalAdd");
      }

      if (proposalFile == null || proposalFile.Length == 0)
      {
        TempData["SuccessMessage"] = "No file selected.";
        return RedirectToAction("ProposalAdd");
      }

      var allowedExtensions = new[] { ".pdf", ".docx" };
      var extension = Path.GetExtension(proposalFile.FileName).ToLower();

      if (!allowedExtensions.Contains(extension))
      {
        TempData["SuccessMessage"] = "Only .pdf or .docx files are allowed.";
        return RedirectToAction("ProposalAdd");
      }

      string matricNo = student.StudentMatricsNo;
      if (string.IsNullOrEmpty(matricNo))
        return BadRequest("Student Matric No is missing.");

      string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", "uploads", $"student_{matricNo}", "proposal");
      Directory.CreateDirectory(folderPath);

      string fileName = proposalFile.FileName;
      string fullPath = Path.Combine(folderPath, fileName);
      string relativePath = Path.Combine("files", "uploads", $"student_{matricNo}", "proposal", fileName);
      relativePath = relativePath.Replace("\\", "/");

      try
      {
        using var stream = new FileStream(fullPath, FileMode.Create);
        await proposalFile.CopyToAsync(stream);
      }
      catch (Exception ex)
      {
        return StatusCode(500, $"File save error: {ex.Message}");
      }

      // Save to database
      var proposal = new Proposal
      {
        ProposalTitle = ProposalTitle,
        ProposalPath = relativePath,
        ProposalDateTime = DateTime.Now,
        StudentId = studentId,
        SupervisorId = supervisorSelection.SupervisorId,
        DomainId = DomainId,
        SupervisorApprovalStatus = ApprovalStatus.Pending
      };

      _context.Proposals.Add(proposal);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Proposal uploaded and saved successfully.";
      return RedirectToAction("Index");
    }

    [Route("ProposalView/{id}")]
    public IActionResult ProposalView(int id)
    {
      var proposal = _context.Proposals
          .Include(p => p.Student)          // Include student info
          .Include(p => p.Domain)           // Include domain info
          .Include(p => p.AssigningEvaluators)   // Include assigning evaluators
              .ThenInclude(a => a.Evaluator) // Include evaluator details (name)
          .Include(p => p.EvaluatingProposals)   // Include evaluating proposals (comments and statuses)
          .FirstOrDefault(p => p.ProposalId == id);

      if (proposal == null) return NotFound();

      // Fetch evaluators and their evaluations
      var evaluators = proposal.AssigningEvaluators.ToList();
      var evaluator1 = evaluators.ElementAtOrDefault(0);
      var evaluator2 = evaluators.ElementAtOrDefault(1);

      // Fetch evaluation details (comments and status) for each evaluator
      var evaluator1Evaluation = proposal.EvaluatingProposals.FirstOrDefault(ep => ep.EvaluatorId == evaluator1?.EvaluatorId);
      var evaluator2Evaluation = proposal.EvaluatingProposals.FirstOrDefault(ep => ep.EvaluatorId == evaluator2?.EvaluatorId);

      // Map the proposal data to a view model
      var viewModel = new ProposalApprovalViewModel
      {
        ProposalId = proposal.ProposalId,
        ProposalTitle = proposal.ProposalTitle,
        ProposalIdea = proposal.ProposalIdea,
        ProposalProbBg = proposal.ProposalProbBg,
        ProposalObjectives = proposal.ProposalObjectives,
        ProposalScopes = proposal.ProposalScopes,
        ProposalSoftware = proposal.ProposalSoftware,
        ProposalHardware = proposal.ProposalHardware,
        ProposalTechnology = proposal.ProposalTechnology,
        ProposalNetwork = proposal.ProposalNetwork,
        ProposalSecurity = proposal.ProposalSecurity,
        ProposalProjArea = proposal.ProposalProjArea,
        UploadedProposalFilePath = proposal.ProposalPath,  // Make sure to pass the correct path
        ProposalDateTime = proposal.ProposalDateTime,

        // Supervisor info
        SupervisorApprovalStatus = proposal.SupervisorApprovalStatus,
        SupervisorComment = proposal.ProposalSvComment, // Pass the Supervisor comment here

        // Domain and Student info
        Domain = proposal.Domain,
        Student = proposal.Student,

        // Evaluators
        Evaluator1Name = evaluator1?.Evaluator?.StaffName,
        Evaluator2Name = evaluator2?.Evaluator?.StaffName,
        Evaluator1Comment = evaluator1Evaluation?.EvaluatorComment ?? "No comments yet",
        Evaluator2Comment = evaluator2Evaluation?.EvaluatorComment ?? "No comments yet",
        Evaluator1Status = evaluator1Evaluation?.EvaluationApproveStatus ?? ProposalStatus.Pending,
        Evaluator2Status = evaluator2Evaluation?.EvaluationApproveStatus ?? ProposalStatus.Pending,

        // Available evaluators (if needed for assignment)
        AvailableEvaluators = _context.Staffs
                .Where(s => s.StaffIsLecturer)  // Assuming evaluators are lecturers
                .Select(s => new SelectListItem
                {
                  Value = s.StaffId.ToString(),
                  Text = s.StaffName
                }).ToList(),

        AssigningEvaluators = evaluators,  // The evaluators already assigned to the proposal
        EvaluatingProposals = proposal.EvaluatingProposals  // Evaluation data
      };
      _logger.LogInformation($"ProposalSvComment: {viewModel.SupervisorComment}");

      // Pass the view model to the view
      return View("~/Views/Student/ProposalView.cshtml", viewModel);
    }


    [HttpGet("ProposalEdit/{id}")]
    public IActionResult ProposalEdit(int id)
    {
      var proposal = _context.Proposals
          .Include(p => p.Domain) // Include related Domain data
          .FirstOrDefault(p => p.ProposalId == id);

      if (proposal == null)
        return NotFound();

      var viewModel = new ProposalAddViewModel
      {
        ProposalId = proposal.ProposalId,
        ProposalTitle = proposal.ProposalTitle,
        ProposalIdea = proposal.ProposalIdea,
        ProposalProbBg = proposal.ProposalProbBg,
        ProposalObjectives = proposal.ProposalObjectives,
        ProposalScopes = proposal.ProposalScopes,
        ProposalSoftware = proposal.ProposalSoftware,
        ProposalHardware = proposal.ProposalHardware,
        ProposalTechnology = proposal.ProposalTechnology,
        ProposalNetwork = proposal.ProposalNetwork,
        ProposalSecurity = proposal.ProposalSecurity,
        ProposalProjArea = proposal.ProposalProjArea,
        DomainId = proposal.DomainId,
        UploadedProposalFilePath = proposal.ProposalPath,
        UploadedProposalDateTime = proposal.ProposalDateTime,
        StudentId = proposal.StudentId,
        SupervisorId = proposal.SupervisorId,
        Domains = _context.Domains.Where(d => d.DomainIsEnabled).ToList(),
        // Populate ProposalIdeaOptions with dropdown values
        ProposalIdeaOptions = new List<SelectListItem>
        {
            new SelectListItem { Text = "My own idea", Value = "My own idea" },
            new SelectListItem { Text = "Proposed by the supervisor", Value = "Proposed by the supervisor" }
        }
      };

      return View("~/Views/Student/ProposalEdit.cshtml", viewModel);
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("ProposalEdit/{id}")]
    public async Task<IActionResult> ProposalEdit(ProposalAddViewModel model, IFormFile? proposalFile)
    {
      if (!ModelState.IsValid)
      {
        model.Domains = _context.Domains.ToList();
        return View(model);
      }

      var proposal = _context.Proposals.FirstOrDefault(p => p.ProposalId == model.ProposalId);

      if (proposal == null)
        return NotFound();

      // Update text fields
      proposal.ProposalTitle = model.ProposalTitle;
      proposal.ProposalIdea = model.ProposalIdea;
      proposal.ProposalProbBg = model.ProposalProbBg;
      proposal.ProposalObjectives = model.ProposalObjectives;
      proposal.ProposalScopes = model.ProposalScopes;
      proposal.ProposalSoftware = model.ProposalSoftware;
      proposal.ProposalHardware = model.ProposalHardware;
      proposal.ProposalTechnology = model.ProposalTechnology;
      proposal.ProposalNetwork = model.ProposalNetwork;
      proposal.ProposalSecurity = model.ProposalSecurity;
      proposal.ProposalProjArea = model.ProposalProjArea;
      proposal.DomainId = model.DomainId;

      // If new file is uploaded, replace the old one
      if (proposalFile != null && proposalFile.Length > 0)
      {
        var allowedExtensions = new[] { ".pdf", ".docx" };
        var ext = Path.GetExtension(proposalFile.FileName).ToLower();

        if (!allowedExtensions.Contains(ext))
        {
          ModelState.AddModelError("", "Only .pdf or .docx files are allowed.");
          model.Domains = _context.Domains.ToList();
          return View(model);
        }

        var student = _context.Students.FirstOrDefault(s => s.StudentId == proposal.StudentId);
        if (student == null)
          return BadRequest("Student not found.");

        string matricNo = student.StudentMatricsNo;
        string fileName = proposalFile.FileName;
        string relativePath = Path.Combine("files", "uploads", $"student_{matricNo}", "proposal", fileName);
        string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        // 🔥 Delete old file if it exists
        if (!string.IsNullOrEmpty(proposal.ProposalPath))
        {
          string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", proposal.ProposalPath);
          if (System.IO.File.Exists(oldPath))
          {
            try
            {
              System.IO.File.Delete(oldPath);
            }
            catch (Exception ex)
            {
              return StatusCode(500, "Failed to delete old file: " + ex.Message);
            }
          }
        }

        // Save new file
        try
        {
          using var stream = new FileStream(fullPath, FileMode.Create);
          await proposalFile.CopyToAsync(stream);
          proposal.ProposalPath = relativePath.Replace("\\", "/");
          proposal.ProposalDateTime = DateTime.Now;
        }
        catch (Exception ex)
        {
          return StatusCode(500, "Error saving new file: " + ex.Message);
        }
      }

      await _context.SaveChangesAsync();
      TempData["SuccessMessage"] = "Proposal updated successfully.";
      return RedirectToAction("Index");
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("ProposalWithdraw")]
    public IActionResult ProposalWithdraw(int id)
    {
      var proposal = _context.Proposals.FirstOrDefault(p => p.ProposalId == id);
      if (proposal == null) return NotFound();

      // Set it to withdrawn
      proposal.ProposalIsWithdrawn = true;
      _context.SaveChanges();

      TempData["SuccessMessage"] = "Proposal withdrawn successfully!";

      // Redirect to the ProposalWithdrawn action to display the withdrawn proposals
      return RedirectToAction("ProposalWithdrawn", "Student");
    }


[Route("ProposalWithdrawn")]
public IActionResult ProposalWithdrawn(string searchTerm, string supervisorApprovalStatusFilter)
{
    var studentIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
    if (studentIdClaim == null) return Unauthorized();

    int studentId = int.Parse(studentIdClaim.Value);

    // Start with the base query for withdrawn proposals
    var withdrawnProposals = _context.Proposals
        .Where(p => p.StudentId == studentId && p.ProposalIsWithdrawn == true)
        .AsQueryable();

    // Apply search filter (if provided)
    if (!string.IsNullOrEmpty(searchTerm))
    {
        withdrawnProposals = withdrawnProposals.Where(p => p.ProposalTitle.Contains(searchTerm) || p.ProposalSvComment.Contains(searchTerm));
    }

    // Apply SupervisorApprovalStatus filter (if provided)
    if (!string.IsNullOrEmpty(supervisorApprovalStatusFilter))
    {
        ApprovalStatus status;
        if (Enum.TryParse(supervisorApprovalStatusFilter, out status))
        {
            withdrawnProposals = withdrawnProposals.Where(p => p.SupervisorApprovalStatus == status);
        }
    }

    // Get the filtered list of withdrawn proposals
    var filteredProposals = withdrawnProposals.ToList();

    // Store filter values in ViewBag to persist them in the form
    ViewBag.SearchTerm = searchTerm;
    ViewBag.SupervisorApprovalStatusFilter = supervisorApprovalStatusFilter;

    return View("~/Views/Student/ProposalWithdrawn.cshtml", filteredProposals);
}


    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("ProposalRecover")]
    public IActionResult ProposalRecover(int id)
    {
      var proposal = _context.Proposals.FirstOrDefault(p => p.ProposalId == id);
      if (proposal == null) return NotFound();

      proposal.ProposalIsWithdrawn = false;
      _context.SaveChanges();

      TempData["SuccessMessage"] = "Proposal recovered successfully!";
      return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("SubmitForEvaluation/{id}")]
    public async Task<IActionResult> SubmitForEvaluation(int id)
    {
      var proposal = await _context.Proposals.FirstOrDefaultAsync(p => p.ProposalId == id);

      if (proposal == null)
      {
        return NotFound();
      }

      // Set the flag to indicate the proposal has been submitted for evaluation
      proposal.ProposalIsSubmittedEvaluation = true;

      // Save the changes
      _context.Update(proposal);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Proposal submitted for evaluation successfully!";
      return RedirectToAction("Index"); // Or wherever you want to redirect after submission
    }
  }
}

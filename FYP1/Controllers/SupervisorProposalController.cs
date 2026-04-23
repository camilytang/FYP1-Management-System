using FYP1.Data;
using FYP1.Models.Enums;
using FYP1.Models;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FYP1.Controllers
{
  [Route("Supervisor")]
  public class SupervisorProposalController : Controller
  {
    private readonly FYP1DbContext _context;
    public SupervisorProposalController(FYP1DbContext context)
    {
      _context = context;
    }

    [Route("Proposal")]
    public IActionResult Index(string searchTerm, string supervisorApprovalStatusFilter)
    {
      var supervisorIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
      if (supervisorIdClaim == null) return Unauthorized();

      int supervisorId = int.Parse(supervisorIdClaim.Value);

      // Get all supervisees with their latest approved agreement
      var supervisees = _context.Agreements
          .Where(a => a.SupervisorId == supervisorId && a.AgtApproveStatus == ApprovalStatus.Approved)
          .GroupBy(a => a.StudentId)
          .Select(g => g.OrderByDescending(a => a.AgtApprovalDate).First())
          .ToList();

      // Get the proposals for these supervisees, including their associated Student data
      var proposalsQuery = _context.Proposals
          .Include(p => p.Student)
             .Where(p => supervisees.Select(s => s.StudentId).Contains(p.StudentId) && !p.ProposalIsWithdrawn)
          .AsQueryable();

      // Apply search filter (if provided)
      if (!string.IsNullOrEmpty(searchTerm))
      {
        proposalsQuery = proposalsQuery.Where(p => p.ProposalTitle.Contains(searchTerm));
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

      // Pass filters to ViewBag to persist the filter values
      ViewBag.SearchTerm = searchTerm;
      ViewBag.SupervisorApprovalStatusFilter = supervisorApprovalStatusFilter;

      return View("~/Views/Supervisor/Proposal.cshtml", proposals);
    }


    [HttpGet]
    [Route("ProposalApproval/{id}")]
    public IActionResult ProposalApproval(int id)
    {
      var proposal = _context.Proposals
      .Include(p => p.Student)   // Include student information for reference
      .Include(p => p.Domain)    // Include domain data to access domain name
      .FirstOrDefault(p => p.ProposalId == id);

      if (proposal == null) return NotFound();

      // Dynamically create the SelectList from the enum
      var supervisorStatusOptions = Enum.GetValues(typeof(ApprovalStatus))
                                        .Cast<ApprovalStatus>()
                                        .Where(status => status != ApprovalStatus.Pending) // If you want to exclude Pending
                                        .Select(status => new SelectListItem
                                        {
                                          Value = status.ToString(),
                                          Text = status.ToString()
                                        })
                                        .ToList();


      // Prepare the ViewModel and pass it to the view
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
        UploadedProposalFilePath = proposal.ProposalPath,  // If a file was uploaded
        ProposalDateTime = proposal.ProposalDateTime,
        SupervisorApprovalStatus = proposal.SupervisorApprovalStatus,
        SupervisorComment = proposal.ProposalSvComment,
        Domain = proposal.Domain,
        Student = proposal.Student
      };

      return View("~/Views/Supervisor/ProposalApproval.cshtml", viewModel); // View where supervisor can change status and add comments
      }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("ProposalApproval/{id}")]
    public async Task<IActionResult> ProposalApproval(int id, ApprovalStatus supervisorApprovalStatus, string supervisorComment)
    {
      var proposal = await _context.Proposals
          .FirstOrDefaultAsync(p => p.ProposalId == id);

      if (proposal == null)
      {
        return NotFound();
      }

      // Update the supervisor's approval status and comment
      proposal.SupervisorApprovalStatus = supervisorApprovalStatus;
      proposal.ProposalSvComment = supervisorComment;

      _context.Update(proposal);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Proposal status and comment updated successfully.";
      return RedirectToAction("Index", new { id = proposal.ProposalId });
    }

    [HttpGet]
    [Route("ProposalView/{id}")]
    public IActionResult ProposalView(int id)
    {
      var proposal = _context.Proposals
          .Include(p => p.Student)
          .Include(p => p.Domain)
          .Include(p => p.AssigningEvaluators)
              .ThenInclude(ae => ae.Evaluator)
          .Include(p => p.EvaluatingProposals)
          .FirstOrDefault(p => p.ProposalId == id);

      if (proposal == null) return NotFound();

      // Fetch evaluators and their evaluations
      var evaluator1 = proposal.AssigningEvaluators.FirstOrDefault();
      var evaluator2 = proposal.AssigningEvaluators.ElementAtOrDefault(1);
      var evaluator1Evaluation = proposal.EvaluatingProposals.FirstOrDefault(ep => ep.EvaluatorId == evaluator1?.EvaluatorId);
      var evaluator2Evaluation = proposal.EvaluatingProposals.FirstOrDefault(ep => ep.EvaluatorId == evaluator2?.EvaluatorId);

      // Map proposal data to view model
      var viewModel = new ProposalApprovalViewModel
      {
        ProposalId = proposal.ProposalId,
        ProposalTitle = proposal.ProposalTitle,
        Domain = proposal.Domain,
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
        ProposalDateTime = proposal.ProposalDateTime,
        Student = proposal.Student,
        SupervisorApprovalStatus = proposal.SupervisorApprovalStatus,
        SupervisorComment = proposal.ProposalSvComment,
        UploadedProposalFilePath = proposal.ProposalPath,

        // Evaluator details
        Evaluator1Name = evaluator1?.Evaluator?.StaffName,
        Evaluator2Name = evaluator2?.Evaluator?.StaffName,
        Evaluator1Comment = evaluator1Evaluation?.EvaluatorComment ?? "No comments yet",
        Evaluator2Comment = evaluator2Evaluation?.EvaluatorComment ?? "No comments yet",
        Evaluator1Status = evaluator1Evaluation?.EvaluationApproveStatus ?? ProposalStatus.Pending,
        Evaluator2Status = evaluator2Evaluation?.EvaluationApproveStatus ?? ProposalStatus.Pending,

        AssigningEvaluators = proposal.AssigningEvaluators,
        EvaluatingProposals = proposal.EvaluatingProposals
      };

      return View("~/Views/Supervisor/ProposalView.cshtml", viewModel);
    }



    [HttpGet]
    [Route("ProposalEdit/{id}")]
    public IActionResult ProposalEdit(int id)
    {
      // Fetch the proposal and its related data (Student, Domain, etc.)
      var proposal = _context.Proposals
          .Include(p => p.Student)
          .Include(p => p.Domain)  // Ensure the Domain is included
          .FirstOrDefault(p => p.ProposalId == id);

      if (proposal == null)
      {
        return NotFound(); // If the proposal is not found, return 404
      }

      ViewBag.ApprovalStatuses = Enum.GetValues(typeof(ApprovalStatus))
    .Cast<ApprovalStatus>()
    .Where(s => s != ApprovalStatus.Pending)
    .Select(s => new SelectListItem
    {
      Value = s.ToString(),
      Text = s.ToString()
    });


      // Map the proposal data to the ProposalApprovalViewModel
      var viewModel = new ProposalApprovalViewModel
      {
        ProposalId = proposal.ProposalId,
        ProposalTitle = proposal.ProposalTitle,
        Domain = proposal.Domain,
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
        ProposalDateTime = proposal.ProposalDateTime,
        Student = proposal.Student,
        SupervisorApprovalStatus = proposal.SupervisorApprovalStatus,
        SupervisorComment = proposal.ProposalSvComment,
        UploadedProposalFilePath = proposal.ProposalPath
      };

      // Return the view with the proposal data
      return View("~/Views/Supervisor/ProposalEdit.cshtml", viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("ProposalEdit/{id}")]
    public IActionResult ProposalEdit(int id, ProposalApprovalViewModel model)
    {
      // Fetch the proposal by id
      var proposal = _context.Proposals
          .Include(p => p.Student)
          .Include(p => p.Domain)  // Ensure the Domain is included
          .FirstOrDefault(p => p.ProposalId == id);

      if (proposal == null)
      {
        return NotFound(); // If the proposal is not found, return 404
      }

      // Only update the supervisor's feedback
      proposal.SupervisorApprovalStatus = model.SupervisorApprovalStatus ?? ApprovalStatus.Pending;
      proposal.ProposalSvComment = model.SupervisorComment;

      // Save the changes to the database
      _context.Update(proposal);
      _context.SaveChanges();

      TempData["SuccessMessage"] = "Proposal updated successfully!";

      // Redirect to Proposal Details page
      return RedirectToAction("Index");
    }

  }
}

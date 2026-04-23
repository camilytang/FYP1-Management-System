using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FYP1.Data;
using FYP1.Models;
using FYP1.ViewModels;
using System.Security.Claims;
using FYP1.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FYP1.Controllers
{
  [Route("Evaluator")]
  public class EvaluatorProposalController : Controller
  {
    private readonly FYP1DbContext _context;

    public EvaluatorProposalController(FYP1DbContext context)
    {
      _context = context;
    }

    [Route("Proposal")]
    public async Task<IActionResult> Index(string searchTerm, string statusFilter)
    {
      var evaluatorId = User.FindFirstValue(ClaimTypes.NameIdentifier);

      if (evaluatorId == null)
      {
        return RedirectToAction("Index", "Login");
      }

      var evaluatorIdInt = int.Parse(evaluatorId);

      var assignedProposals = await _context.AssigningEvaluators
          .Where(a => a.EvaluatorId == evaluatorIdInt)
          .Include(a => a.Proposal)
          .Include(a => a.Evaluator)
          .ToListAsync();

      var evaluatorDetails = new List<EvaluatorProposalViewModel>();

      foreach (var assignment in assignedProposals)
      {
        var otherEvaluator = await _context.AssigningEvaluators
            .Where(a => a.ProposalId == assignment.ProposalId && a.EvaluatorId != evaluatorIdInt)
            .Include(a => a.Evaluator)
            .FirstOrDefaultAsync();

        if (otherEvaluator == null) continue;

        var evaluation = await _context.EvaluatingProposals
            .Where(e => e.ProposalId == assignment.ProposalId && e.EvaluatorId == evaluatorIdInt)
            .FirstOrDefaultAsync();

        var otherEvaluatorEvaluation = await _context.EvaluatingProposals
            .Where(e => e.ProposalId == assignment.ProposalId && e.EvaluatorId == otherEvaluator.EvaluatorId)
            .FirstOrDefaultAsync();

        var evaluatorComment = evaluation?.EvaluatorComment ?? "No comment yet";
        var evaluatorStatus = evaluation?.EvaluationApproveStatus ?? ProposalStatus.Pending;

        var otherEvaluatorComment = otherEvaluatorEvaluation?.EvaluatorComment ?? "No comment yet";
        var otherEvaluatorStatus = otherEvaluatorEvaluation?.EvaluationApproveStatus ?? ProposalStatus.Pending;

        var evaluatorProposalViewModel = new EvaluatorProposalViewModel
        {
          ProposalId = assignment.ProposalId,
          ProposalTitle = assignment.Proposal.ProposalTitle,
          OtherEvaluatorName = otherEvaluator.Evaluator?.StaffName,
          OtherEvaluatorComment = otherEvaluatorComment,
          OtherEvaluatorStatus = otherEvaluatorStatus,
          EvaluatorComment = evaluatorComment,
          EvaluatorStatus = evaluatorStatus
        };

        // Apply search filter if provided
        if (!string.IsNullOrEmpty(searchTerm) && !evaluatorProposalViewModel.ProposalTitle.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
        {
          continue; // Skip this proposal if it doesn't match the search term
        }

        // Apply status filter if provided
        if (!string.IsNullOrEmpty(statusFilter) && !evaluatorProposalViewModel.EvaluatorStatus.ToString().Equals(statusFilter, StringComparison.OrdinalIgnoreCase))
        {
          continue; // Skip this proposal if the status doesn't match the filter
        }

        evaluatorDetails.Add(evaluatorProposalViewModel);
      }

      // Sort the proposals by title or any other criteria you prefer
      evaluatorDetails = evaluatorDetails.OrderBy(e => e.ProposalTitle).ToList();

      // Pass the filters to ViewBag to persist them
      ViewBag.StatusFilter = statusFilter;
      ViewBag.SearchTerm = searchTerm;

      return View("~/Views/Evaluator/Proposal.cshtml", evaluatorDetails);
    }


    [Route("ProposalView/{id}")]
    public async Task<IActionResult> ProposalView(int id)
    {
      // Get the evaluator's ID from the logged-in user's claims
      var evaluatorId = User.FindFirstValue(ClaimTypes.NameIdentifier);

      if (evaluatorId == null)
      {
        return RedirectToAction("Index", "Login");
      }

      var evaluatorIdInt = int.Parse(evaluatorId);

      var proposal = await _context.Proposals
          .Include(p => p.Student)
          .Include(p => p.Supervisor)
          .Include(p => p.Domain)
          .Include(p => p.EvaluatingProposals)
              .ThenInclude(e => e.Evaluator)
          .FirstOrDefaultAsync(p => p.ProposalId == id);

      if (proposal == null)
      {
        return NotFound();
      }

      // Fetch evaluation details for this evaluator
      var evaluation = proposal.EvaluatingProposals
          .FirstOrDefault(e => e.EvaluatorId == evaluatorIdInt);

      // Fetch the evaluation details for the other evaluator (if needed)
      var otherEvaluator = proposal.EvaluatingProposals
          .FirstOrDefault(e => e.EvaluatorId != evaluatorIdInt);

      var evaluatorComment = evaluation?.EvaluatorComment ?? "No comment yet";
      var evaluatorStatus = evaluation?.EvaluationApproveStatus ?? ProposalStatus.Pending;

      var otherEvaluatorComment = otherEvaluator?.EvaluatorComment ?? "No comment yet";
      var otherEvaluatorStatus = otherEvaluator?.EvaluationApproveStatus ?? ProposalStatus.Pending;

      var evaluatorProposalViewModel = new EvaluatorProposalViewModel
      {
        ProposalId = proposal.ProposalId,
        ProposalTitle = proposal.ProposalTitle,
        StudentName = proposal.Student.StudentName,
        StudentMatricsNo = proposal.Student.StudentMatricsNo,
        StudentEmail = proposal.Student.StudentEmail,
        StudentTelNo = proposal.Student.StudentTelNo,
        SupervisorName = proposal.Supervisor.StaffName,
        SupervisorStaffNo = proposal.Supervisor.StaffIcNo,
        SupervisorEmail = proposal.Supervisor.StaffEmail,
        SupervisorTelNo = proposal.Supervisor.StaffTelNo,

        DomainName = proposal.Domain.DomainName,
        EvaluatorComment = evaluatorComment,
        EvaluatorStatus = evaluatorStatus,
        OtherEvaluatorName = otherEvaluator?.Evaluator?.StaffName,
        OtherEvaluatorComment = otherEvaluatorComment,
        OtherEvaluatorStatus = otherEvaluatorStatus,
        // Fill in additional proposal details
        UploadedProposalFilePath = proposal.ProposalPath,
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
        ProposalDateTime = proposal.ProposalDateTime
      };

      return View("~/Views/Evaluator/ProposalView.cshtml", evaluatorProposalViewModel);
    }

    [HttpGet]
    [Route("ProposalEvaluate/{id}")]
    public IActionResult ProposalEvaluate(int id)
    {
      var evaluatorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      if (evaluatorId == null)
      {
        return RedirectToAction("Index", "Login");
      }

      var evaluatorIdInt = int.Parse(evaluatorId);

      var proposal = _context.Proposals
          .Include(p => p.Student)
          .Include(p => p.Supervisor)
          .Include(p => p.Domain)
          .Include(p => p.EvaluatingProposals)
              .ThenInclude(e => e.Evaluator)
          .FirstOrDefault(p => p.ProposalId == id);

      if (proposal == null)
      {
        return NotFound();
      }

      var evaluator1 = proposal.EvaluatingProposals
          .FirstOrDefault(e => e.EvaluatorId == evaluatorIdInt);
      var evaluator2 = proposal.EvaluatingProposals
          .FirstOrDefault(e => e.EvaluatorId != evaluatorIdInt);

      // Build dropdown status list with display names
      var statusList = Enum.GetValues(typeof(ProposalStatus))
          .Cast<ProposalStatus>()
          .Where(status => status != ProposalStatus.Pending)  // Filter out 'Pending' if not needed
          .Select(status => new SelectListItem
          {
            Value = status.ToString(),
            Text = status.GetType()
                  .GetField(status.ToString())
                  ?.GetCustomAttributes(typeof(DisplayAttribute), false)
                  .Cast<DisplayAttribute>()
                  .FirstOrDefault()?.Name ?? status.ToString()
          });

      // Add default option on top
      var defaultOption = new SelectListItem
      {
        Value = "",
        Text = "--- Select Status ---",
        Disabled = true,
        Selected = true // Ensure this is selected by default
      };

      // Combine the default option with the rest of the status list
      var finalStatusList = new List<SelectListItem> { defaultOption };
      finalStatusList.AddRange(statusList); // Add the rest of the status list

      // Set the selected status correctly from evaluator1
      ViewBag.StatusList = finalStatusList;

      var viewModel = new EvaluatorProposalViewModel
      {
        ProposalId = proposal.ProposalId,
        ProposalTitle = proposal.ProposalTitle,
        StudentName = proposal.Student.StudentName,
        StudentMatricsNo = proposal.Student.StudentMatricsNo,
        SupervisorName = proposal.Supervisor.StaffName,
        DomainName = proposal.Domain.DomainName,
        EvaluatorComment = evaluator1?.EvaluatorComment,
        EvaluatorStatus = evaluator1?.EvaluationApproveStatus,
        OtherEvaluatorName = evaluator2?.Evaluator?.StaffName,
        OtherEvaluatorComment = evaluator2?.EvaluatorComment,
        OtherEvaluatorStatus = evaluator2?.EvaluationApproveStatus
      };

      return View("~/Views/Evaluator/ProposalEvaluate.cshtml", viewModel);
    }

    [HttpPost]
    [Route("ProposalEvaluatePost/{id}")]
    public IActionResult ProposalEvaluatePost(EvaluatorProposalViewModel model)
    {
      // Validate the form submission
      if (!ModelState.IsValid)
      {
        foreach (var key in ModelState.Keys)
        {
          var state = ModelState[key];
          if (state.Errors.Count > 0)
          {
            foreach (var error in state.Errors)
            {
              Console.WriteLine($"Error in {key}: {error.ErrorMessage}");
            }
          }
        }

        return View("~/Views/Evaluator/ProposalEvaluate.cshtml", model);
      }

      // Get the evaluator's ID from the logged-in user's claims
      var evaluatorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var evaluatorIdInt = int.Parse(evaluatorId);

      // Check if this evaluator has already submitted their evaluation for this proposal
      var evaluation = _context.EvaluatingProposals
          .FirstOrDefault(e => e.ProposalId == model.ProposalId && e.EvaluatorId == evaluatorIdInt);

      // If the evaluation exists, update the comment and status
      if (evaluation != null)
      {
        evaluation.EvaluatorComment = model.EvaluatorComment;
        evaluation.EvaluationApproveStatus = model.EvaluatorStatus ?? ProposalStatus.Pending;
        _context.Update(evaluation);
      }
      else
      {
        // If no evaluation exists, create a new one
        var newEvaluation = new EvaluatingProposal
        {
          ProposalId = model.ProposalId,
          EvaluatorId = evaluatorIdInt,
          EvaluatorComment = model.EvaluatorComment,
          EvaluationApproveStatus = model.EvaluatorStatus ?? ProposalStatus.Pending,
          EvaluatorDateTime = DateTime.Now
        };

        _context.Add(newEvaluation);
      }

      // Save changes to the database
      _context.SaveChanges();

      // Provide feedback to the user
      TempData["SuccessMessage"] = "Your evaluation has been submitted successfully.";
      return RedirectToAction("Index");  // Redirect to the index or another appropriate page
    }

  }
}

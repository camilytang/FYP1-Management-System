using Microsoft.AspNetCore.Mvc;
using FYP1.Models;
using FYP1.ViewModels;
using FYP1.Data;
using System.Security.Claims;
using FYP1.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FYP1.Controllers
{
  [Route("Student")]
  public class StudentController : Controller
  {
    private readonly FYP1DbContext _context;

    // Constructor
    public StudentController(FYP1DbContext context) => _context = context;

    [Route("Home")]
    public async Task<IActionResult> Index()
    {
      var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

      if (string.IsNullOrEmpty(userIdString))
      {
        TempData["ErrorMessage"] = "Please log in to access your dashboard.";
        return RedirectToAction("Index", "Login");
      }

      if (!int.TryParse(userIdString, out int currentStudentId))
      {
        TempData["ErrorMessage"] = "Invalid user ID format. Please log in again.";
        return RedirectToAction("Index", "Login");
      }

      // Fetch proposals for the logged-in student only
      var studentProposals = await _context.Proposals
          .Where(p => p.StudentId == currentStudentId && !p.ProposalIsWithdrawn)
          .Include(p => p.AssigningEvaluators)
              .ThenInclude(ae => ae.Evaluator)
          .Include(p => p.EvaluatingProposals)
              .ThenInclude(ep => ep.Evaluator)
          .OrderByDescending(p => p.ProposalDateTime)
          .ToListAsync();

      // Fetch the latest approved agreement for the logged-in student, including the Supervisor
      var latestApprovedAgreement = await _context.Agreements
          .Where(a => a.StudentId == currentStudentId && a.AgtApproveStatus == ApprovalStatus.Approved)
          .Include(a => a.Supervisor) // <--- ADD THIS LINE to eager load the Supervisor
          .OrderByDescending(a => a.AgtApprovalDate) // Get the most recent approved agreement
          .FirstOrDefaultAsync();

      // Calculate proposal status counts for the pie chart
      var proposalStatusCounts = studentProposals
          .Select(p =>
          {
            string status;
            if (p.ProposalIsWithdrawn)
              status = "Withdrawn";
            else if (p.SupervisorApprovalStatus == ApprovalStatus.Rejected)
              status = "Rejected by Supervisor";
            else if (p.SupervisorApprovalStatus == ApprovalStatus.Pending)
              status = "Awaiting SV Approval";
            else if (p.SupervisorApprovalStatus == ApprovalStatus.Approved)
            {
              if (!p.ProposalIsSubmittedEvaluation) status = "Ready for Committee Review";
              else
              {
                var assignedEvaluatorCount = p.AssigningEvaluators?.Count ?? 0;
                var evaluatedCount = p.EvaluatingProposals?.Count ?? 0;

                if (evaluatedCount < assignedEvaluatorCount) status = "Under Evaluation";
                else if (assignedEvaluatorCount > 0)
                {
                  bool allAccepted = p.EvaluatingProposals.All(ep => ep.EvaluationApproveStatus == ProposalStatus.Accepted);
                  bool anyRejected = p.EvaluatingProposals.Any(ep => ep.EvaluationApproveStatus == ProposalStatus.Rejected);
                  bool anyAcceptedWithConditions = p.EvaluatingProposals.Any(ep => ep.EvaluationApproveStatus == ProposalStatus.AcceptedWithConditions);

                  if (anyRejected) status = "Rejected by Evaluator(s)";
                  else if (anyAcceptedWithConditions) status = "Accepted with Conditions";
                  else if (allAccepted) status = "Accepted";
                  else status = "Review Complete";
                }
                else if (p.ProposalIsSubmittedEvaluation)
                {
                  status = "Evaluators Not Assigned Yet";
                }
                else
                {
                  status = "Unknown Status";
                }
              }
            }
            else status = "Unknown Status";

            return status;
          })
          .GroupBy(status => status)
          .Select(g => new ProposalStatusCount
          {
            StatusName = g.Key,
            Count = g.Count()
          })
          .ToList();

      // Logic for whether the student can add a proposal
      bool canAddProposal = !studentProposals.Any(p =>
          (p.SupervisorApprovalStatus == ApprovalStatus.Pending || p.SupervisorApprovalStatus == ApprovalStatus.Approved) &&
          !p.ProposalIsSubmittedEvaluation
      );

      var viewModel = new StudentDashboardViewModel
      {
        Proposals = studentProposals,
        CanAddProposal = canAddProposal,
        MyProposalStatusCounts = proposalStatusCounts, // Pass status counts for the pie chart
        LatestApprovedAgreement = latestApprovedAgreement // New property
      };

      return View("~/Views/Student/Index.cshtml", viewModel);
    }

  }
}

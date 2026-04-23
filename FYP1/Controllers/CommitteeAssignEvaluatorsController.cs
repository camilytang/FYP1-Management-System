using FYP1.Data;
using FYP1.Models;
using FYP1.Models.Enums;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;

namespace FYP1.Controllers
{
  [Route("Committee")]
  public class CommitteeAssignEvaluatorsController : Controller
  {
    private readonly FYP1DbContext _context;

    public CommitteeAssignEvaluatorsController(FYP1DbContext context) => _context = context;

    [Route("AssignEvaluators")]
    public IActionResult Index()
    {
      var committeeMemberIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
      if (committeeMemberIdClaim == null)
      {
        return Unauthorized();
      }

      int committeeMemberId = int.Parse(committeeMemberIdClaim.Value);
      // Fetch the committee member, INCLUDING their Academic Program
      var committeeMember = _context.Staffs
          .Include(s => s.AcadProgram) // <-- THIS IS VITAL for committeeMember.AcadProgram
          .FirstOrDefault(s => s.StaffId == committeeMemberId);

      if (committeeMember == null)
      {
        return Unauthorized();
      }

      // Get the committee member's academic program name, trimming it for robust comparison
      string committeeMemberAcademicProgram = committeeMember.AcadProgram?.AcadProgramName?.Trim();

      // If committee member doesn't have an assigned academic program, no proposals can match.
      if (string.IsNullOrEmpty(committeeMemberAcademicProgram))
      {
        return View("~/Views/Committee/AssignEvaluators.cshtml", new List<ProposalEvaluatorListViewModel>());
      }

      // Query proposals:
      var proposals = _context.Proposals
          .Where(p => p.ProposalIsSubmittedEvaluation == true)
          .Include(p => p.Student)
              .ThenInclude(s => s.AcadProgram)
          .Include(p => p.Domain)
          .Include(p => p.AssigningEvaluators)
              .ThenInclude(a => a.Evaluator)
          .Where(p => p.Student.AcadProgram != null && p.Student.AcadProgram.AcadProgramName.Trim() == committeeMemberAcademicProgram)
          .ToList(); // Execute the query and load results into memory

      // Map results to the ViewModel
      var viewModel = proposals.Select(p => new ProposalEvaluatorListViewModel
      {
        ProposalId = p.ProposalId,
        StudentName = p.Student.StudentName,
        ProposalTitle = p.ProposalTitle,
        DomainName = p.Domain.DomainName,
        Evaluator1Name = p.AssigningEvaluators.ElementAtOrDefault(0)?.Evaluator?.StaffName,
        Evaluator2Name = p.AssigningEvaluators.ElementAtOrDefault(1)?.Evaluator?.StaffName
      }).ToList();

      return View("~/Views/Committee/AssignEvaluators.cshtml", viewModel);
    }



    [Route("ProposalView/{id}")]
    public IActionResult ProposalView(int id)
    {

      // Fetch the proposal, student, supervisor, evaluators, and evaluations
      var proposal = _context.Proposals
          .Include(p => p.Student)          // Include student info
          .Include(p => p.Supervisor)       // Include supervisor info
          .Include(p => p.Domain)           // Include domain info
          .Include(p => p.AssigningEvaluators)   // Include assigned evaluators
              .ThenInclude(a => a.Evaluator) // Include evaluator details (name)
          .Include(p => p.EvaluatingProposals)   // Include evaluating proposals (comments and statuses)
          .FirstOrDefault(p => p.ProposalId == id);

      if (proposal == null) return NotFound();

      // Fetch evaluators and their evaluations
      var evaluators = proposal.AssigningEvaluators.ToList();
      var evaluator1 = evaluators.ElementAtOrDefault(0);
      var evaluator2 = evaluators.ElementAtOrDefault(1);

      var evaluator1Evaluation = proposal.EvaluatingProposals.FirstOrDefault(ep => ep.EvaluatorId == evaluator1?.EvaluatorId);
      var evaluator2Evaluation = proposal.EvaluatingProposals.FirstOrDefault(ep => ep.EvaluatorId == evaluator2?.EvaluatorId);

      // Map the proposal data to a view model
      var viewModel = new AssignEvaluatorsViewModel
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
        UploadedProposalFilePath = proposal.ProposalPath,
        ProposalDateTime = proposal.ProposalDateTime,

        StudentName = proposal.Student?.StudentName,
        StudentMatricsNo = proposal.Student?.StudentMatricsNo,
        SupervisorName = proposal.Supervisor?.StaffName,
        SupervisorStaffNo = proposal.Supervisor?.StaffNo,
        DomainName = proposal.Domain?.DomainName,

        // Evaluator details
        Evaluator1Name = evaluator1?.Evaluator?.StaffName,
        Evaluator2Name = evaluator2?.Evaluator?.StaffName,

        // Evaluator comments and statuses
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

      return View("~/Views/Committee/ProposalView.cshtml", viewModel);
    }



    [HttpGet]
    [Route("AssignEvaluatorsEdit/{id}")]
    public IActionResult AssignEvaluatorsEdit(int id)
    {
      ViewData["IsCommittee"] = true;

      // Fetch the proposal with all needed relationships
      var proposal = _context.Proposals
          .Include(p => p.Student)
          .Include(p => p.Supervisor)
          .Include(p => p.Domain)
          .Include(p => p.AssigningEvaluators)
              .ThenInclude(a => a.Evaluator)
          .FirstOrDefault(p => p.ProposalId == id);

      if (proposal == null) return NotFound();

      // Filter available evaluators: active, approved lecturers in same domain (excluding supervisor)
      var availableEvaluators = _context.Staffs
          .Where(s =>
              s.StaffIsLecturer &&
              s.StaffIsActive &&
              s.StaffApproveStatus == ApprovalStatus.Approved &&
              s.StaffId != proposal.SupervisorId &&
              s.DomainId == proposal.DomainId)
          .OrderBy(s => s.StaffName)
          .Select(s => new SelectListItem
          {
            Value = s.StaffId.ToString(),
            Text = s.StaffName
          }).ToList();

      // Assigned evaluators, if any
      var evaluator1 = proposal.AssigningEvaluators.ElementAtOrDefault(0)?.Evaluator;
      var evaluator2 = proposal.AssigningEvaluators.ElementAtOrDefault(1)?.Evaluator;

      // Get any existing evaluations for this proposal
      var evaluations = _context.EvaluatingProposals
          .Where(e => e.ProposalId == id)
          .ToList();

      // Match evaluations to evaluators
      var evaluator1Evaluation = evaluations.FirstOrDefault(e => e.EvaluatorId == evaluator1?.StaffId);
      var evaluator2Evaluation = evaluations.FirstOrDefault(e => e.EvaluatorId == evaluator2?.StaffId);

      // Determine if each evaluator field should be locked
      bool evaluator1Locked = evaluator1Evaluation != null && evaluator1Evaluation.EvaluationApproveStatus != ProposalStatus.Pending;
      bool evaluator2Locked = evaluator2Evaluation != null && evaluator2Evaluation.EvaluationApproveStatus != ProposalStatus.Pending;

      // Assemble view model
      var viewModel = new AssignEvaluatorsViewModel
      {
        ProposalId = proposal.ProposalId,
        ProposalTitle = proposal.ProposalTitle,
        StudentName = proposal.Student.StudentName,
        StudentMatricsNo = proposal.Student.StudentMatricsNo,
        SupervisorName = proposal.Supervisor.StaffName,
        DomainName = proposal.Domain.DomainName,
        AvailableEvaluators = availableEvaluators,

        Evaluator1Id = evaluator1?.StaffId ?? 0,
        Evaluator2Id = evaluator2?.StaffId ?? 0,
        Evaluator1Name = evaluator1?.StaffName,
        Evaluator2Name = evaluator2?.StaffName,
        Evaluator1Status = evaluator1Evaluation?.EvaluationApproveStatus ?? ProposalStatus.Pending,
        Evaluator2Status = evaluator2Evaluation?.EvaluationApproveStatus ?? ProposalStatus.Pending,
        Evaluator1Locked = evaluator1Locked,
        Evaluator2Locked = evaluator2Locked
      };

      return View("~/Views/Committee/AssignEvaluatorsEdit.cshtml", viewModel);
    }

    [HttpPost]
    [Route("AssignEvaluatorsPost/{id}")]

    public IActionResult AssignEvaluatorsPost(AssignEvaluatorsViewModel model)
    {
      ViewData["IsCommittee"] = true;
      if (!ModelState.IsValid || model.Evaluator1Id == model.Evaluator2Id)
      {
        if (model.Evaluator1Id == model.Evaluator2Id)
        {
          ModelState.AddModelError("", "Evaluators must be different.");
        }

        // Repopulate evaluator dropdown
        var proposal = _context.Proposals
            .Include(p => p.Supervisor)
            .Include(p => p.Domain)
            .FirstOrDefault(p => p.ProposalId == model.ProposalId);

        if (proposal != null)
        {
          model.AvailableEvaluators = _context.Staffs
              .Where(s =>
                  s.StaffIsLecturer &&
                  s.StaffId != proposal.SupervisorId &&
                  s.DomainId == proposal.DomainId)
              .Select(s => new SelectListItem
              {
                Value = s.StaffId.ToString(),
                Text = s.StaffName
              }).ToList();

          model.SupervisorName = proposal.Supervisor.StaffName;
          model.DomainName = proposal.Domain.DomainName;
          model.ProposalTitle = proposal.ProposalTitle;
          model.StudentName = proposal.Student.StudentName;
        }

        return View("~/Views/Committee/AssignEvaluatorsEdit.cshtml", model);

      }

      // Double-check backend logic: confirm both evaluators are from same domain and not supervisor
      var proposalCheck = _context.Proposals
          .Include(p => p.Supervisor)
          .Include(p => p.Domain)
          .FirstOrDefault(p => p.ProposalId == model.ProposalId);

      if (proposalCheck == null) return NotFound();

      var validEvaluatorIds = _context.Staffs
          .Where(s =>
              s.StaffIsLecturer &&
              s.StaffId != proposalCheck.SupervisorId &&
              s.DomainId == proposalCheck.DomainId)
          .Select(s => s.StaffId)
          .ToList();

      if (!validEvaluatorIds.Contains(model.Evaluator1Id) || !validEvaluatorIds.Contains(model.Evaluator2Id))
      {
        ModelState.AddModelError("", "Selected evaluators are not eligible.");
        model.AvailableEvaluators = validEvaluatorIds
            .Select(id => new SelectListItem
            {
              Value = id.ToString(),
              Text = _context.Staffs.First(s => s.StaffId == id).StaffName
            }).ToList();

        model.SupervisorName = proposalCheck.Supervisor.StaffName;
        model.DomainName = proposalCheck.Domain.DomainName;
        model.ProposalTitle = proposalCheck.ProposalTitle;
        model.StudentName = proposalCheck.Student.StudentName;

        return View("~/Views/Committee/AssignEvaluatorsEdit.cshtml", model);
      }

      // Clear old evaluators and assign new ones
      var existingAssignments = _context.AssigningEvaluators
          .Where(a => a.ProposalId == model.ProposalId)
          .ToList();
      _context.AssigningEvaluators.RemoveRange(existingAssignments);

      _context.AssigningEvaluators.AddRange(new[]
      {
        new AssigningEvaluator
        {
            ProposalId = model.ProposalId,
            EvaluatorId = model.Evaluator1Id,
            AssignmentDateTime = DateTime.Now
        },
        new AssigningEvaluator
        {
            ProposalId = model.ProposalId,
            EvaluatorId = model.Evaluator2Id,
            AssignmentDateTime = DateTime.Now
        }
    });

      _context.SaveChanges();
      TempData["SuccessMessage"] = "Exactly 2 evaluators have been assigned.";
      return RedirectToAction("Index");
    }

  }
}

using FYP1.Data;
using FYP1.Models;
using FYP1.Models.Enums;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FYP1.Controllers
{
  [Route("Lecturer")]
  public class LecturerController : Controller
  {
    private readonly FYP1DbContext _context;

    public LecturerController(FYP1DbContext context) => _context = context;

    private int GetLecturerId()
    {
      var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
      if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int lecturerId))
      {
        throw new InvalidOperationException("Lecturer ID not found or invalid.");
      }
      return lecturerId;
    }

    [Route("Home")]
    public async Task<IActionResult> Index()
    {
      var lecturerId = GetLecturerId();

      var pendingProposals = await _context.Proposals
          .Where(p => p.SupervisorId == lecturerId
              && p.SupervisorApprovalStatus == ApprovalStatus.Pending
              && !p.ProposalIsWithdrawn)
          .Include(p => p.Student)
          .ToListAsync();

      var supervisorAgreements = await _context.Agreements
          .Where(a => a.SupervisorId == lecturerId)
          .Include(a => a.Student)
          .ToListAsync();

      // NEW: Fetch supervisor selection requests that are pending approval by this lecturer
      var pendingSupervisorSelectionRequests = await _context.SelectingSupervisors
          .Where(ss => ss.SupervisorId == lecturerId && ss.SelectionApproveStatus == ApprovalStatus.Pending)
          .Include(ss => ss.Student) // Include student details for display
          .OrderByDescending(ss => ss.SelectionDateTime)
          .ToListAsync();

      // NEW: Calculate counts for all supervisor selection statuses for this lecturer
      var supervisorSelectionStatusCounts = await _context.SelectingSupervisors
          .Where(ss => ss.SupervisorId == lecturerId)
          .GroupBy(ss => ss.SelectionApproveStatus)
          .Select(g => new LecturerDashboardStatusCount
          {
            StatusName = g.Key.ToString(),
            Count = g.Count()
          }).ToListAsync();

      // Existing queries for proposal and agreement counts
      var proposalStatusCounts = await _context.Proposals
          .Where(p => p.SupervisorId == lecturerId && !p.ProposalIsWithdrawn) // Exclude withdrawn proposals
          .GroupBy(p => p.SupervisorApprovalStatus)
          .Select(g => new LecturerDashboardStatusCount
          {
            StatusName = g.Key.ToString(),
            Count = g.Count()
          })
          .ToListAsync();

      var agreementStatusCounts = await _context.Agreements
          .Where(a => a.SupervisorId == lecturerId)
          .GroupBy(a => a.AgtApproveStatus)
          .Select(g => new LecturerDashboardStatusCount
          {
            StatusName = g.Key.ToString(),
            Count = g.Count()
          }).ToListAsync();

      var viewModel = new LecturerDashboardViewModel
      {
        ProposalStatusCounts = proposalStatusCounts,
        PendingProposals = pendingProposals,
        SupervisorAgreements = supervisorAgreements,
        AgreementStatusCounts = agreementStatusCounts,
        // NEW: Assign the fetched data to the ViewModel
        PendingSupervisorSelectionRequests = pendingSupervisorSelectionRequests,
        SupervisorSelectionStatusCounts = supervisorSelectionStatusCounts
      };

      return View("~/Views/Lecturer/Index.cshtml", viewModel);
    }
  }
}

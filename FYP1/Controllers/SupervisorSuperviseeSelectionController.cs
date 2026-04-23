using FYP1.Data;
using FYP1.Models.Enums;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[Route("Supervisor")]
public class SupervisorSuperviseeSelectionController : Controller
{
  private readonly FYP1DbContext _context;

  public SupervisorSuperviseeSelectionController(FYP1DbContext context)
  {
    _context = context;
  }

  // Route to handle Supervisor Selection History with Filtering by Status
  [Route("SuperviseeSelection")]
  public IActionResult Index(string statusFilter = "Pending")
  {
    var lecturerId = GetCurrentLecturerId();  // Get the current logged-in lecturer's ID

    // Filter the supervisor selections by the logged-in lecturer and the selected status
    var query = _context.SelectingSupervisors
        .Where(s => s.SupervisorId == lecturerId); // Filter by logged-in lecturer

    // Apply the filter for selection status
    if (statusFilter == "Pending")
      query = query.Where(s => s.SelectionApproveStatus == ApprovalStatus.Pending);
    else if (statusFilter == "Approved")
      query = query.Where(s => s.SelectionApproveStatus == ApprovalStatus.Approved);
    else if (statusFilter == "Rejected")
      query = query.Where(s => s.SelectionApproveStatus == ApprovalStatus.Rejected);

    var supervisees = query
        .Include(s => s.Student)
        .Select(s => new SuperviseeHistoryItem
        {
          SelectionId = s.SelectionId,
          StudentName = s.Student.StudentName,
          StudentMatricsNo = s.Student.StudentMatricsNo,
          StudentEmail = s.Student.StudentEmail,
          StudentTelNo = s.Student.StudentTelNo,
          SelectionApproveStatus = s.SelectionApproveStatus,
          SelectionDateTime = s.SelectionDateTime,
          AgreementId = _context.Agreements
                .Where(a => a.StudentId == s.StudentId && a.SupervisorId == s.SupervisorId)
                .Select(a => a.AgtId)
                .FirstOrDefault(),
          CommitteeApprovalStatus = _context.Agreements
                .Where(a => a.StudentId == s.StudentId && a.SupervisorId == s.SupervisorId)
                .Select(a => a.AgtApproveStatus)
                .FirstOrDefault(),
          AgtIsSubmitted = _context.Agreements
                .Where(a => a.StudentId == s.StudentId && a.SupervisorId == s.SupervisorId)
                .Select(a => a.AgtIsSubmitted)
                .FirstOrDefault()
        })
        .OrderByDescending(s => s.SelectionDateTime) // Sort by date descending
        .ToList();

    var model = new SuperviseeViewModel
    {
      SuperviseeHistory = supervisees,
      CurrentStatusFilter = statusFilter // Pass the current filter to the view
    };

    return View("~/Views/Supervisor/SuperviseeSelection.cshtml", model);
  }


  // Method to handle Approving or Rejecting a supervisor selection
  [Route("ApproveRejectSelection"), HttpPost]
  public IActionResult ApproveRejectSelection(int selectionId, string action)
  {
    var selection = _context.SelectingSupervisors
        .FirstOrDefault(s => s.SelectionId == selectionId && s.SelectionApproveStatus == ApprovalStatus.Pending);

    if (selection != null)
    {
      if (action == "approve")
      {
        selection.SelectionApproveStatus = ApprovalStatus.Approved;
      }
      else if (action == "reject")
      {
        selection.SelectionApproveStatus = ApprovalStatus.Rejected;
      }

      _context.SaveChanges();
      // TempData["SuccessMessage"] = "Selection status updated successfully.";
    }

    return RedirectToAction("Index");
  }

  // Helper method to get the current logged-in lecturer's ID
  private int GetCurrentLecturerId()
  {
    var lecturerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    return int.Parse(lecturerId);
  }
}

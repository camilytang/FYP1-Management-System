using FYP1.Data;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FYP1.Controllers
{
  [Route("Student")]
  public class StudentSupervisorSelectionHistoryController : Controller
  {
    private readonly FYP1DbContext _context;

    public StudentSupervisorSelectionHistoryController(FYP1DbContext context) => _context = context;

    [Route("SupervisorSelectionHistory")]
    public IActionResult Index()
    {
      var studentId = GetCurrentStudentId();  // Retrieve the current student's ID

      // Get the supervisor selection history for the student
      var history = _context.SelectingSupervisors
          .Where(s => s.StudentId == studentId)
          .Include(s => s.Supervisor)  // Ensure that Supervisor is loaded
          .Select(s => new SupervisorSelectionHistory
          {
            SelectionDateTime = s.SelectionDateTime,
            SupervisorStaffNo = s.Supervisor != null ? s.Supervisor.StaffNo : "N/A",  // Add StaffNo
            SupervisorName = s.Supervisor != null ? s.Supervisor.StaffName : "No Supervisor",  // Safely check for null
            SupervisorEmail = s.Supervisor != null ? s.Supervisor.StaffEmail : "N/A",  // Add Email
            SupervisorTelNo = s.Supervisor != null ? s.Supervisor.StaffTelNo : "N/A",  // Add Phone
            SelectionApproveStatus = s.SelectionApproveStatus
          })
          .OrderByDescending(s => s.SelectionDateTime)  // Sort by date descending
          .ToList();

      var model = new SupervisorSelectionHistoryViewModel
      {
        SelectionHistory = history
      };

      return View("~/Views/Student/SupervisorSelectionHistory.cshtml", model);
    }
    private int GetCurrentStudentId()
    {
      var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      return int.Parse(studentId);
    }
  }
}


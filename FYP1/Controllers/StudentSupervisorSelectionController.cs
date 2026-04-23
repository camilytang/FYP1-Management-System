using FYP1.Data;
using FYP1.Models.Enums;
using FYP1.Models;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

[Route("Student")]
public class StudentSupervisorSelectionController : Controller
{
  private readonly FYP1DbContext _context;

  public StudentSupervisorSelectionController(FYP1DbContext context) => _context = context;

  [Route("SupervisorSelection")]
  public IActionResult Index()
  {
    var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Get the logged-in student's ID

    // Get the student and their supervisor selection status
    var student = _context.Students.Include(s => s.SelectingSupervisors)
                                    .FirstOrDefault(s => s.StudentId.ToString() == studentId);

    if (student == null)
    {
      return NotFound();  // Handle case where student is not found
    }

    // Check if the student has already selected a supervisor and its approval status
    var selectedSupervisor = student.SelectingSupervisors
        .Where(s => s.SelectionApproveStatus != ApprovalStatus.Rejected)  // Ensure it's not rejected
        .OrderByDescending(s => s.SelectionDateTime)  // Sort by SelectionDateTime in descending order (latest first)
        .FirstOrDefault();  // Get the latest supervisor selection

    var model = new SupervisorSelectionViewModel
    {
      Lecturers = _context.Staffs
            .Where(s => s.StaffIsLecturer && s.StaffIsActive)
            .OrderBy(s => s.StaffName)
            .Select(s => new LecturerViewModel
            {
              StaffId = s.StaffId,
              StaffName = s.StaffName,
              StaffNo = s.StaffNo,
              StaffEmail = s.StaffEmail,
              StaffTelNo = s.StaffTelNo
            }).ToList(),

      HasSelectedSupervisor = selectedSupervisor != null,  // Flag if supervisor is selected
      SupervisorApprovalStatus = selectedSupervisor?.SelectionApproveStatus
    };

    return View("~/Views/Student/SupervisorSelection.cshtml", model);
  }

  // GET request to select a supervisor
  [Route("SupervisorSelection/{id}")]
  public IActionResult SupervisorSelection(int id)
  {
    var studentId = GetCurrentStudentId();
    var student = _context.Students.Find(studentId);

    // Check if student has already selected a supervisor
    var existingSelection = _context.SelectingSupervisors
        .FirstOrDefault(s => s.StudentId == studentId && s.SelectionApproveStatus != ApprovalStatus.Rejected);

    if (existingSelection != null)
    {
      // If supervisor is already selected, show message
      // TempData["ErrorMessage"] = "You have already selected a supervisor.";
      return RedirectToAction("Index");
    }

    // Get the selected lecturer
    var lecturer = _context.Staffs
        .Where(s => s.StaffId == id)
        .FirstOrDefault();

    if (lecturer == null)
    {
      return NotFound();
    }

    // Create the supervisor selection record
    var newSelection = new SelectingSupervisor
    {
      StudentId = studentId,
      SupervisorId = id,
      SelectionDateTime = DateTime.Now,
      SelectionApproveStatus = ApprovalStatus.Pending // Set to Pending initially
    };

    _context.SelectingSupervisors.Add(newSelection);
    _context.SaveChanges();

    // Show a success message
    // TempData["SuccessMessage"] = $"You have selected {lecturer.StaffName} as your supervisor. Please wait for approval.";

    return RedirectToAction("Index");
  }

  //[Route("SupervisorSelectionHistory")]
  //public IActionResult SupervisorSelectionHistory()
  //{
  //  var studentId = GetCurrentStudentId();  // Retrieve the current student's ID

  //  // Get the supervisor selection history for the student
  //  var history = _context.SelectingSupervisors
  //      .Where(s => s.StudentId == studentId)
  //      .Include(s => s.Supervisor)  // Ensure that Supervisor is loaded
  //      .Select(s => new SupervisorSelectionHistory
  //      {
  //        SelectionDateTime = s.SelectionDateTime,
  //        SupervisorStaffNo = s.Supervisor != null ? s.Supervisor.StaffNo : "N/A",  // Add StaffNo
  //        SupervisorName = s.Supervisor != null ? s.Supervisor.StaffName : "No Supervisor",  // Safely check for null
  //        SupervisorEmail = s.Supervisor != null ? s.Supervisor.StaffEmail : "N/A",  // Add Email
  //        SupervisorTelNo = s.Supervisor != null ? s.Supervisor.StaffTelNo : "N/A",  // Add Phone
  //        SelectionApproveStatus = s.SelectionApproveStatus
  //      })
  //      .OrderByDescending(s => s.SelectionDateTime)  // Sort by date descending
  //      .ToList();

  //  var model = new SupervisorSelectionHistoryViewModel
  //  {
  //    SelectionHistory = history
  //  };

  //  return View("~/Views/Student/SupervisorSelectionHistory.cshtml", model);
  //}

  private int GetCurrentStudentId()
  {
    var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    return int.Parse(studentId);
  }
}

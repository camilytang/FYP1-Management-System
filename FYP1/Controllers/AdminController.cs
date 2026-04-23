using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FYP1.Models;
using FYP1.Models.Enums;
using FYP1.ViewModels;
using System.Threading.Tasks;
using System.Linq;
using FYP1.Data;

namespace FYP1.Controllers
{
  [Route("Admin")]
  public class AdminController : Controller
  {
    private readonly FYP1DbContext _context;

    public AdminController(FYP1DbContext context) => _context = context;

    // Admin index page (Dashboard)
    [Route("Home")]
    public async Task<IActionResult> Index()
    {
      // 1. Total Number of Active Students
      int totalActiveStudents = await _context.Students.CountAsync(s => s.StudentIsActive);

      // 2. Number of Active Lecturers
      int totalActiveLecturers = await _context.Staffs.CountAsync(s => s.StaffIsLecturer && s.StaffIsActive);

      // 3. Total Number of Academic Programs
      int totalAcademicPrograms = await _context.AcadPrograms.CountAsync();

      // 4. Number of Committee Members for Each Program (for chart data)
      var committeeCountsByProgram = await _context.Staffs
          .Where(s => s.LecturerIsCommittee && s.AcadProgramId.HasValue)
          .Include(s => s.AcadProgram) // Include AcadProgram to access ProgramName
          .GroupBy(s => s.AcadProgram.AcadProgramName)
          .Select(g => new AdminDashboardViewModel.ProgramCommitteeCount // Project into the nested ViewModel class
          {
            ProgramName = g.Key,
            CommitteeCount = g.Count()
          })
          .ToListAsync();

      // New: Number of Students in Each Program
      var studentsByProgram = await _context.Students
          .Where(s => s.AcadProgramId.HasValue) // Ensure student is linked to a program
          .Include(s => s.AcadProgram) // Include AcadProgram to access ProgramName
          .GroupBy(s => s.AcadProgram.AcadProgramName)
          .Select(g => new AdminDashboardViewModel.ProgramStudentCount
          {
            ProgramName = g.Key,
            StudentCount = g.Count()
          })
          .ToListAsync();

      // 5. Number of Pending Users for Approval (KPI)
      int pendingStudentApprovals = await _context.Students.CountAsync(s => s.StudentApproveStatus == ApprovalStatus.Pending);
      int pendingStaffApprovals = await _context.Staffs.CountAsync(s => s.StaffApproveStatus == ApprovalStatus.Pending);
      int totalPendingUserApprovals = pendingStudentApprovals + pendingStaffApprovals;

      // New: List of Pending User Admissions (for embedded table)
      var pendingStudents = await _context.Students
          .Where(s => s.StudentApproveStatus == ApprovalStatus.Pending)
          .Select(s => new UserAdmissionViewModel
          {
            UserId = s.StudentId,
            IdNumber = s.StudentMatricsNo,
            Name = s.StudentName,
            Email = s.StudentEmail,
            TelNo = s.StudentTelNo,
            RoleType = RoleType.Student
          })
          .ToListAsync();

      var pendingStaff = await _context.Staffs
          .Where(s => s.StaffApproveStatus == ApprovalStatus.Pending)
          .Select(s => new UserAdmissionViewModel
          {
            UserId = s.StaffId,
            IdNumber = s.StaffNo,
            Name = s.StaffName,
            Email = s.StaffEmail,
            TelNo = s.StaffTelNo,
            RoleType = RoleType.Lecturer // Assuming pending staff are lecturers by default
          })
          .ToListAsync();

      var pendingUserAdmissions = pendingStudents.Concat(pendingStaff).OrderBy(u => u.Name).ToList();


      // Prepare Academic Programs for dropdown filter (if needed for future client-side filtering)
      var academicProgramsDropdown = await _context.AcadPrograms
          .Select(ap => new SelectListItem
          {
            Value = ap.AcadProgramId.ToString(),
            Text = ap.AcadProgramName
          })
          .ToListAsync();
      // Add a default "All Programs" option
      academicProgramsDropdown.Insert(0, new SelectListItem { Value = "", Text = "All Programs" });


      var viewModel = new AdminDashboardViewModel
      {
        TotalActiveStudents = totalActiveStudents,
        TotalActiveLecturers = totalActiveLecturers,
        TotalAcademicPrograms = totalAcademicPrograms,
        TotalPendingUserApprovals = totalPendingUserApprovals,
        PendingStudentApprovals = pendingStudentApprovals,
        PendingStaffApprovals = pendingStaffApprovals,
        CommitteeCountsByProgram = committeeCountsByProgram,
        StudentsByProgram = studentsByProgram, // Populate new property
        PendingUserAdmissions = pendingUserAdmissions, // Populate new property
        AcademicProgramsDropdown = academicProgramsDropdown
      };

      return View("~/Views/Admin/Index.cshtml", viewModel); // Ensure this points to the correct view path
    }
  }
}

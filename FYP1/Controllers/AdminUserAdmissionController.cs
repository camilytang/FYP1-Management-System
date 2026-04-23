using Microsoft.AspNetCore.Mvc;
using FYP1.Data;
using FYP1.Models.Enums;
using FYP1.ViewModels;
using System.Linq;

namespace FYP1.Controllers
{
  [Route("Admin")]
  public class AdminUserAdmissionController : Controller
  {
    private readonly FYP1DbContext _context;

    public AdminUserAdmissionController(FYP1DbContext context)
    {
      _context = context;
    }

    [Route("UserAdmission")]
    public IActionResult Index(string searchTerm, string roleFilter)
    {
      var studentsQuery = _context.Students
          .Where(s => s.StudentApproveStatus == ApprovalStatus.Pending)
          .Select(s => new UserAdmissionViewModel
          {
            UserId = s.StudentId,
            IdNumber = s.StudentMatricsNo ?? "",
            Name = s.StudentName,
            Email = s.StudentEmail,
            TelNo = s.StudentTelNo,
            RoleType = RoleType.Student,
            ApproveStatus = s.StudentApproveStatus
          });

      var staffQuery = _context.Staffs
          .Where(s => s.StaffApproveStatus == ApprovalStatus.Pending)
          .Select(s => new UserAdmissionViewModel
          {
            UserId = s.StaffId,
            IdNumber = s.StaffNo ?? "",
            Name = s.StaffName,
            Email = s.StaffEmail,
            TelNo = s.StaffTelNo,
            RoleType = s.StaffIsLecturer ? RoleType.Lecturer : RoleType.Admin,
            ApproveStatus = s.StaffApproveStatus
          });

      // Apply the search filter (by name or email)
      if (!string.IsNullOrEmpty(searchTerm))
      {
        studentsQuery = studentsQuery.Where(u => u.Name.Contains(searchTerm) || u.Email.Contains(searchTerm));
        staffQuery = staffQuery.Where(u => u.Name.Contains(searchTerm) || u.Email.Contains(searchTerm));
      }

      // Apply the role filter (Student, Admin, Lecturer)
      if (!string.IsNullOrEmpty(roleFilter))
      {
        RoleType role = Enum.Parse<RoleType>(roleFilter, true);
        studentsQuery = studentsQuery.Where(u => u.RoleType == role);
        staffQuery = staffQuery.Where(u => u.RoleType == role);
      }

      // Combine the lists from students and staff
      var combinedList = studentsQuery
          .Union(staffQuery)
          .OrderBy(u => u.UserId)
          .ToList();

      // Pass academic programs for dropdown in modal
      ViewBag.AcadPrograms = _context.AcadPrograms
                                      .OrderBy(p => p.AcadProgramId)
                                      .ToList();

      // Store filter values in ViewBag to persist them in the form
      ViewBag.RoleFilter = roleFilter;
      ViewBag.SearchTerm = searchTerm;

      return View("~/Views/Admin/UserAdmission.cshtml", combinedList);
    }


    [Route("UserApprovalEdit"), HttpPost]
    public IActionResult UserApprovalEdit(int id, string actionType, RoleType roleType, bool? isCommittee, int? programId)
    {
      if (roleType == RoleType.Student)
      {
        var student = _context.Students.Find(id);
        if (student != null)
        {
          if (actionType == "approve")
          {
            student.StudentApproveStatus = ApprovalStatus.Approved;
            student.StudentIsActive = true;
          }
          else if (actionType == "reject")
          {
            student.StudentApproveStatus = ApprovalStatus.Rejected;
          }
        }
      }
      else if (roleType == RoleType.Lecturer || roleType == RoleType.Admin)
      {
        var staff = _context.Staffs.Find(id);
        if (staff != null)
        {
          if (actionType == "approve")
          {
            staff.StaffApproveStatus = ApprovalStatus.Approved;
            staff.StaffIsActive = true;

            if (staff.StaffIsLecturer)
            {
              staff.LecturerIsCommittee = isCommittee ?? false;
              if (isCommittee == true && programId.HasValue)
              {
                staff.AcadProgramId = programId.Value;
              }
            }
          }
          else if (actionType == "reject")
          {
            staff.StaffApproveStatus = ApprovalStatus.Rejected;
          }
        }
      }

      _context.SaveChanges();
      return RedirectToAction("Index");
    }
  }
}

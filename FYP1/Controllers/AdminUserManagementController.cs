using FYP1.Data;
using FYP1.Models;
using FYP1.Models.Enums;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;

namespace FYP1.Controllers
{
  [Route("Admin")]
  public class AdminUserManagementController : Controller
  {
    private readonly FYP1DbContext _context;
    private readonly PasswordHasher<object> _passwordHasher;

    public AdminUserManagementController(FYP1DbContext context)
    {
      _context = context;
      _passwordHasher = new PasswordHasher<object>();
    }

    [Route("UserManagement")]
    public IActionResult Index(string roleFilter, string statusFilter, string searchTerm)
    {
      var studentsQuery = _context.Students.AsQueryable();
      var staffQuery = _context.Staffs.AsQueryable();

      // Apply search filter (if provided)
      if (!string.IsNullOrEmpty(searchTerm))
      {
        studentsQuery = studentsQuery.Where(s => s.StudentName.Contains(searchTerm) || s.StudentEmail.Contains(searchTerm));
        staffQuery = staffQuery.Where(s => s.StaffName.Contains(searchTerm) || s.StaffEmail.Contains(searchTerm));
      }

      // Apply role filter (if provided)
      if (!string.IsNullOrEmpty(roleFilter))
      {
        if (roleFilter.ToLower() == "student")
        {
          studentsQuery = studentsQuery; // Filter for students
          staffQuery = staffQuery.Where(s => s.StaffIsLecturer == false); // Exclude lecturers and admins
        }
        else if (roleFilter.ToLower() == "lecturer")
        {
          studentsQuery = studentsQuery.Where(s => false); // Exclude all students
          staffQuery = staffQuery.Where(s => s.StaffIsLecturer == true); // Filter for lecturers
        }
        else if (roleFilter.ToLower() == "admin")
        {
          studentsQuery = studentsQuery.Where(s => false); // Exclude all students
          staffQuery = staffQuery.Where(s => s.StaffIsLecturer == false); // Filter for admin staff (non-lecturer)
        }
      }

      // Apply status filter (if provided)
      if (!string.IsNullOrEmpty(statusFilter))
      {
        bool isActive = statusFilter.ToLower() == "active";
        studentsQuery = studentsQuery.Where(s => s.StudentIsActive == isActive);
        staffQuery = staffQuery.Where(s => s.StaffIsActive == isActive);
      }

      // Apply approve status filter for both staff and students
      studentsQuery = studentsQuery.Where(s => s.StudentApproveStatus == ApprovalStatus.Approved);
      staffQuery = staffQuery.Where(s => s.StaffApproveStatus == ApprovalStatus.Approved);

      // Combine students and staff data and order by Role and Name
      var students = studentsQuery
          .Select(s => new UserManagementViewModel
          {
            UserId = s.StudentId,
            IdNumber = s.StudentMatricsNo ?? "",
            Name = s.StudentName,
            Email = s.StudentEmail,
            TelNo = s.StudentTelNo,
            RoleType = RoleType.Student,
            IsActive = s.StudentIsActive
          });

      var staff = staffQuery
          .Select(s => new UserManagementViewModel
          {
            UserId = s.StaffId,
            IdNumber = s.StaffNo ?? "",
            Name = s.StaffName,
            Email = s.StaffEmail,
            TelNo = s.StaffTelNo,
            RoleType = s.StaffIsLecturer ? RoleType.Lecturer : RoleType.Admin,
            IsActive = s.StaffIsActive
          });

      // Combine and sort by Role (Admin > Lecturer > Student) and Name (ascending)
      var combinedList = students
          .Union(staff)
          .OrderBy(u => u.RoleType == RoleType.Admin ? 0 :
                        u.RoleType == RoleType.Lecturer ? 1 : 2) // Sort roles: Admin (0), Lecturer (1), Student (2)
          .ThenBy(u => u.Name) // Then order by Name (ascending)
          .ToList();

      // Store filter values in ViewBag to persist them in the form
      ViewBag.RoleFilter = roleFilter;
      ViewBag.StatusFilter = statusFilter;
      ViewBag.SearchTerm = searchTerm;

      return View("~/Views/Admin/UserManagement.cshtml", combinedList);
    }


    [Route("UserAdd"), HttpGet]
    public IActionResult UserAdd()
    {
      var model = new UserAddViewModel();

      // Load active courses for dropdown
      model.Courses = _context.AcadPrograms
                              .Where(c => c.AcadProgramIsEnabled)
                              .ToList();

      return View("~/Views/Admin/UserAdd.cshtml", model);
    }

    [Route("UserAdd"), HttpPost]
    public IActionResult UserAdd(UserAddViewModel model, string action)
    {
      // Reload courses for dropdown on error return
      model.Courses = _context.AcadPrograms.Where(c => c.AcadProgramIsEnabled).ToList();

      if (!ModelState.IsValid)
      {
        return View("~/Views/Admin/UserAdd.cshtml", model);
      }

      // Check if email already exists in Student or Staff tables
      bool emailExistsInStudent = _context.Students.Any(s => s.StudentEmail == model.Email);
      bool emailExistsInStaff = _context.Staffs.Any(s => s.StaffEmail == model.Email);
      if (emailExistsInStudent || emailExistsInStaff)
      {
        ModelState.AddModelError(nameof(model.Email), "Email is already taken.");
        return View("~/Views/Admin/UserAdd.cshtml", model);
      }

      if (model.RoleType == RoleType.Student)
      {
        var newStudent = new Student
        {
          StudentName = model.Name,
          StudentIcNo = model.IcNo,
          StudentEmail = model.Email,
          StudentTelNo = model.TelNo,
          StudentMatricsNo = model.MatricsNo,
          StudentCurrentYear = model.CurrentYear ?? 0,
          StudentCurrentSemester = model.CurrentSemester ?? 0,
          StudentIsActive = true,
          StudentApproveStatus = ApprovalStatus.Approved,
          AcadProgramId = model.CourseId,
        };
        newStudent.StudentPassword = _passwordHasher.HashPassword(null, model.Password);
        _context.Students.Add(newStudent);
      }
      else // Lecturer or Admin treated as Staff
      {
        var newStaff = new Staff
        {
          StaffName = model.Name,
          StaffIcNo = model.IcNo,
          StaffEmail = model.Email,
          StaffTelNo = model.TelNo,
          StaffNo = model.StaffNo,
          StaffIsLecturer = model.RoleType == RoleType.Lecturer,
          StaffIsActive = true,
          StaffApproveStatus = ApprovalStatus.Approved,
        };

        // If the lecturer is a committee member, set the isCommittee flag and program
        if (model.RoleType == RoleType.Lecturer)
        {
          // Lecturer specific logic: Is this lecturer part of the committee?
          if (model.LecturerIsCommittee.GetValueOrDefault()) // If 'Yes' is selected in the form
          {
            newStaff.LecturerIsCommittee = true;
            newStaff.AcadProgramId = model.CourseId; // Set the program for committee
          }
        }

        newStaff.StaffPassword = _passwordHasher.HashPassword(null, model.Password);
        _context.Staffs.Add(newStaff);
      }

      _context.SaveChanges();

      TempData["SuccessMessage"] = "User added successfully.";

      if (action == "save_add_another")
      {
        // Redirect to the same page for adding another user
        return RedirectToAction("UserAdd");
      }

      // Redirect to the User Management page to finish
      return RedirectToAction("Index");
    }

    // GET: Load user for editing
    [Route("UserEdit/{id}/{roleType}"), HttpGet]
    public IActionResult UserEdit(int id, RoleType roleType)
    {
      var model = new UserEditViewModel();

      model.RoleType = roleType;

      if (roleType == RoleType.Student)
      {
        var student = _context.Students.FirstOrDefault(s => s.StudentId == id);
        if (student != null)
        {
          model.UserId = student.StudentId;
          model.Name = student.StudentName;
          model.Email = student.StudentEmail;
          model.IcNo = student.StudentIcNo;
          model.TelNo = student.StudentTelNo;
          model.MatricsNo = student.StudentMatricsNo;
          model.CurrentYear = student.StudentCurrentYear;
          model.CurrentSemester = student.StudentCurrentSemester;
          model.RoleType = RoleType.Student;
          model.CourseId = student.AcadProgramId;
        }
      }
      else if (roleType == RoleType.Lecturer || roleType == RoleType.Admin)
      {
        var staff = _context.Staffs.FirstOrDefault(s => s.StaffId == id);
        if (staff != null)
        {
          model.UserId = staff.StaffId;
          model.Name = staff.StaffName;
          model.Email = staff.StaffEmail;
          model.IcNo = staff.StaffIcNo;
          model.TelNo = staff.StaffTelNo;
          model.StaffNo = staff.StaffNo;
          model.RoleType = staff.StaffIsLecturer ? RoleType.Lecturer : RoleType.Admin;

          if (staff.StaffIsLecturer)
          {
            model.LecturerIsCommittee = staff.LecturerIsCommittee;
            if (staff.LecturerIsCommittee)
            {
              model.CourseId = staff.AcadProgramId;
            }
          }
        }
      }

      model.Courses = _context.AcadPrograms
                              .Where(c => c.AcadProgramIsEnabled)
                              .ToList();

      model.RoleSelectList = new SelectList(
          Enum.GetValues(typeof(RoleType))
          .Cast<RoleType>()
          .Select(r => new { Value = (int)r, Text = r.ToString() }),
          "Value",
          "Text",
          model.RoleType
      );

      return View("~/Views/Admin/UserEdit.cshtml", model);
    }


    // POST: Save the edited user
    [Route("UserEdit/{id}/{roleType}"), HttpPost]
    public IActionResult UserEdit(int id, RoleType roleType, UserEditViewModel model)
    {
      // Reload courses for dropdown on error return
      model.Courses = _context.AcadPrograms.Where(c => c.AcadProgramIsEnabled).ToList();

      // Set RoleType to retain the selected value in case of validation error
      model.RoleType = roleType;
      Console.WriteLine($"RoleType value before returning view: {model.RoleType}");


      if (!ModelState.IsValid)
      {
        //// Log validation errors
        //foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
        //{
        //  Console.WriteLine($"Validation Error: {error.ErrorMessage}");
        //}

        model.RoleSelectList = new SelectList(
          Enum.GetValues(typeof(RoleType))
          .Cast<RoleType>()
          .Select(r => new { Value = r, Text = r.ToString() }),
          "Value", "Text", model.RoleType);
        return View("~/Views/Admin/UserEdit.cshtml", model);
      }

      // Handle role-specific updates
      if (roleType == RoleType.Student)
      {
        var student = _context.Students.FirstOrDefault(s => s.StudentId == model.UserId);
        if (student != null)
        {
          student.StudentName = model.Name;
          student.StudentEmail = model.Email;
          student.StudentIcNo = model.IcNo;
          student.StudentTelNo = model.TelNo;
          student.StudentMatricsNo = model.MatricsNo;
          student.StudentCurrentYear = model.CurrentYear ?? 0;
          student.StudentCurrentSemester = model.CurrentSemester ?? 0;
          student.AcadProgramId = model.CourseId;
        }
      }
      else if (roleType == RoleType.Lecturer || roleType == RoleType.Admin)
      {
        var staff = _context.Staffs.FirstOrDefault(s => s.StaffId == model.UserId);
        if (staff != null)
        {
          staff.StaffName = model.Name;
          staff.StaffEmail = model.Email;
          staff.StaffIcNo = model.IcNo;
          staff.StaffTelNo = model.TelNo;
          staff.StaffNo = model.StaffNo;

          if (model.RoleType == RoleType.Lecturer)
          {
            if (model.LecturerIsCommittee.GetValueOrDefault())
            {
              staff.LecturerIsCommittee = true;
              staff.AcadProgramId = model.CourseId; // Set the program for committee
            }
          }
          else
          {
            staff.StaffIsLecturer = false;
          }
        }
      }

      _context.SaveChanges();

      TempData["SuccessMessage"] = "User updated successfully.";

      // Redirect to the User Management page after saving
      return RedirectToAction("Index");
    }


    [Route("UserDelete/{id}/{isActive}/{roleType}"), HttpGet]
    public IActionResult UserStatusChange(int id, bool isActive, string roleType)
    {
      if (roleType == RoleType.Student.ToString())
      {
        var student = _context.Students.Find(id);
        if (student != null)
        {
          student.StudentIsActive = isActive;
          _context.SaveChanges();
        }
      }
      else if (roleType == RoleType.Lecturer.ToString() || roleType == RoleType.Admin.ToString())
      {
        var staff = _context.Staffs.Find(id);
        if (staff != null)
        {
          staff.StaffIsActive = isActive;
          _context.SaveChanges();
        }
      }

      // Redirect to the User Management page
      return RedirectToAction("Index");
    }
  }
}

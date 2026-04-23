using FYP1.Data;
using FYP1.Models;
using FYP1.Models.Enums;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;

namespace FYP1.Controllers
{
  [Route("Committee")]
  public class CommitteeStudentManagementController : Controller
  {
    private readonly FYP1DbContext _context;
    private readonly PasswordHasher<object> _passwordHasher;

    public CommitteeStudentManagementController(FYP1DbContext context)
    {
      _context = context;
      _passwordHasher = new PasswordHasher<object>();
    }

    // Student Management page - Display list of students
    [Route("StudentManagement")]
    public IActionResult Index()
    {
      ViewData["IsCommittee"] = true;
      var students = _context.Students
          .OrderBy(s => s.StudentName)
          .Select(s => new StudentManagementViewModel
          {
            UserId = s.StudentId,
            MatricsNo = s.StudentMatricsNo ?? "",
            Name = s.StudentName,
            Email = s.StudentEmail,
            TelNo = s.StudentTelNo,
            IsActive = s.StudentIsActive,
            ApprovalStatus = s.StudentApproveStatus,
          }).ToList();

      return View("~/Views/Committee/StudentManagement.cshtml", students);
    }

    // Add a new student
    [Route("StudentAdd"), HttpGet]
    public IActionResult StudentAdd()
    {
      var model = new StudentAddViewModel();
      model.Courses = _context.AcadPrograms
          .Where(c => c.AcadProgramIsEnabled)
          .ToList();

      return View("~/Views/Committee/StudentAdd.cshtml", model);
    }

    [Route("StudentAdd"), HttpPost]
    public IActionResult StudentAdd(StudentAddViewModel model, string action)
    {
      // Reload courses for dropdown on error return
      model.Courses = _context.AcadPrograms.Where(c => c.AcadProgramIsEnabled).ToList();

      if (!ModelState.IsValid)
      {
        return View("~/Views/Committee/StudentAdd.cshtml", model);
      }

      // Check if email already exists in Student table
      bool emailExistsInStudent = _context.Students.Any(s => s.StudentEmail == model.Email);
      if (emailExistsInStudent)
      {
        ModelState.AddModelError(nameof(model.Email), "Email is already taken.");
        return View("~/Views/Committee/StudentAdd.cshtml", model);
      }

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

      _context.SaveChanges();

      TempData["SuccessMessage"] = "Student added successfully.";

      if (action == "save_add_another")
      {
        return RedirectToAction("StudentAdd");
      }

      return RedirectToAction("Index");
    }

    // Edit student details
    [Route("StudentEdit/{id}"), HttpGet]
    public IActionResult StudentEdit(int id)
    {
      ViewData["IsCommittee"] = true;
      var student = _context.Students.FirstOrDefault(s => s.StudentId == id);
      if (student == null)
      {
        return NotFound();
      }

      var model = new StudentEditViewModel
      {
        UserId = student.StudentId,
        Name = student.StudentName,
        Email = student.StudentEmail,
        IcNo = student.StudentIcNo,
        TelNo = student.StudentTelNo,
        MatricsNo = student.StudentMatricsNo,
        CurrentYear = student.StudentCurrentYear,
        CurrentSemester = student.StudentCurrentSemester,
        CourseId = student.AcadProgramId
      };

      model.Courses = _context.AcadPrograms
          .Where(c => c.AcadProgramIsEnabled)
          .ToList();

      return View("~/Views/Committee/StudentEdit.cshtml", model);
    }

    [HttpPost]
    [Route("StudentEdit/{id}")]
    public IActionResult StudentEdit(int id, StudentEditViewModel model)
    {
      ViewData["IsCommittee"] = true;
      // Refresh course list for dropdown in case of validation error
      model.Courses = _context.AcadPrograms
          .Where(c => c.AcadProgramIsEnabled)
          .ToList();

      if (!ModelState.IsValid)
      {
        return View("~/Views/Committee/StudentEdit.cshtml", model);
      }

      var student = _context.Students.FirstOrDefault(s => s.StudentId == id);
      if (student == null)
      {
        TempData["ErrorMessage"] = "Student not found.";
        return RedirectToAction("Index");
      }

      // Update student info
      student.StudentName = model.Name;
      student.StudentEmail = model.Email;
      student.StudentIcNo = model.IcNo;
      student.StudentTelNo = model.TelNo;
      student.StudentMatricsNo = model.MatricsNo;
      student.StudentCurrentYear = model.CurrentYear ?? 0;
      student.StudentCurrentSemester = model.CurrentSemester ?? 0;
      student.AcadProgramId = model.CourseId;

      // Only update password if new one is provided
      if (!string.IsNullOrWhiteSpace(model.Password))
      {
        // ⚠️ Replace this with password hashing if you're storing securely
        student.StudentPassword = model.Password;
      }

      _context.SaveChanges();

      TempData["SuccessMessage"] = "Student updated successfully.";
      return RedirectToAction("Index");
    }

    // Enable/Disable student status
    [Route("StudentStatusChange/{id}/{isActive}"), HttpGet]
    public IActionResult StudentStatusChange(int id, bool isActive)
    {
      ViewData["IsCommittee"] = true;
      var student = _context.Students.Find(id);
      if (student != null)
      {
        student.StudentIsActive = isActive;
        _context.SaveChanges();

        // Set TempData message based on the status change
        if (isActive)
        {
          TempData["SuccessMessage"] = "Student status has been activated.";
        }
        else
        {
          TempData["SuccessMessage"] = "Student status has been deactivated.";
        }
      }

      return RedirectToAction("Index");
    }

    [Route("StudentExamSlips/{studentId}")]
    public IActionResult StudentExamSlips(int studentId)
    {
      ViewData["IsCommittee"] = true;
      // Get the student and their exam slips by StudentId
      var student = _context.Students
                            .Include(s => s.ExamSlips)  // Include the exam slips for the student
                            .FirstOrDefault(s => s.StudentId == studentId);

      if (student == null)
      {
        // Handle case if student not found
        return NotFound();
      }

      // Return the view with the student's details and exam slips
      return View("~/Views/Committee/StudentExamSlips.cshtml", student);
    }
  }
}

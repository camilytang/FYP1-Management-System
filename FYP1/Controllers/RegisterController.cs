using FYP1.Data;
using FYP1.Models;
using FYP1.Models.Enums;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;

namespace FYP1.Controllers
{
  [Route("Auth/Register")]
  public class RegisterController : Controller
  {
    private readonly FYP1DbContext _context;
    private readonly PasswordHasher<object> _passwordHasher;

    public RegisterController(FYP1DbContext context)
    {
      _context = context;
      _passwordHasher = new PasswordHasher<object>();
    }

    [HttpGet]
    public IActionResult Index()
    {
      var model = new RegisterViewModel();

      // Load active courses for dropdown
      model.Courses = _context.AcadPrograms
                              .Where(c => c.AcadProgramIsEnabled)
                              .ToList();

      return View("~/Views/Auth/Register.cshtml", model);
    }

    [HttpPost]
    public IActionResult Register(RegisterViewModel model)
    {
      // Reload courses for dropdown on error return
      model.Courses = _context.AcadPrograms.Where(c => c.AcadProgramIsEnabled).ToList();

      if (!ModelState.IsValid)
      {
        return View("~/Views/Auth/Register.cshtml", model);
      }

      // Check if email already exists in Student or Staff tables
      bool emailExistsInStudent = _context.Students.Any(s => s.StudentEmail == model.Email);
      bool emailExistsInStaff = _context.Staffs.Any(s => s.StaffEmail == model.Email);
      if (emailExistsInStudent || emailExistsInStaff)
      {
        ModelState.AddModelError(nameof(model.Email), "Email is already taken.");
        return View("~/Views/Auth/Register.cshtml", model);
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
        };
        newStaff.StaffPassword = _passwordHasher.HashPassword(null, model.Password);
        _context.Staffs.Add(newStaff);
      }

      _context.SaveChanges();

      return RedirectToAction("Index", "Login");
    }
  }
}

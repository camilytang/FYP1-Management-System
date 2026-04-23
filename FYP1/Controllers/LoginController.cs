using Microsoft.AspNetCore.Mvc;
using FYP1.Data;
using FYP1.Models;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using FYP1.Models.Enums;

namespace FYP1.Controllers
{
  public class LoginController : Controller
  {
    private readonly FYP1DbContext _context;
    private readonly PasswordHasher<Student> _studentPasswordHasher;
    private readonly PasswordHasher<Staff> _staffPasswordHasher;

    public LoginController(FYP1DbContext context)
    {
      _context = context;
      _studentPasswordHasher = new PasswordHasher<Student>();
      _staffPasswordHasher = new PasswordHasher<Staff>();
    }

    [HttpGet]
    public IActionResult Index()
    {
      return View("~/Views/Auth/Login.cshtml");
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
      if (!ModelState.IsValid)
        return View("~/Views/Auth/Login.cshtml", model);

      var student = _context.Students.FirstOrDefault(s => s.StudentEmail == model.UserEmail);
      if (student != null)
      {
        var verifyResult = _studentPasswordHasher.VerifyHashedPassword(student, student.StudentPassword, model.UserPassword);
        if (verifyResult == PasswordVerificationResult.Success)
        {
          if (student.StudentApproveStatus != ApprovalStatus.Approved || !student.StudentIsActive)
          {
            ModelState.AddModelError(string.Empty, "Your student account is not active or approved.");
            return View(model);
          }

          var claims = new[]
          {
                        new Claim(ClaimTypes.NameIdentifier, student.StudentId.ToString()),
                        new Claim(ClaimTypes.Name, student.StudentName),
                        new Claim(ClaimTypes.Email, student.StudentEmail),
                        new Claim(ClaimTypes.Role, "Student")
                    };

          var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
          await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

          return RedirectToAction("Index", "Student");
        }
      }

      var staff = _context.Staffs.FirstOrDefault(s => s.StaffEmail == model.UserEmail);
      if (staff != null)
      {
        var verifyResult = _staffPasswordHasher.VerifyHashedPassword(staff, staff.StaffPassword, model.UserPassword);
        if (verifyResult == PasswordVerificationResult.Success)
        {
          if (staff.StaffApproveStatus != ApprovalStatus.Approved || !staff.StaffIsActive)
          {
            ModelState.AddModelError(string.Empty, "Your staff account is not active or approved.");
            return View("~/Views/Auth/Login.cshtml", model);
          }

          string role = staff.StaffIsLecturer ? "Lecturer" : "Admin";

          var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, staff.StaffId.ToString()),
                        new Claim(ClaimTypes.Name, staff.StaffName),
                        new Claim(ClaimTypes.Email, staff.StaffEmail),
                        new Claim(ClaimTypes.Role, role)
                    };

          // Add the IsCommittee claim here
          if (staff.LecturerIsCommittee)
          {
            claims.Add(new Claim("IsCommittee", "true"));
          }

          var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
          await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

          return role == "Lecturer"
              ? RedirectToAction("Index", "Lecturer")
              : RedirectToAction("Index", "Admin");
        }
      }

      ModelState.AddModelError(string.Empty, "Invalid email or password.");
      return View("~/Views/Auth/Login.cshtml", model);
    }
  }
}

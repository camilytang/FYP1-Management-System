using FYP1.Data;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Route("Admin")]
public class AdminProfileController : Controller
{
  private readonly FYP1DbContext _context;
  private readonly ILogger<AdminProfileController> _logger;

  // Constructor
  public AdminProfileController(FYP1DbContext context, ILogger<AdminProfileController> logger)
  {
    _context = context;
    _logger = logger;
  }

  // GET: Admin Profile
  [HttpGet]
  [Route("Profile")]
  public IActionResult Index()
  {
    // Accessing the admin's email or identifier from the claims
    var staffEmail = User.FindFirst(ClaimTypes.Email)?.Value; // Get the email claim

    if (staffEmail == null)
    {
      return Unauthorized(); // User is not authenticated, redirect or show error
    }

    var admin = _context.Staffs
                        .FirstOrDefault(s => s.StaffEmail == staffEmail); // Find the admin by email

    if (admin == null)
    {
      return NotFound(); // Return 404 if the admin is not found
    }

    return View("~/Views/Admin/Profile.cshtml", admin); // Return the admin profile view
  }

  // GET: Admin Profile Edit
  [HttpGet]
  [Route("ProfileEdit/{id}")]
  public async Task<IActionResult> ProfileEdit(int id)
  {
    var admin = await _context.Staffs.FindAsync(id);
    if (admin == null)
    {
      return NotFound();
    }

    // Populate ViewModel for the Edit view
    var model = new StaffProfileViewModel
    {
      StaffId = admin.StaffId,
      StaffName = admin.StaffName,
      StaffIcNo = admin.StaffIcNo,
      StaffEmail = admin.StaffEmail,
      StaffTelNo = admin.StaffTelNo,
      StaffNo = admin.StaffNo
    };

    return View("~/Views/Admin/ProfileEdit.cshtml", model); // Return the Edit form with admin data
  }

  // POST: Admin Profile Edit
  [HttpPost]
  [Route("ProfileEdit/{id}")]
  public async Task<IActionResult> ProfileEdit(StaffProfileViewModel model)
  {
    if (ModelState.IsValid)
    {
      var admin = await _context.Staffs.FindAsync(model.StaffId);
      if (admin == null)
      {
        return NotFound();
      }

      // Update the admin's profile details
      admin.StaffName = model.StaffName;
      admin.StaffIcNo = model.StaffIcNo;
      admin.StaffEmail = model.StaffEmail;
      admin.StaffTelNo = model.StaffTelNo;
      admin.StaffNo = model.StaffNo;

      // Handle password change if a new one is provided
      if (!string.IsNullOrEmpty(model.NewPassword))
      {
        admin.StaffPassword = model.NewPassword; // Hash this password before saving (implement your own password hashing logic)
      }

      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Profile updated successfully!";
      return RedirectToAction("Index");
    }

    return View("~/Views/Admin/ProfileEdit.cshtml", model); // If validation fails, return the model to display errors
  }
}

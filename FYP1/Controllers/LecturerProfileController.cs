using FYP1.Data;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Route("Lecturer")]
public class LecturerProfileController : Controller
{
  private readonly FYP1DbContext _context;
  private readonly ILogger<LecturerProfileController> _logger;

  // Constructor
  public LecturerProfileController(FYP1DbContext context, ILogger<LecturerProfileController> logger)
  {
    _context = context;
    _logger = logger;
  }

  // GET: Lecturer Profile
  [HttpGet]
  [Route("Profile")]
  public IActionResult Index()
  {
    // Accessing the lecturer's email or identifier from the claims
    var staffEmail = User.FindFirst(ClaimTypes.Email)?.Value; // Get the email claim

    if (staffEmail == null)
    {
      return Unauthorized(); // User is not authenticated, redirect or show error
    }

    var lecturer = _context.Staffs
       .FirstOrDefault(s => s.StaffEmail == staffEmail); // Find the lecturer by email


    if (lecturer == null)
    {
      return NotFound(); // Return 404 if the lecturer is not found
    }

    return View("~/Views/Lecturer/Profile.cshtml", lecturer); // Return the lecturer profile view
  }

  // GET: Lecturer Profile Edit
  [HttpGet]
  [Route("ProfileEdit/{id}")]
  public async Task<IActionResult> ProfileEdit(int id)
  {
    var lecturer = await _context.Staffs.FindAsync(id);
    if (lecturer == null)
    {
      return NotFound();
    }

    // Populate ViewModel for the Edit view
    var model = new StaffProfileViewModel
    {
      StaffId = lecturer.StaffId,
      StaffName = lecturer.StaffName,
      StaffIcNo = lecturer.StaffIcNo,
      StaffEmail = lecturer.StaffEmail,
      StaffTelNo = lecturer.StaffTelNo,
      StaffNo = lecturer.StaffNo
    };

    return View("~/Views/Lecturer/ProfileEdit.cshtml", model); // Return the Edit form with lecturer data
  }

  // POST: Lecturer Profile Edit
  [HttpPost]
  [Route("ProfileEdit/{id}")]
  public async Task<IActionResult> ProfileEdit(StaffProfileViewModel model)
  {
    if (ModelState.IsValid)
    {
      var lecturer = await _context.Staffs.FindAsync(model.StaffId);
      if (lecturer == null)
      {
        return NotFound();
      }

      // Update the lecturer's profile details
      lecturer.StaffName = model.StaffName;
      lecturer.StaffIcNo = model.StaffIcNo;
      lecturer.StaffEmail = model.StaffEmail;
      lecturer.StaffTelNo = model.StaffTelNo;
      lecturer.StaffNo = model.StaffNo;

      // Handle password change if a new one is provided
      if (!string.IsNullOrEmpty(model.NewPassword))
      {
        lecturer.StaffPassword = model.NewPassword; // Hash this password before saving (implement your own password hashing logic)
      }

      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Profile updated successfully!";
      return RedirectToAction("Index");
    }

    return View("~/Views/Lecturer/ProfileEdit.cshtml", model); // If validation fails, return the model to display errors
  }
}

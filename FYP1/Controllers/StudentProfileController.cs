using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity; // Add this line
using FYP1.Data; // Assuming your DbContext is here
using FYP1.Models; // Assuming your models (Student, ExamSlip) are here
using FYP1.ViewModels; // Assuming your view models (ExamSlipViewModel, StudentProfileViewModel, LoginViewModel) are here
using Microsoft.AspNetCore.Http; // For IFormFile
using Microsoft.Extensions.Logging; // For logging
using System.Security.Claims; // For accessing User.FindFirstValue
using System; // For DateTime

namespace FYP1.Controllers
{
  [Route("Student")] // This route prefix applies to all actions in this controller
  public class StudentProfileController : Controller
  {
    private readonly FYP1DbContext _context;
    private readonly ILogger<StudentProfileController> _logger;

    // Constructor
    public StudentProfileController(FYP1DbContext context, ILogger<StudentProfileController> logger)
    {
      _context = context;
      _logger = logger;
    }

      [HttpGet]
      [Route("Profile")]
      public IActionResult Index()
      {
      var studentId = User.Identity.Name; // or use a different claim for identity
        var student = _context.Students
            .Include(s => s.ExamSlips)
            .Include(s => s.AcadProgram)
            .FirstOrDefault(s => s.StudentName == studentId);

        if (student == null)
        {
          return NotFound();
        }

        // Filter exam slips based on the current year and semester
        var year = student.StudentCurrentYear;
        var semester = student.StudentCurrentSemester;

        // Filter out the current year and semester for the exam slips
        student.ExamSlips = student.ExamSlips.Where(es => !(es.SlipYear == year && es.SlipSemester == semester)).ToList();

        return View("~/Views/Student/Profile.cshtml", student);
      }

      [HttpGet]
      [Route("ProfileEdit/{id}")]
      public async Task<IActionResult> ProfileEdit(int id)
      {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
          return NotFound();
        }

        // Populate ViewModel
        var model = new StudentProfileViewModel
        {
          StudentId = student.StudentId,
          StudentName = student.StudentName,
          StudentIcNo = student.StudentIcNo,
          StudentEmail = student.StudentEmail,
          StudentTelNo = student.StudentTelNo,
          StudentMatricsNo = student.StudentMatricsNo,
          StudentCurrentYear = student.StudentCurrentYear,
          StudentCurrentSemester = student.StudentCurrentSemester
        };

        return View("~/Views/Student/ProfileEdit.cshtml", model);
      }

      [HttpPost]
      [Route("ProfileEdit/{id}")]
      public async Task<IActionResult> ProfileEdit(StudentProfileViewModel model)
      {
        if (ModelState.IsValid)
        {
          var student = await _context.Students.FindAsync(model.StudentId);
          if (student == null)
          {
            return NotFound();
          }

          // Update student fields
          student.StudentName = model.StudentName;
          student.StudentIcNo = model.StudentIcNo;
          student.StudentEmail = model.StudentEmail;
          student.StudentTelNo = model.StudentTelNo;
          student.StudentMatricsNo = model.StudentMatricsNo;
          student.StudentCurrentYear = model.StudentCurrentYear;
          student.StudentCurrentSemester = model.StudentCurrentSemester;

          // Handle password change if provided
          if (!string.IsNullOrWhiteSpace(model.NewPassword))
          {
            student.StudentPassword = HashPassword(model.NewPassword); // Implement password hashing
          }

          await _context.SaveChangesAsync();

          TempData["SuccessMessage"] = "Profile updated successfully!";
          return RedirectToAction("Index", new { id = student.StudentId });
        }

        return View("~/Views/Student/Profile.cshtml", model);
      }

      // Helper method to hash passwords (you should implement your own hashing logic)
      private string HashPassword(string password)
      {
        // Use a proper hashing function (e.g., bcrypt or SHA256)
        return password; // For demonstration purposes, this should be replaced with a proper hashing algorithm
      }

    // GET: /Student/ExamSlips/{id}
    // This action prepares the ViewModel for displaying and uploading exam slips
    [HttpGet]
    [Route("ExamSlips/{id}")]
    public async Task<IActionResult> ExamSlips(int id)
    {
      // Security check: ensure the logged-in user is authorized to view this student's slips
      var currentStudentId = GetCurrentStudentId();
      if (currentStudentId == 0 || currentStudentId != id)
      {
        TempData["ErrorMessage"] = "Unauthorized access to exam slips.";
        return RedirectToAction("StudentProfile"); // Redirect to their own profile or an access denied page
      }

      var student = await _context.Students
          .Include(s => s.ExamSlips) // Include exam slips related to the student
          .FirstOrDefaultAsync(s => s.StudentId == id); // Use FirstOrDefaultAsync for async ops

      if (student == null)
      {
        return NotFound("Student not found.");
      }

      // Populate ViewModel for the ExamSlips view
      var viewModel = new ExamSlipViewModel
      {
        StudentId = student.StudentId,
        StudentCurrentYear = student.StudentCurrentYear ?? 1,
        StudentCurrentSemester = student.StudentCurrentSemester ?? 1,
        ExamSlips = student.ExamSlips?.ToList() // Ensure it's not null before ToList()
      };

      return View("~/Views/Student/ExamSlips.cshtml", viewModel);
    }

    // POST: /Student/UploadExamSlip
    [HttpPost]
    [Route("UploadExamSlip")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadExamSlip(ExamSlipViewModel model)
    {
      var studentId = GetCurrentStudentId(); // Helper method to get the current student ID from the session

      if (studentId == 0)
      {
        TempData["ErrorMessage"] = "Student not identified. Upload failed.";
        return RedirectToAction("Index", "Login"); // Redirect to login if user is not authenticated
      }

      var student = await _context.Students.FindAsync(studentId);
      if (student == null)
      {
        TempData["ErrorMessage"] = "Student profile not found. Upload failed.";
        return NotFound("Student not found.");
      }

      string matricNo = student.StudentMatricsNo;
      if (string.IsNullOrEmpty(matricNo))
      {
        TempData["ErrorMessage"] = "Student Matric No is missing. Cannot upload files.";
        return RedirectToAction("ExamSlips", new { id = studentId }); // Redirect to the ExamSlips page
      }

      string baseUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", "uploads", $"student_{matricNo}", "exam_slips");

      if (!Directory.Exists(baseUploadPath))
      {
        Directory.CreateDirectory(baseUploadPath);
        _logger.LogInformation("Created upload directory: {baseUploadPath}", baseUploadPath);
      }

      bool anyFileProcessed = false;

      // Iterate through all possible Year/Semester combinations to handle file uploads
      for (int year = 1; year <= 4; year++)
      {
        for (int semester = 1; semester <= 2; semester++)
        {
          string inputName = $"ExamSlip_{year}{semester}";
          IFormFile uploadedFile = HttpContext.Request.Form.Files.FirstOrDefault(f => f.Name == inputName);

          if (uploadedFile != null && uploadedFile.Length > 0)
          {
            anyFileProcessed = true;

            // Validate file type (only allow .jpg, .jpeg, .png)
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
            string fileExtension = Path.GetExtension(uploadedFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
              TempData["ErrorMessage"] = $"Invalid file type for Year {year}, Semester {semester}. Only JPG, JPEG, PNG are allowed.";
              _logger.LogWarning("Invalid file type uploaded for {inputName}: {fileExtension}", inputName, fileExtension);
              continue;
            }

            // Sanitize the filename
            string fileName = Path.GetFileName(uploadedFile.FileName);
            string absoluteFilePath = Path.Combine(baseUploadPath, fileName);
            string relativeFilePath = Path.Combine("files", "uploads", $"student_{matricNo}", "exam_slips", fileName);

            // Check if a slip already exists for this year and semester
            var existingSlip = await _context.ExamSlips
                .FirstOrDefaultAsync(es => es.StudentId == studentId && es.SlipYear == year && es.SlipSemester == semester);

            if (existingSlip != null)
            {
              // Delete the existing file if it exists
              string oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingSlip.SlipPath);
              if (System.IO.File.Exists(oldFilePath))
              {
                try
                {
                  System.IO.File.Delete(oldFilePath);
                  _logger.LogInformation("Deleted old exam slip: {oldFilePath}", oldFilePath);
                }
                catch (Exception ex)
                {
                  _logger.LogError(ex, "Error deleting old exam slip file {oldFilePath}", oldFilePath);
                  TempData["ErrorMessage"] = $"Error deleting old file for Year {year}, Semester {semester}. Please try re-uploading.";
                  continue; // Skip this file and proceed with the next one
                }
              }

              // Update the existing record with the new file path
              existingSlip.SlipPath = relativeFilePath;
              _context.ExamSlips.Update(existingSlip);
              _logger.LogInformation("Updated exam slip for StudentId {studentId}, Year {year}, Semester {semester} with new path: {relativeFilePath}", studentId, year, semester, relativeFilePath);
            }
            else
            {
              // Create a new record if no existing slip is found
              var newSlip = new ExamSlip
              {
                StudentId = studentId,
                SlipYear = year,
                SlipSemester = semester,
                SlipPath = relativeFilePath
              };
              _context.ExamSlips.Add(newSlip);
              _logger.LogInformation("Added new exam slip for StudentId {studentId}, Year {year}, Semester {semester} with path: {relativeFilePath}", studentId, year, semester, relativeFilePath);
            }

            // Save the new file
            try
            {
              using (var stream = new FileStream(absoluteFilePath, FileMode.Create))
              {
                await uploadedFile.CopyToAsync(stream);
              }
              _logger.LogInformation("Successfully saved new file: {absoluteFilePath}", absoluteFilePath);
            }
            catch (Exception ex)
            {
              _logger.LogError(ex, "Error saving new exam slip file {fileName} for StudentId {studentId}, Year {year}, Semester {semester}", fileName, studentId, year, semester);
              TempData["ErrorMessage"] = $"Error saving file for Year {year}, Semester {semester}: {ex.Message}";
            }
          }
        }
      }

      // Save all changes to the database
      try
      {
        await _context.SaveChangesAsync();
        if (anyFileProcessed)
        {
          TempData["SuccessMessage"] = "Exam slips uploaded and updated successfully!";
        }
        else
        {
          TempData["InfoMessage"] = "No new files were selected for upload.";
        }
      }
      catch (DbUpdateException dbEx)
      {
        _logger.LogError(dbEx, "Database error during exam slip save for StudentId {studentId}", studentId);
        TempData["ErrorMessage"] = "A database error occurred while saving your exam slips.";
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "An unexpected error occurred during exam slip save for StudentId {studentId}", studentId);
        TempData["ErrorMessage"] = "An unexpected error occurred.";
      }

      // Redirect to refresh the Exam Slips view
      return RedirectToAction("ExamSlips", new { id = studentId });
    }

    private int GetCurrentStudentId()
    {
      if (User.Identity.IsAuthenticated)
      {
        // Retrieve the student ID stored in the claims, assuming it's in the ClaimTypes.NameIdentifier.
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int studentId))
        {
          return studentId;
        }
        else
        {
          _logger.LogWarning("Claim {ClaimType} is missing or invalid for the authenticated user.", ClaimTypes.NameIdentifier);
        }
      }
      else
      {
        _logger.LogInformation("User is not authenticated when trying to get Student ID.");
      }

      return 0; // Return 0 if no valid student ID found or if the user is not authenticated.
    }
  }
}

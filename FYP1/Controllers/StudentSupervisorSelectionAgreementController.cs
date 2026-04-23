using FYP1.Data;
using FYP1.Models.Enums;
using FYP1.Models;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace FYP1.Controllers
{
  [Route("Student")]
  public class StudentSupervisorSelectionAgreementController : Controller
  {
    private readonly FYP1DbContext _context;
    private readonly FileStorageService _fileStorageService;
    private readonly ILogger<StudentSupervisorSelectionAgreementController> _logger;

    public StudentSupervisorSelectionAgreementController(FYP1DbContext context, FileStorageService fileStorageService, ILogger<StudentSupervisorSelectionAgreementController> logger)
    {
      _context = context;
      _fileStorageService = fileStorageService;
      _logger = logger;
    }

    // Helper method to get the current student's ID from claims
    private int GetCurrentStudentId()
    {
      var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      return int.Parse(studentId);
    }

    [Route("SupervisorSelectionAgreement/{staffNo}"), HttpGet]
    public IActionResult Index(string staffNo)
    {
      _logger.LogInformation("Starting Index method for staffNo: {staffNo}", staffNo);

      var studentId = GetCurrentStudentId(); // Get the logged-in student's ID
      _logger.LogInformation("Retrieved Student ID: {studentId}", studentId);

      // Retrieve the student object
      var student = _context.Students.FirstOrDefault(s => s.StudentId == studentId);
      if (student == null)
      {
        _logger.LogWarning("Student with ID {studentId} not found", studentId);
        return NotFound("Student not found");
      }

      // Retrieve the supervisor's StaffId based on StaffNo
      var supervisor = _context.Staffs.FirstOrDefault(s => s.StaffNo == staffNo);
      if (supervisor == null)
      {
        _logger.LogWarning("Supervisor with staffNo {staffNo} not found", staffNo);
        return NotFound(); // Supervisor doesn't exist
      }

      _logger.LogInformation("Found supervisor: {supervisorName}", supervisor.StaffName);

      // Now supervisor.StaffId will be the valid foreign key for SupervisorId
      int supervisorIdFromDb = supervisor.StaffId;

      // Check if an existing agreement exists for this student and supervisor
      var agreement = _context.Agreements
          .FirstOrDefault(a => a.StudentId == studentId && a.SupervisorId == supervisorIdFromDb);


      if (agreement == null)
      {
        _logger.LogInformation("No existing agreement found, creating new agreement for Student ID: {studentId} and Supervisor ID: {supervisorId}", studentId, supervisorIdFromDb);
        agreement = new Agreement
        {
          AgtStudSignDateTime = DateTime.MinValue,
          AgtStudSignPath = null,
          AgtSvSignDateTime = null,
          AgtSvSignPath = null,
          AgtIsSubmitted = false,
          AgtApproveStatus = null,
          AgtApprovalDate = null,
          AgtCommitteeComment = null,
          StudentId = studentId, // Set the logged-in student ID
          SupervisorId = supervisorIdFromDb // Set the supervisorId from StaffId
        };

        // Add the new agreement to the database
        _context.Agreements.Add(agreement);
        _context.SaveChanges();
        _logger.LogInformation("New agreement created and saved.");
      }

      // Prepare the ViewModel with the agreement (either existing or newly created)
      var viewModel = new SupervisorSelectionAgreementViewModel
      {
        Agreement = agreement,
        Supervisor = supervisor,
        Student = student,
        IsAgreementSigned = !string.IsNullOrEmpty(agreement.AgtStudSignPath),
        IsAgreementSubmitted = agreement.AgtIsSubmitted,
        SupervisorName = agreement.Supervisor?.StaffName ?? "No supervisor assigned",
        StatusMessage = GetStatusMessage(agreement), // Status message based on the current state of the agreement
        SupervisorSignedPath = agreement.AgtSvSignPath,
        SupervisorUploadDateTime = agreement.AgtSvSignDateTime != DateTime.MinValue
                                      ? agreement.AgtSvSignDateTime.ToString()
                                      : "Not uploaded yet",
        StudentUploadDateTime = agreement.AgtStudSignDateTime != DateTime.MinValue
                                      ? agreement.AgtStudSignDateTime.ToString()  // Or just use the DateTime directly
                                      : "Not uploaded yet",
        StudentSignedPath = string.IsNullOrEmpty(agreement.AgtStudSignPath) ? "No file uploaded" : agreement.AgtStudSignPath,
        // Populate committee approval information
        CommitteeApprovalStatus = agreement.AgtApproveStatus,
        CommitteeApprovalDate = agreement.AgtApproveStatus == ApprovalStatus.Pending ? null : agreement.AgtApprovalDate,
        CommitteeComment = agreement.AgtCommitteeComment 
      };

      // Log the view model preparation with the file name
      _logger.LogInformation("Prepared ViewModel for Supervisor Selection Agreement with StudentSignedPath: {StudentSignedPath}",
          viewModel.StudentSignedPath);

      return View("~/Views/Student/SupervisorSelectionAgreement.cshtml", viewModel);
    }

    // Get status message based on current agreement state
    private string GetStatusMessage(Agreement agreement)
    {
      if (string.IsNullOrEmpty(agreement.AgtStudSignPath)) return "Please upload your signed agreement.";

      // If the supervisor has signed, but the student hasn't submitted to committee
      if (!string.IsNullOrEmpty(agreement.AgtSvSignPath) && !agreement.AgtIsSubmitted)
      {
        return "Your supervisor has signed the agreement. Please submit it to the committee.";
      }

      if (agreement.AgtIsSubmitted)
      {
        if (agreement.AgtApproveStatus == ApprovalStatus.Approved)
        {
          return "Your selection has been approved.";
        }
        else if (agreement.AgtApproveStatus == ApprovalStatus.Rejected)
        {
          return "Your selection has been rejected. Please reselect a supervisor.";
        }
        else
        {
          return "Your agreement is with the committee for review.";
        }
      }

      return "Your file is submitted. Waiting for supervisor approval.";
    }

    // POST: /Student/UploadAgreement
    [Route("UploadAgreement"), HttpPost]
    public async Task<IActionResult> UploadAgreement(IFormFile AgtStudSignPath, string staffNo)
    {
      var studentId = GetCurrentStudentId();
      var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == studentId);

      if (student == null)
      {
        _logger.LogWarning("Student with ID {studentId} not found during UploadAgreement POST.", studentId);
        TempData["ErrorMessage"] = "Student profile not found. Please log in again.";
        return RedirectToAction("Login", "Account");
      }

      var supervisor = await _context.Staffs.FirstOrDefaultAsync(s => s.StaffNo == staffNo);
      if (supervisor == null)
      {
        _logger.LogWarning("Supervisor with staffNo {staffNo} not found during UploadAgreement POST.", staffNo);
        TempData["ErrorMessage"] = "Associated supervisor not found.";
        return RedirectToAction("Index", new { staffNo = staffNo }); // Redirect to Index of THIS controller
      }

      // FIX: Removed the AgtApproveStatus == ApprovalStatus.Pending from this lookup.
      // Now it will find the agreement based on StudentId and SupervisorId,
      // regardless of its current approval status. This is critical because
      // new agreements are created with AgtApproveStatus = null or Pending,
      // and might change status later.
      var agreement = await _context.Agreements
                                  .FirstOrDefaultAsync(a => a.StudentId == studentId && a.SupervisorId == supervisor.StaffId);

      if (agreement == null)
      {
        // This scenario should ideally not happen if the GET Index method always creates it.
        // However, it's a good fallback for robustness.
        _logger.LogError("Agreement not found for Student ID {studentId} and Supervisor ID {supervisorId} during UploadAgreement POST. This should have been created by GET Index.", studentId, supervisor.StaffId);
        TempData["ErrorMessage"] = "Agreement record not found. Please try reloading the page.";
        return RedirectToAction("Index", new { staffNo = staffNo });
      }

      if (AgtStudSignPath != null && AgtStudSignPath.Length > 0)
      {
        string matricNo = student.StudentMatricsNo;
        if (string.IsNullOrEmpty(matricNo))
        {
          _logger.LogError("Student Matric No is missing for Student ID {studentId}.", studentId);
          TempData["ErrorMessage"] = "Student Matric No is missing. Cannot upload file.";
          return RedirectToAction("Index", new { staffNo = staffNo });
        }

        string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", "uploads", $"student_{matricNo}", "agreement");

        if (!Directory.Exists(folderPath))
        {
          Directory.CreateDirectory(folderPath);
          _logger.LogInformation("Created directory: {folderPath}", folderPath);
        }

        // Use the file storage service if available, or direct Path.Combine if not
        // This example uses direct Path.Combine as per your original code.
        string fileName = AgtStudSignPath.FileName;
        string relativeFilePath = Path.Combine("files", "uploads", $"student_{matricNo}", "agreement", fileName);
        string absoluteFilePath = Path.Combine(folderPath, fileName);

        // Delete existing student-signed file if present
        if (!string.IsNullOrEmpty(agreement.AgtStudSignPath))
        {
          string existingFileAbsolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", agreement.AgtStudSignPath);
          if (System.IO.File.Exists(existingFileAbsolutePath))
          {
            try
            {
              System.IO.File.Delete(existingFileAbsolutePath);
              _logger.LogInformation("Old student file deleted: {existingFileAbsolutePath}", existingFileAbsolutePath);
            }
            catch (Exception ex)
            {
              _logger.LogError(ex, "Error deleting old student file: {existingFileAbsolutePath}", existingFileAbsolutePath);
              TempData["ErrorMessage"] = "Error deleting previous file. Please try again.";
              return RedirectToAction("Index", new { staffNo = staffNo });
            }
          }
        }

        // Save the new file
        try
        {
          using (var stream = new FileStream(absoluteFilePath, FileMode.Create))
          {
            await AgtStudSignPath.CopyToAsync(stream);
          }
          _logger.LogInformation("New student file saved to: {absoluteFilePath}", absoluteFilePath);
        }
        catch (Exception ex)
        {
          _logger.LogError(ex, "Error saving new student file for Student ID {studentId}.", studentId);
          TempData["ErrorMessage"] = "Error while saving your file. Please try again.";
          return StatusCode(500); // More appropriate than redirecting on server error
        }

        // Update agreement properties
        agreement.AgtStudSignPath = relativeFilePath;
        agreement.AgtStudSignDateTime = DateTime.Now;

        // If the agreement was rejected and the student re-uploads, you might want to reset its status
        if (agreement.AgtApproveStatus == ApprovalStatus.Rejected)
        {
          agreement.AgtApproveStatus = ApprovalStatus.Pending;
          agreement.AgtIsSubmitted = false; // Reset submission status if it was rejected and re-uploaded
          _logger.LogInformation("Agreement status reset to Pending for Student ID {studentId} after re-upload.", studentId);
        }
      }
      else
      {
        TempData["ErrorMessage"] = "No file selected for upload.";
        return RedirectToAction("Index", new { staffNo = staffNo });
      }

      // Save changes to the database
      try
      {
        await _context.SaveChangesAsync();
        _logger.LogInformation("Agreement for Student ID {StudentId} updated successfully in DB.", studentId);
        TempData["SuccessMessage"] = "Your agreement has been uploaded successfully!";
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error saving agreement changes to database for StudentId {StudentId}.", studentId);
        TempData["ErrorMessage"] = "A database error occurred. Please try again.";
      }

      // Redirect to the Index action of THIS controller to refresh the view
      return RedirectToAction("Index", new { staffNo = staffNo });
    }


    // POST: /Student/SubmitToCommittee (For Student to submit the agreement after Supervisor's document is uploaded)
    [Route("SubmitToCommittee/{id}"), HttpPost]
    public async Task<IActionResult> SubmitToCommittee(int id)
    {
      var studentId = GetCurrentStudentId();
      // Remove the AgtApproveStatus == ApprovalStatus.Pending condition here
      var agreement = await _context.Agreements
          .Include(a => a.Supervisor) 
          .FirstOrDefaultAsync(a => a.AgtId == id && a.StudentId == studentId);

      if (agreement == null || string.IsNullOrEmpty(agreement.AgtSvSignPath))
      {
        // Log this scenario for debugging
        _logger.LogWarning("Agreement with ID {id} not found for student {studentId}, or supervisor's signature is missing. Returning NotFound.", id, studentId);
        return NotFound();
      }

      // Mark the agreement as submitted for committee review
      agreement.AgtIsSubmitted = true;
      // Ensure the status is set to Pending for committee review upon submission
      agreement.AgtApproveStatus = ApprovalStatus.Pending;
      await _context.SaveChangesAsync();

      // After successful submission, redirect to the Index action of THIS controller
      // You need to pass the staffNo to the Index action.
      // The staffNo is available in the 'agreement' object through its Supervisor navigation property.
      // Make sure Supervisor is loaded (e.g., using .Include() in the initial query or by lazy loading).
      // If not, you might need to fetch the supervisor first or pass the staffNo from the view.

      // To ensure Supervisor is loaded, you could eagerly load it:
      // var agreement = await _context.Agreements.Include(a => a.Supervisor)
      //     .FirstOrDefaultAsync(a => a.AgtId == id && a.StudentId == studentId);

      // Assuming agreement.Supervisor is populated:
      if (agreement.Supervisor == null)
      {
        _logger.LogError("Supervisor not found for agreement ID {agreementId} during submission redirect.", agreement.AgtId);
        // Fallback: If supervisor is unexpectedly null, handle gracefully
        TempData["ErrorMessage"] = "Submission successful, but could not determine supervisor for redirect.";
        return RedirectToAction("Index", "Student", new { staffNo = "defaultStaffNoOrHandleError" }); // Provide a fallback staffNo
      }

      TempData["SuccessMessage"] = "Agreement submitted to committee successfully!";
      return RedirectToAction("Index", new { staffNo = agreement.Supervisor.StaffNo });
    }
  }
}

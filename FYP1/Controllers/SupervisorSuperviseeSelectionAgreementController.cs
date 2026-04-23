using FYP1.Data;
using FYP1.Models;
using FYP1.Models.Enums;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.IO;
using System.Threading.Tasks;
using System;

namespace FYP1.Controllers
{
  [Route("Supervisor")]
  public class SupervisorSuperviseeSelectionAgreementController : Controller
  {
    private readonly FYP1DbContext _context;

    public SupervisorSuperviseeSelectionAgreementController(FYP1DbContext context)
    {
      _context = context;
    }

    [Route("AgreementDetails/{agreementId}")]
    public IActionResult AgreementDetails(int agreementId)
    {
      var supervisorId = GetCurrentSupervisorId();  // Get the current logged-in supervisor's ID

      // Fetch the agreement using the AgreementId
      var agreement = _context.Agreements
          .Include(a => a.Student)
          .Include(a => a.Supervisor)
          .FirstOrDefault(a => a.AgtId == agreementId && a.SupervisorId == supervisorId);

      if (agreement == null)
      {
        // If no agreement is found, return a NotFound result
        return NotFound("Agreement not found.");
      }

      // Prepare the ViewModel with the agreement data
      var viewModel = new SupervisorSelectionAgreementViewModel
      {
        Agreement = agreement,
        SupervisorName = agreement.Supervisor?.StaffName,
        StatusMessage = agreement.AgtIsSubmitted ? "Agreement has been submitted." : "Please upload your signed agreement.",
        SupervisorSignedPath = agreement.AgtSvSignPath,
        StudentSignedPath = agreement.AgtStudSignPath,
        StudentUploadDateTime = agreement.AgtStudSignDateTime?.ToString() ?? "Not uploaded yet",
        SupervisorUploadDateTime = agreement.AgtSvSignDateTime?.ToString() ?? "Not uploaded yet",
        IsAgreementSubmitted = agreement.AgtIsSubmitted,
        // Populate committee approval information
        CommitteeApprovalStatus = agreement.AgtApproveStatus,
        CommitteeApprovalDate = agreement.AgtApproveStatus == ApprovalStatus.Pending ? null : agreement.AgtApprovalDate,
        CommitteeComment = agreement.AgtCommitteeComment
      };

      return View("~/Views/Supervisor/SuperviseeSelectionAgreement.cshtml", viewModel);
    }

    // POST: /Lecturer/UploadAgreement
    [Route("UploadAgreement"), HttpPost]
    public async Task<IActionResult> UploadAgreement(IFormFile AgtSvSignPath, int agreementId)
    {
      var supervisorId = GetCurrentSupervisorId();

      // Retrieve the supervisor from the Staffs table based on the supervisor's ID
      var supervisor = await _context.Staffs.FirstOrDefaultAsync(s => s.StaffId == supervisorId);

      if (supervisor == null)
      {
        return NotFound("Supervisor not found");
      }

      // Retrieve the agreement based on AgreementId and SupervisorId
      var agreement = await _context.Agreements
          .FirstOrDefaultAsync(a => a.AgtId == agreementId && a.SupervisorId == supervisorId);

      if (agreement == null)
      {
        return NotFound("Agreement not found");
      }

      // If there's a file uploaded
      if (AgtSvSignPath != null && AgtSvSignPath.Length > 0)
      {
        string staffNo = supervisor.StaffNo;
        if (string.IsNullOrEmpty(staffNo))
        {
          return BadRequest("Staff No is missing");
        }

        // Use supervisor's StaffNo to create the folder path
        string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", "uploads", $"supervisor_{supervisor.StaffNo}", "agreement");

        // Ensure the directory exists, create it if it doesn't
        if (!Directory.Exists(folderPath))
        {
          Directory.CreateDirectory(folderPath);
        }

        // Check if the previous file exists and delete it
        if (!string.IsNullOrEmpty(agreement.AgtSvSignPath))
        {
          string existingFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", agreement.AgtSvSignPath);
          if (System.IO.File.Exists(existingFilePath))
          {
            try
            {
              System.IO.File.Delete(existingFilePath); // Delete the old file
            }
            catch (Exception ex)
            {
              return StatusCode(500, $"Error while deleting the old file: {ex.Message}");
            }
          }
        }

        // Define the new file path for the supervisor's signed agreement
        string fileName = AgtSvSignPath.FileName;
        string relativeFilePath = Path.Combine("files", "uploads", $"supervisor_{supervisor.StaffNo}", "agreement", fileName);

        // Save the new agreement file
        try
        {
          using (var stream = new FileStream(Path.Combine(folderPath, fileName), FileMode.Create))
          {
            await AgtSvSignPath.CopyToAsync(stream);
          }
        }
        catch (Exception)
        {
          return StatusCode(500, "Error while saving the file.");
        }

        // Update the agreement with the supervisor's signed file path and timestamp
        agreement.AgtSvSignPath = relativeFilePath;
        agreement.AgtSvSignDateTime = DateTime.Now;

        // Save the changes to the database
        await _context.SaveChangesAsync();
      }

      // Now, prepare the ViewModel to pass to the view after the update
      //var viewModel = new SupervisorSelectionAgreementViewModel
      //{
      //  Agreement = agreement,
      //  SupervisorName = agreement.Supervisor?.StaffName,
      //  StatusMessage = "Supervisor's signed agreement uploaded successfully.",
      //  SupervisorSignedPath = agreement.AgtSvSignPath,
      //  SupervisorUploadDateTime = agreement.AgtSvSignDateTime?.ToString() ?? "Not uploaded yet"
      //};

      var viewModel = new SupervisorSelectionAgreementViewModel
      {
        Agreement = agreement,
        SupervisorName = agreement.Supervisor?.StaffName,
        StatusMessage = "Supervisor's signed agreement uploaded successfully.",
        SupervisorSignedPath = agreement.AgtSvSignPath,
        StudentSignedPath = agreement.AgtStudSignPath,
        StudentUploadDateTime = agreement.AgtStudSignDateTime?.ToString() ?? "Not uploaded yet",
        SupervisorUploadDateTime = agreement.AgtSvSignDateTime?.ToString() ?? "Not uploaded yet",
        IsAgreementSubmitted = agreement.AgtIsSubmitted,
        // Populate committee approval information
        CommitteeApprovalStatus = agreement.AgtApproveStatus,
        CommitteeApprovalDate = agreement.AgtApproveStatus == ApprovalStatus.Pending ? null : agreement.AgtApprovalDate,
        CommitteeComment = agreement.AgtCommitteeComment
      };

      // Redirect to the same page to show updated agreement details
      return RedirectToAction("AgreementDetails", new { agreementId = agreementId });
    }


    // Helper method to get the current supervisor's ID from claims
    private int GetCurrentSupervisorId()
    {
      var supervisorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      return int.Parse(supervisorId);
    }
  }
}

using FYP1.Data;
using FYP1.Models.Enums;
using FYP1.Models.ViewModels;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;

namespace FYP1.Controllers
{
  [Route("Committee")]
  public class CommitteeSupervisionApprovalController : Controller
  {
    private readonly FYP1DbContext _context;

    public CommitteeSupervisionApprovalController(FYP1DbContext context)
    {
      _context = context;
    }

    // Route to handle Supervisor Selection History with Filtering by Status and Academic Program of the Logged-In Lecturer
    [Route("SupervisionApproval")]
    public IActionResult Index(string statusFilter = "Pending")
    {
      ViewData["IsCommittee"] = true;

      // Retrieve the logged-in lecturer's StaffId from the claims
      var staffId = User.FindFirstValue(ClaimTypes.NameIdentifier);

      if (staffId == null)
      {
        return NotFound("Lecturer not found");
      }

      // Get the lecturer's academic program ID based on their StaffId
      var lecturer = _context.Staffs.FirstOrDefault(s => s.StaffId.ToString() == staffId);
      if (lecturer == null)
      {
        return NotFound("Lecturer not found");
      }

      // Retrieve the academic program ID of the logged-in lecturer
      var lecturerAcadProgramId = lecturer.AcadProgramId;

      // Define the query to get agreements from the database, including related data
      var query = _context.Agreements
          .Include(a => a.Student)       // Include the related Student entity
          .Include(a => a.Supervisor)    // Include the related Supervisor entity
          .AsQueryable();

      // Filter agreements where the student's academic program matches the logged-in lecturer's program
      query = query.Where(a => a.Student.AcadProgramId == lecturerAcadProgramId);

      // If a status filter is provided, filter the results by the selected approval status
      if (!string.IsNullOrEmpty(statusFilter))
      {
        ApprovalStatus status;
        if (Enum.TryParse(statusFilter, out status))
        {
          query = query.Where(a => a.AgtApproveStatus == status);
        }
      }

      // Select the data into the ViewModel, including AgreementId and CurrentStatusFilter
      var supervisionData = query
          .Select(a => new SupervisionApprovalViewModel
          {
            AgreementId = a.AgtId,
            StudentId = a.StudentId,
            StudentMatricsNo = a.Student.StudentMatricsNo,
            StudentName = a.Student.StudentName,
            SupervisorName = a.Supervisor.StaffName,
            SupervisorStaffNo = a.Supervisor.StaffNo,
            AgreementStatus = a.AgtApproveStatus,
            AgtCommitteeComment = a.AgtCommitteeComment,
            CurrentStatusFilter = statusFilter // Add CurrentStatusFilter to ViewModel
          }).ToList();

      // Create the ViewModel instance and assign the list to the SupervisionApprovalList property
      var model = new SupervisionApprovalViewModel
      {
        SupervisionApprovalList = supervisionData, // Set the list of supervision approvals here
        CurrentStatusFilter = statusFilter // Pass the filter directly to the view model
      };

      // Pass the data to the view
      return View("~/Views/Committee/SupervisionApproval.cshtml", model);
    }

    // Route to compare supervisor and student based on AgreementId
    [Route("SupervisionDetails/{agreementId}")]
    public IActionResult SupervisionDetails(int agreementId)
    {
      ViewData["IsCommittee"] = true;
      var agreement = _context.Agreements
          .Where(a => a.AgtId == agreementId)
          .Include(a => a.Student)
          .Include(a => a.Student.AcadProgram)
          .Include(a => a.Supervisor)
          .FirstOrDefault();

      if (agreement == null)
      {
        return NotFound();
      }

      // Get the current logged-in committee member (from claims)
      var committeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      var committee = _context.Staffs
          .Where(s => s.StaffId.ToString() == committeeId)
          .FirstOrDefault();

      // Prepare the ViewModel
      var comparisonData = new SupervisionDetailsViewModel
      {
        AgreementId = agreementId,
        // Student Information
        StudentName = agreement.Student.StudentName,
        StudentMatricsNo = agreement.Student.StudentMatricsNo,
        StudentEmail = agreement.Student.StudentEmail,
        StudentTelNo = agreement.Student.StudentTelNo,
        // StudentProgram = agreement.Student.AcadProgram?.AcadProgramName ?? "No Program Assigned",

        // Supervisor Information
        SupervisorName = agreement.Supervisor.StaffName,
        SupervisorStaffNo = agreement.Supervisor.StaffNo,
        SupervisorEmail = agreement.Supervisor.StaffEmail,
        SupervisorTelNo = agreement.Supervisor.StaffTelNo,

        // Committee Information (for the committee that approved/rejected)
        CommitteeName = committee?.StaffName,
        CommitteeStaffNo = committee?.StaffNo,
        CommitteeEmail = committee?.StaffEmail,
        CommitteeTelNo = committee?.StaffTelNo,
        CommitteeComment = agreement.AgtCommitteeComment,

        // Document path for download
        SvSignedPath = agreement.AgtSvSignPath,
        ApprovalDate = agreement.AgtApprovalDate ?? DateTime.MinValue,
        ApprovalStatus = agreement.AgtApproveStatus
      };

      return View("~/Views/Committee/SupervisionDetails.cshtml", comparisonData);
    }

    // Route to approve/reject and add comment
    [Route("SubmitApproval"), HttpPost]
    public IActionResult SubmitApproval(int agreementId, string action, string comment)
    {
      // ViewData["IsCommittee"] = true;
      var agreement = _context.Agreements
          .Where(a => a.AgtId == agreementId)
          .FirstOrDefault();

      if (agreement == null)
      {
        return NotFound();
      }

      // Set the approval status based on action
      if (action == "Approve")
      {
        agreement.AgtApproveStatus = ApprovalStatus.Approved;
      }
      else if (action == "Reject")
      {
        agreement.AgtApproveStatus = ApprovalStatus.Rejected;
      }

      // Add comment and set the approval date
      agreement.AgtCommitteeComment = comment;
      agreement.AgtApprovalDate = DateTime.Now;

      // Get the logged-in committee member ID from claims
      var committeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      agreement.CommitteeId = int.Parse(committeeId);

      _context.SaveChanges();

      return RedirectToAction("SupervisionDetails", new { agreementId = agreementId });
    }
  }
}

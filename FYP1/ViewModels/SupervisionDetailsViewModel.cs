using FYP1.Models.Enums;

namespace FYP1.ViewModels
{
  public class SupervisionDetailsViewModel
  {
    public int AgreementId { get; set; }
    // Student Information
    public string StudentName { get; set; }
    public string StudentMatricsNo { get; set; }
    public string StudentEmail { get; set; }
    public string StudentTelNo { get; set; }
    // public string StudentProgram { get; set; }  // Example: The student's program

    // Supervisor Information
    public string SupervisorName { get; set; }
    public string SupervisorStaffNo { get; set; }
    public string SupervisorEmail { get; set; }
    public string SupervisorTelNo { get; set; }

    // Committee Information (for the committee that approved/rejected)
    public string CommitteeName { get; set; }
    public string CommitteeStaffNo { get; set; }
    public string CommitteeEmail { get; set; }
    public string CommitteeTelNo { get; set; }
    public string CommitteeComment { get; set; }

    // Document path for download
    public string SvSignedPath { get; set; }

    // Approval status
    public DateTime? ApprovalDate { get; set; }
    public ApprovalStatus? ApprovalStatus { get; set; }
  }
}

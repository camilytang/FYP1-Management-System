using FYP1.Models;
using FYP1.Models.Enums;

namespace FYP1.ViewModels
{
  public class SuperviseeViewModel
  {
    public List<SuperviseeHistoryItem> SuperviseeHistory { get; set; } = new List<SuperviseeHistoryItem>();
    // The current selected status filter (Pending, Approved, Rejected)
    public string CurrentStatusFilter { get; set; }  // Add status filter for tab functionality
  }

  public class SuperviseeHistoryItem
  {
    public int SelectionId { get; set; }
    public DateTime SelectionDateTime { get; set; }
    public string StudentName { get; set; }
    public string StudentMatricsNo { get; set; }
    public string StudentEmail { get; set; }
    public string StudentTelNo { get; set; }
    public ApprovalStatus SelectionApproveStatus { get; set; }
    public int? AgreementId { get; set; }
    public bool AgtIsSubmitted { get; set; }
    public ApprovalStatus? CommitteeApprovalStatus { get; set; }  // Add Committee Approval Status
  }
}

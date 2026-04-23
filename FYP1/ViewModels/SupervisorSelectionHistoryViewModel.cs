using FYP1.Models.Enums;

namespace FYP1.ViewModels
{
  public class SupervisorSelectionHistoryViewModel
  {
    public List<SupervisorSelectionHistory> SelectionHistory { get; set; } = new List<SupervisorSelectionHistory>();
  }

  public class SupervisorSelectionHistory
  {
    public DateTime SelectionDateTime { get; set; }
    public string SupervisorName { get; set; }
    public string SupervisorStaffNo { get; set; }   // Add Staff No here
    public string SupervisorEmail { get; set; }     // Add Email here
    public string SupervisorTelNo { get; set; }     // Add Phone here
    public ApprovalStatus SelectionApproveStatus { get; set; }
  }
}

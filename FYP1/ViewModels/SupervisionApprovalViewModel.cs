using FYP1.Models.Enums;

namespace FYP1.Models.ViewModels
{
  public class SupervisionApprovalViewModel
  {
    public int AgreementId { get; set; }
    public int StudentId { get; set; }
    public string StudentMatricsNo { get; set; }
    public string StudentName { get; set; }
    public string SupervisorName { get; set; }
    public string SupervisorStaffNo { get; set; }
    public ApprovalStatus? AgreementStatus { get; set; }
    public string? AgtCommitteeComment { get; set; } // Comment from the committee

    public string CurrentStatusFilter { get; set; }
    public List<SupervisionApprovalViewModel> SupervisionApprovalList { get; set; }
  }
}

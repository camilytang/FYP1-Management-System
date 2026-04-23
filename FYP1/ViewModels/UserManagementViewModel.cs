using FYP1.Models.Enums;

namespace FYP1.ViewModels
{
  public class UserManagementViewModel
  {
    public int UserId { get; set; }
    public string IdNumber { get; set; }  // StaffNo or MatricsNo
    public string Name { get; set; }
    public string Email { get; set; }
    public string TelNo { get; set; }
    public RoleType RoleType { get; set; }
    public ApprovalStatus ApprovalStatus { get; set; }
    public bool IsActive { get; set; }
  }
}

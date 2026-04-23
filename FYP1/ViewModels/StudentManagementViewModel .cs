using FYP1.Models.Enums;

namespace FYP1.ViewModels
{
  public class StudentManagementViewModel
  {
    public int UserId { get; set; }
    public string MatricsNo { get; set; } // Matric Number
    public string Name { get; set; }
    public string Email { get; set; }
    public string TelNo { get; set; }
    public bool IsActive { get; set; }
    public ApprovalStatus ApprovalStatus { get; set; }
  }
}

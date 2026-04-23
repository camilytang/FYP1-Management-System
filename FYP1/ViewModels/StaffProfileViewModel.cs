using System.ComponentModel.DataAnnotations;

namespace FYP1.ViewModels
{
  public class StaffProfileViewModel
  {
    public int StaffId { get; set; }

    [Required]
    [Display(Name = "Full Name")]
    public string StaffName { get; set; }

    [Required]
    [Display(Name = "IC Number")]
    public string StaffIcNo { get; set; }

    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string StaffEmail { get; set; }

    [Required]
    [Display(Name = "Phone Number")]
    public string StaffTelNo { get; set; }

    [Display(Name = "Staff Number")]
    public string StaffNo { get; set; }

    // New password for updating password
    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    public string? NewPassword { get; set; }

    // Confirm password for validation
    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm New Password")]
    public string? ConfirmNewPassword { get; set; }
  }
}

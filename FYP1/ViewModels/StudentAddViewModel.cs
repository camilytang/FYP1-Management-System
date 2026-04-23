using FYP1.Models.Enums;
using FYP1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FYP1.ViewModels
{
  public class StudentAddViewModel
  {
    // Common fields
    [Required(ErrorMessage = "Full name is required.")]
    [Display(Name = "Full Name")]
    public string Name { get; set; }

    [Required(ErrorMessage = "IC Number is required.")]
    [Display(Name = "IC Number")]
    public string IcNo { get; set; }

    [Required(ErrorMessage = "UTM Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [Display(Name = "UTM Email")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Telephone number is required.")]
    [Display(Name = "Tel No.")]
    public string TelNo { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; }

    [Required(ErrorMessage = "Confirm Password is required.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; }

    // UserId for identifying the user when editing (not required for new users)
    public int? UserId { get; set; }  // Nullable to handle both new users and editing existing ones

    // Fields specific to Student
    [Display(Name = "Matrics No")]
    public string? MatricsNo { get; set; }
    [Display(Name = "Current Year")]
    public int? CurrentYear { get; set; }
    [Display(Name = "Current Semester")]
    public int? CurrentSemester { get; set; }
    [Display(Name = "Course")]
    public int? CourseId { get; set; }


    // List of courses for dropdown
    public List<AcadProgram> Courses { get; set; } = new List<AcadProgram>();

  }
}

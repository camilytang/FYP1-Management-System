using FYP1.Models;
using FYP1.Models.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FYP1.ViewModels
{
  public class RegisterViewModel : IValidatableObject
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

    // Role type with enum (0 = Student, 1 = Lecturer, 2 = Admin)
    [Required(ErrorMessage = "Role type is required.")]
    [Display(Name = "Role Type")]
    public RoleType? RoleType { get; set; }

    // Student-specific fields
    [Display(Name = "Matrics No")]
    public string? MatricsNo { get; set; }

    [Display(Name = "Current Year")]
    public int? CurrentYear { get; set; }

    [Display(Name = "Current Semester")]
    public int? CurrentSemester { get; set; }

    [Display(Name = "Course")]
    public int? CourseId { get; set; }

    // Staff-specific field
    [Display(Name = "Staff No")]
    public string? StaffNo { get; set; }

    // List of courses for dropdown
    public List<AcadProgram> Courses { get; set; } = new List<AcadProgram>();

    // Validation logic based on RoleType
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
      if (RoleType.HasValue)
      {
        if (RoleType == FYP1.Models.Enums.RoleType.Student)
        {
          if (string.IsNullOrWhiteSpace(MatricsNo))
            yield return new ValidationResult("Matric No is required for students.", new[] { nameof(MatricsNo) });

          if (!CurrentYear.HasValue)
            yield return new ValidationResult("Current Year is required for students.", new[] { nameof(CurrentYear) });

          if (!CurrentSemester.HasValue)
            yield return new ValidationResult("Current Semester is required for students.", new[] { nameof(CurrentSemester) });

          if (!CourseId.HasValue)
            yield return new ValidationResult("Course selection is required for students.", new[] { nameof(CourseId) });
        }
        else if (RoleType == FYP1.Models.Enums.RoleType.Lecturer || RoleType == FYP1.Models.Enums.RoleType.Admin)
        {
          if (string.IsNullOrWhiteSpace(StaffNo))
            yield return new ValidationResult("Staff No is required for staff.", new[] { nameof(StaffNo) });
        }
      }
      else
      {
        yield return new ValidationResult("Role type is required.", new[] { nameof(RoleType) });
      }
    }

  }
}

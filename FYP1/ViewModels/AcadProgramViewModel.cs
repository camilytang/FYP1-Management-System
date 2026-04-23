using System.ComponentModel.DataAnnotations;

namespace FYP1.ViewModels
{
  public class AcadProgramViewModel
  {
    public int AcadProgramId { get; set; }

    [Required(ErrorMessage = "Program code is required.")]
    [StringLength(5, ErrorMessage = "Program code cannot exceed 5 characters.")]
    [Display(Name = "Program Code")]
    public string AcadProgramCode { get; set; }

    [Required(ErrorMessage = "Program name is required.")]
    [StringLength(100, ErrorMessage = "Program name cannot exceed 100 characters.")]
    [Display(Name = "Program Name")]
    public string AcadProgramName { get; set; }

    public bool AcadProgramIsEnabled { get; set; } = true;
  }
}

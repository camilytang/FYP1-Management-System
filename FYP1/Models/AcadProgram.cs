using System.ComponentModel.DataAnnotations;

namespace FYP1.Models
{
  public class AcadProgram
  {
    [Key]
    public int AcadProgramId { get; set; }
    [Required]
    public string AcadProgramCode { get; set; }
    [Required]
    public string AcadProgramName { get; set; }
    public bool AcadProgramIsEnabled { get; set; } = true;


    // For students
    public virtual List<Student>? Students { get; set; } = new List<Student>(); // virtual for lazy loading
    // For staffs (committee)
    public virtual List<Staff>? Committees { get; set; } = new List<Staff>(); // virtual for lazy loading
  }
}

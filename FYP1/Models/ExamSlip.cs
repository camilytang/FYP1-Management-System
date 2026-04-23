using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYP1.Models
{
  public class ExamSlip
  {
    [Key]
    public int SlipId { get; set; }
    [Required]
    public int SlipYear { get; set; }
    [Required]
    public int SlipSemester { get; set; }
    [Required]
    public string SlipPath { get; set; }
    public int StudentId { get; set; } // Foreign Key Student Entity
    [ForeignKey("StudentId")]
    public Student Student { get; set; } = null; // Navigation property to Student entity
  }
}

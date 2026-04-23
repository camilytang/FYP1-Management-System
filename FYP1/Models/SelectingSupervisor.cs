using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FYP1.Models.Enums;

namespace FYP1.Models
{
  // Junction table between Student and Staff (Supervisor) entity
  public class SelectingSupervisor
  {
    [Key]
    public int SelectionId { get; set; }

    [Required]
    public DateTime SelectionDateTime { get; set; }
    public ApprovalStatus SelectionApproveStatus { get; set; } = ApprovalStatus.Pending;
    public int StudentId { get; set; }
    [ForeignKey("StudentId")]
    public Student Student { get; set; } = null!; // Navigation property to Student entity

    public int SupervisorId { get; set; }
    [ForeignKey("SupervisorId")]
    public Staff Supervisor { get; set; } = null!; // Navigation property to Staff entity
  }
}

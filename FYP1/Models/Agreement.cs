using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FYP1.Models.Enums;

namespace FYP1.Models
{
  public class Agreement
  {
    [Key]
    public int AgtId { get; set; }
    public DateTime? AgtStudSignDateTime { get; set; }
    public string? AgtStudSignPath { get; set; }
    public DateTime? AgtSvSignDateTime { get; set; }
    public string? AgtSvSignPath { get; set; }
    public bool AgtIsSubmitted { get; set; } = false;
    public ApprovalStatus? AgtApproveStatus { get; set; } 
    public DateTime? AgtApprovalDate { get; set; }
    public string? AgtCommitteeComment { get; set; }

    public int StudentId { get; set; }
    [ForeignKey("StudentId")]
    public Student Student { get; set; } // Navigation property to Student entity

    public int SupervisorId { get; set; }
    [ForeignKey("SupervisorId")]
    [InverseProperty("SupervisorAgreements")]
    public Staff Supervisor { get; set; } = null!; // Navigation property to Staff entity

    public int? CommitteeId { get; set; }
    [ForeignKey("CommitteeId")]
    [InverseProperty("CommitteeAgreements")]
    public Staff? Committee { get; set; } = null!; // Navigation property to Staff entity
  }
}

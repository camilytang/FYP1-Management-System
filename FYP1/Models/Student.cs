using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FYP1.Models.Enums;

namespace FYP1.Models
{
  public class Student
  {
    [Key]
    public int StudentId { get; set; }
    [Required]
    public string StudentName { get; set; }
    [Required]
    public string StudentIcNo { get; set; }
    [Required]
    [EmailAddress]
    public string StudentEmail { get; set; }
    [Required]
    public string StudentTelNo { get; set; }
    [Required]
    public string StudentPassword { get; set; }
    // [Required]
    public string StudentMatricsNo { get; set; }
    public int? StudentCurrentYear { get; set; }
    public int? StudentCurrentSemester { get; set; }
    [Required]
    public ApprovalStatus StudentApproveStatus { get; set; } = ApprovalStatus.Pending;
    public bool StudentIsActive { get; set; } = false;

    public int? AcadProgramId { get; set; }
    [ForeignKey("AcadProgramId")]
    public AcadProgram? AcadProgram { get; set; } // Navigation property to AcadProgram entity

    // For exam slips
    public virtual List<ExamSlip>? ExamSlips { get; set; } = new List<ExamSlip>(); // virtual for lazy loading
                                                                                   // For selectingsupervisor
    public virtual List<SelectingSupervisor>? SelectingSupervisors { get; set; } = new List<SelectingSupervisor>(); // virtual for lazy loading
                                                                                                                    // For Agreement
    public virtual List<Agreement>? Agreements { get; set; } = new List<Agreement>(); // virtual for lazy loading
                                                                                      // For Proposal
    public virtual List<Proposal>? Proposals { get; set; } = new List<Proposal>(); // virtual for lazy loading
  }
}

// Int and bool are non nullable by default

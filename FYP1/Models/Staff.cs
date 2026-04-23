using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FYP1.Models.Enums;

namespace FYP1.Models
{
  public class Staff
  {
    [Key]
    public int StaffId { get; set; }
    [Required]
    public string StaffName { get; set; }
    [Required]
    public string StaffIcNo { get; set; }
    [Required]
    public string StaffEmail { get; set; }
    [Required]
    public string StaffTelNo { get; set; }
    [Required]
    public string StaffPassword { get; set; }
    // [Required]
    public string StaffNo { get; set; }
    public bool StaffIsLecturer { get; set; } = true;
    public bool LecturerIsCommittee { get; set; } = false;
    [Required]
    public ApprovalStatus StaffApproveStatus { get; set; } = ApprovalStatus.Pending;
    public bool StaffIsActive { get; set; } = false;

    public int? AcadProgramId { get; set; }
    [ForeignKey("AcadProgramId")]
    public AcadProgram? AcadProgram { get; set; } // Navigation property to AcadProgram entity

    public int? DomainId { get; set; }
    [ForeignKey("DomainId")]
    public Domain? Domain { get; set; }// Navigation property to Domain entity

    // For selectingsupervisor
    public virtual List<SelectingSupervisor>? SelectingSupervisors { get; set; } = new List<SelectingSupervisor>(); // virtual for lazy loading

    // For Agreement
    // Agreements where staff is Supervisor
    [InverseProperty("Supervisor")]
    public virtual List<Agreement>? SupervisorAgreements { get; set; } = new List<Agreement>();

    // Agreements where staff is Committee member
    [InverseProperty("Committee")]
    public virtual List<Agreement>? CommitteeAgreements { get; set; } = new List<Agreement>();

    // For proposals (supervisor)
    public virtual List<Proposal>? Proposals { get; set; } = new List<Proposal>(); // virtual for lazy loading

    // For AssigningEvaluator
    public virtual List<AssigningEvaluator>? AssigningEvaluators { get; set; } = new List<AssigningEvaluator>(); // virtual for lazy loading

    // For EvaluatingProposal (Evaluator)
    public virtual List<EvaluatingProposal>? EvaluatingProposals { get; set; } = new List<EvaluatingProposal>(); // virtual for lazy loading
  }
}

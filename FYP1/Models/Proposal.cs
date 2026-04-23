using FYP1.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYP1.Models
{
  public class Proposal
  {
    [Key]
    public int ProposalId { get; set; }
    public string? ProposalTitle { get; set; }
    public string? ProposalIdea { get; set; }
    public string? ProposalProbBg { get; set; }
    public string? ProposalObjectives { get; set; }
    public string? ProposalScopes { get; set; }
    public string? ProposalSoftware { get; set; }
    public string? ProposalHardware { get; set; }
    public string? ProposalTechnology { get; set; }
    public string? ProposalNetwork { get; set; }
    public string? ProposalSecurity { get; set; }
    public int DomainId { get; set; }  // Foreign key to Domain

    // Navigation property to the Domain model
    public Domain Domain { get; set; }
    public string? ProposalProjArea { get; set; }
    public string? ProposalPath { get; set; }
    public DateTime? ProposalDateTime { get; set; }
    public ApprovalStatus SupervisorApprovalStatus { get; set; } = ApprovalStatus.Pending;
    public string? ProposalSvComment { get; set; }
    public bool ProposalIsWithdrawn { get; set; } = false;
    public bool ProposalIsSubmittedEvaluation { get; set; } = false;
    public int StudentId { get; set; }
    [ForeignKey("StudentId")]
    public Student Student { get; set; } = null!; // Navigation property to Student entity

    public int SupervisorId { get; set; }
    [ForeignKey("SupervisorId")]
    public Staff Supervisor { get; set; } = null!; // Navigation property to Staff entity

    // For AssigningEvaluator
    public virtual List<AssigningEvaluator>? AssigningEvaluators { get; set; } = new List<AssigningEvaluator>(); // virtual for lazy loading

    // For EvaluatingProposal 
    public virtual List<EvaluatingProposal>? EvaluatingProposals { get; set; } = new List<EvaluatingProposal>(); // virtual for lazy loading
  }
}

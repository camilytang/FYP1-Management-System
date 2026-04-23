using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FYP1.Models.Enums;

namespace FYP1.Models
{
  public class EvaluatingProposal
  {
    [Key]
    public int EvaluationId { get; set; }
    [Required]
    public string EvaluatorComment { get; set; }
    [Required]
    public DateTime EvaluatorDateTime { get; set; }
    [Required]
    public ProposalStatus EvaluationApproveStatus { get; set; } = ProposalStatus.Pending;  // Change to ProposalStatus enum

    public int ProposalId { get; set; }
    [ForeignKey("ProposalId")]
    public Proposal Proposal { get; set; } = null!; // Navigation property to Proposal entity

    public int? EvaluatorId { get; set; }
    [ForeignKey("EvaluatorId")]
    public Staff? Evaluator { get; set; } // Navigation property to Staff entity
  }
}

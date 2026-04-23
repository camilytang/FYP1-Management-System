using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYP1.Models
{
  public class AssigningEvaluator
  {
    [Key]
    public int AssignmentId { get; set; }

    [Required]
    public DateTime AssignmentDateTime { get; set; }

    public int ProposalId { get; set; }
    [ForeignKey("ProposalId")]
    public Proposal Proposal { get; set; } = null!; // Navigation property to Proposal entity

    public int? EvaluatorId { get; set; }
    [ForeignKey("EvaluatorId")]
    public Staff? Evaluator { get; set; } // Navigation property to Staff entity
  }
}

using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using FYP1.Models;
using FYP1.Models.Enums;

namespace FYP1.ViewModels
{
  public class AssignEvaluatorsViewModel
  {
    public int ProposalId { get; set; }

    // Proposal info
    public string? ProposalTitle { get; set; }
    public string? UploadedProposalFilePath { get; set; }
    public DateTime? ProposalDateTime { get; set; }

    public string? ProposalIdea { get; set; }
    public string? ProposalProbBg { get; set; }
    public string? ProposalObjectives { get; set; }
    public string? ProposalScopes { get; set; }
    public string? ProposalSoftware { get; set; }
    public string? ProposalHardware { get; set; }
    public string? ProposalTechnology { get; set; }
    public string? ProposalNetwork { get; set; }
    public string? ProposalSecurity { get; set; }
    public string? ProposalProjArea { get; set; }

    public string? DomainName { get; set; }

    // Student info
    public string? StudentName { get; set; }
    public string? StudentMatricsNo { get; set; }

    // Supervisor info
    public string? SupervisorName { get; set; }
    public string? SupervisorStaffNo { get; set; }

    // Current assigned evaluator names
    public string? Evaluator1Name { get; set; }
    public string? Evaluator2Name { get; set; }
    // Evaluator comments and status
    public string? Evaluator1Comment { get; set; }
    public string? Evaluator2Comment { get; set; }
    public ProposalStatus Evaluator1Status { get; set; }
    public ProposalStatus Evaluator2Status { get; set; }

    // Evaluator assignment (for form)
    [Required]
    public int Evaluator1Id { get; set; }

    [Required]
    public int Evaluator2Id { get; set; }

    public bool Evaluator1Locked { get; set; }
    public bool Evaluator2Locked { get; set; }

    public List<SelectListItem> AvailableEvaluators { get; set; } = new();
    public List<AssigningEvaluator> AssigningEvaluators { get; set; } = new List<AssigningEvaluator>();
    public List<EvaluatingProposal> EvaluatingProposals { get; set; } = new List<EvaluatingProposal>();
  }
}

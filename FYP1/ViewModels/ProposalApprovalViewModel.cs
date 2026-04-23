using FYP1.Models.Enums;
using FYP1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FYP1.ViewModels
{
  public class ProposalApprovalViewModel
  {
    public int ProposalId { get; set; }
    public string ProposalTitle { get; set; }
    public string ProposalIdea { get; set; }
    public string ProposalProbBg { get; set; }
    public string ProposalObjectives { get; set; }
    public string ProposalScopes { get; set; }
    public string ProposalSoftware { get; set; }
    public string ProposalHardware { get; set; }
    public string ProposalTechnology { get; set; }
    public string ProposalNetwork { get; set; }
    public string ProposalSecurity { get; set; }
    public string ProposalProjArea { get; set; }
    public string? UploadedProposalFilePath { get; set; }
    public DateTime? ProposalDateTime { get; set; }

    [Display(Name = "Approval Status")]
    public ApprovalStatus? SupervisorApprovalStatus { get; set; }

    [Display(Name = "Comment")]
    public string SupervisorComment { get; set; }

    public Domain Domain { get; set; }
    public Student Student { get; set; }
    public string SupervisorName { get; set; }
    public string Evaluator1Name { get; set; }
    public string Evaluator2Name { get; set; }
    public string Evaluator1Comment { get; set; }
    public string Evaluator2Comment { get; set; }
    public ProposalStatus Evaluator1Status { get; set; }
    public ProposalStatus Evaluator2Status { get; set; }
    public List<SelectListItem> AvailableEvaluators { get; set; } = new();
    public List<AssigningEvaluator> AssigningEvaluators { get; set; } = new();
    public List<EvaluatingProposal> EvaluatingProposals { get; set; } = new();
    public bool ProposalIsSubmittedEvaluation
    {
      get
      {
        // This checks if there are two evaluators and if both of them have provided feedback
        return AssigningEvaluators.Count == 2;
      }
    }
  }
}

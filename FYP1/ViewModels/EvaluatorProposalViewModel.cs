using FYP1.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace FYP1.ViewModels
{
  public class EvaluatorProposalViewModel
  {
    public int ProposalId { get; set; }
    public string? ProposalTitle { get; set; }
    public string? StudentName { get; set; }
    public string? StudentMatricsNo { get; set; }
    public string? StudentEmail { get; set; }
    public string? StudentTelNo { get; set; }
    public string? SupervisorName { get; set; }
    public string? SupervisorStaffNo { get; set; }
    public string? SupervisorEmail { get; set; }
    public string? SupervisorTelNo { get; set; }
    public string? DomainName { get; set; }
    public string? EvaluatorComment { get; set; }

    [Required(ErrorMessage = "Please select a status")]
    public ProposalStatus? EvaluatorStatus { get; set; }
    public string? OtherEvaluatorName { get; set; }  
    public string? OtherEvaluatorComment { get; set; }
    public ProposalStatus? OtherEvaluatorStatus { get; set; }
    public string? UploadedProposalFilePath { get; set; }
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
    public DateTime? ProposalDateTime { get; set; }
  }
}

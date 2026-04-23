using System.ComponentModel.DataAnnotations;

using FYP1.Models;
using FYP1.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace FYP1.ViewModels

{
  public class ProposalAddViewModel
  {
    public int? ProposalId { get; set; }

    [Display(Name = "Proposal Title")]
    public string? ProposalTitle { get; set; }

    [Display(Name = "Proposal Idea")]
    public string? ProposalIdea { get; set; }

    public List<SelectListItem> ProposalIdeaOptions { get; set; } = new List<SelectListItem>();


    [Display(Name = "Problem Background")]
    public string? ProposalProbBg { get; set; }

    [Display(Name = "Objectives")]
    public string? ProposalObjectives { get; set; }

    [Display(Name = "Scopes")]
    public string? ProposalScopes { get; set; }

    [Display(Name = "Software")]
    public string? ProposalSoftware { get; set; }

    [Display(Name = "Hardware")]
    public string? ProposalHardware { get; set; }

    [Display(Name = "Technology")]
    public string? ProposalTechnology { get; set; }

    [Display(Name = "Network")]
    public string? ProposalNetwork { get; set; }

    [Display(Name = "Security")]
    public string? ProposalSecurity { get; set; }

    public ApprovalStatus SupervisorApprovalStatus { get; set; } = ApprovalStatus.Pending;


    [Display(Name = "Uploaded File Path")]
    public string? UploadedProposalFilePath { get; set; }

    [Display(Name = "Upload Date and Time")]
    public DateTime? UploadedProposalDateTime { get; set; }

    [Required(ErrorMessage = "Please select a domain.")]
    [Display(Name = "Domain")]
    public int DomainId { get; set; }

    public List<Domain> Domains { get; set; } = new(); // optional default initialization

    [Display(Name = "Project Area")]
    public string? ProposalProjArea { get; set; }

    // Add fields related to the Student and Supervisor
    public int StudentId { get; set; }  // The student who is adding the proposal
    public int SupervisorId { get; set; }  // The supervisor for the proposal
  }
}

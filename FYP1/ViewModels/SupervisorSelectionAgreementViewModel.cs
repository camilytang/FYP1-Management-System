using FYP1.Models;
using FYP1.Models.Enums;
using System;

namespace FYP1.ViewModels
{
  public class SupervisorSelectionAgreementViewModel
  {
    public Agreement Agreement { get; set; }
    public bool IsAgreementSigned { get; set; }
    public bool IsAgreementSubmitted { get; set; }
    public string? SupervisorName { get; set; }
    public string? StatusMessage { get; set; }

    // New properties for timestamps
    public string? StudentUploadDateTime { get; set; }
    public string? SupervisorUploadDateTime { get; set; }

    // Add the SupervisorSignedPath property
    public string? StudentSignedPath { get; set; }
    public string? SupervisorSignedPath { get; set; }

    public Student? Student { get; set; }
    public Staff? Supervisor { get; set; }

    public ApprovalStatus? CommitteeApprovalStatus { get; set; }
    public DateTime? CommitteeApprovalDate { get; set; }
    public string? CommitteeComment { get; set; }
  }
}

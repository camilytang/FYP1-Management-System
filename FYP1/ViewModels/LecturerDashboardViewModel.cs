using FYP1.Models;
using System.Collections.Generic;

namespace FYP1.ViewModels
{
  public class LecturerDashboardViewModel
  {
    public List<LecturerDashboardStatusCount> ProposalStatusCounts { get; set; } = new List<LecturerDashboardStatusCount>();
    public List<Proposal> PendingProposals { get; set; } = new List<Proposal>();
    public List<Agreement> SupervisorAgreements { get; set; } = new List<Agreement>();
    public List<LecturerDashboardStatusCount> AgreementStatusCounts { get; set; } = new List<LecturerDashboardStatusCount>();

    // NEW PROPERTIES for SelectingSupervisor
    public List<SelectingSupervisor> PendingSupervisorSelectionRequests { get; set; } = new List<SelectingSupervisor>();
    public List<LecturerDashboardStatusCount> SupervisorSelectionStatusCounts { get; set; } = new List<LecturerDashboardStatusCount>(); // For a potential chart summary
  }

  // Renamed class for clarity and to resolve ambiguity
  public class LecturerDashboardStatusCount
  {
    public string StatusName { get; set; }
    public int Count { get; set; }
  }
}

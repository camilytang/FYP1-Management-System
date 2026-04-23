using FYP1.Models;

namespace FYP1.ViewModels
{
  public class StudentDashboardViewModel
  {
    // Student-specific data
    public List<Proposal> Proposals { get; set; } = new List<Proposal>();
    public List<SelectingSupervisor> SelectingSupervisors { get; set; } = new List<SelectingSupervisor>();
    public Agreement? CurrentAgreement { get; set; } // The single approved agreement
    public bool CanAddProposal { get; set; } // To control the "Add Proposal" button

    // List of ProposalStatusCount objects for the chart
    public List<ProposalStatusCount> MyProposalStatusCounts { get; set; } = new List<ProposalStatusCount>();

    // Latest approved agreement for the logged-in student
    public Agreement? LatestApprovedAgreement { get; set; }
  }

  // Class for ProposalStatusCount to hold the StatusName and Count
  public class ProposalStatusCount
  {
    public string StatusName { get; set; }
    public int Count { get; set; }
  }
}

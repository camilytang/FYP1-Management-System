using System.ComponentModel.DataAnnotations;

namespace FYP1.Models.Enums
{
  public enum ProposalStatus
  {
    Pending,
    Accepted,
    [Display(Name = "Accepted With Conditions")]

    AcceptedWithConditions,
    Rejected
  }
}

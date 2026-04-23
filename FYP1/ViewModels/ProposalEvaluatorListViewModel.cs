namespace FYP1.ViewModels
{
  public class ProposalEvaluatorListViewModel
  {
    public int ProposalId { get; set; }
    public string StudentName { get; set; } = "";
    public string ProposalTitle { get; set; } = "";
    public string DomainName { get; set; } = "";
    public string? Evaluator1Name { get; set; }
    public string? Evaluator2Name { get; set; }
  }

}

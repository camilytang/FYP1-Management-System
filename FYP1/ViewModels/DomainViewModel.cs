using System.ComponentModel.DataAnnotations;

namespace FYP1.ViewModels
{
  public class DomainViewModel
  {
    public int DomainId { get; set; }

    [Required(ErrorMessage = "Domain name is required.")]
    [Display(Name = "Domain Name")]
    public string DomainName { get; set; }
  }
}

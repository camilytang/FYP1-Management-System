using System.ComponentModel.DataAnnotations;

namespace FYP1.Models
{
  public class Domain
  {
    [Key]
    public int DomainId { get; set; }

    [Required]
    public string DomainName { get; set; }
    public bool DomainIsEnabled { get; set; } = true;
    // For staffs (committee assign to lecturers)
    public virtual List<Staff>? Lecturers { get; set; } = new List<Staff>(); // virtual for lazy loading
  }
}

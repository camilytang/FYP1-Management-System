using FYP1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FYP1.ViewModels
{
  public class AssignDomainViewModel
  {
    public int SelectedLecturerId { get; set; }
    public int? SelectedDomainId { get; set; } // Domain ID for assignment

    public List<Staff> Lecturers { get; set; }
    public List<Domain> Domains { get; set; } // List of available domains
  }
}

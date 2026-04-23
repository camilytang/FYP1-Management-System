using Microsoft.AspNetCore.Mvc.Rendering;

namespace FYP1.ViewModels
{
  public class CommitteeViewModel
  {
    public int StaffId { get; set; }
    public string? StaffName { get; set; }
    public int? AcadProgramId { get; set; }

    // New property
    public int SelectedLecturerId { get; set; } // Selected Lecturer ID
    public List<SelectListItem>? Lecturers { get; set; } // List of Lecturers for dropdown
    public List<SelectListItem>? Programs { get; set; } // List of Programs for dropdown
    public int SelectedProgramId { get; set; } // Selected Program ID (corresponds to AcadProgramId)
  }
}

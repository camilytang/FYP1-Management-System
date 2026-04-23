using FYP1.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace FYP1.ViewModels
{
  public class SupervisorSelectionViewModel
  {
    // The ID of the selected supervisor
    public int SelectedLecturerId { get; set; }

    // List of lecturers to display in the table
    public bool HasSelectedSupervisor { get; set; }
    public ApprovalStatus? SupervisorApprovalStatus { get; set; }

    public List<LecturerViewModel> Lecturers { get; set; } = new List<LecturerViewModel>();
  }

  public class LecturerViewModel
  {
    public int StaffId { get; set; }
    public string StaffName { get; set; }
    public string StaffNo { get; set; }
    public string StaffEmail { get; set; }
    public string StaffTelNo { get; set; }

    // Dropdown for selecting the supervisor
    public List<SelectListItem> SupervisorOptions { get; set; } = new List<SelectListItem>();
  }
}

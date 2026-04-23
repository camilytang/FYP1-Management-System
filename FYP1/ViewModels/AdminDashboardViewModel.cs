// FYP1/ViewModels/AdminDashboardViewModel.cs
using Microsoft.AspNetCore.Mvc.Rendering; // For SelectListItem
using System.Collections.Generic;
using FYP1.Models.Enums; // Assuming ApprovalStatus is here
using FYP1.Models; // For Student and Staff models (needed for properties if not directly in ViewModel)

namespace FYP1.ViewModels
{
  public class AdminDashboardViewModel
  {
    // Overall System Metrics
    public int TotalActiveStudents { get; set; }
    public int TotalActiveLecturers { get; set; }
    public int TotalAcademicPrograms { get; set; }
    public int TotalPendingUserApprovals { get; set; }
    public int PendingStudentApprovals { get; set; }
    public int PendingStaffApprovals { get; set; }

    // For Committee Members by Program Chart/Dropdown
    public List<SelectListItem> AcademicProgramsDropdown { get; set; } // For the dropdown filter
    public List<ProgramCommitteeCount> CommitteeCountsByProgram { get; set; } // For the chart data

    // New: For Students by Program Chart
    public List<ProgramStudentCount> StudentsByProgram { get; set; }

    // New: For Pending User Admissions Table
    public List<UserAdmissionViewModel> PendingUserAdmissions { get; set; }


    // Nested class to hold committee count per program for the chart
    public class ProgramCommitteeCount
    {
      public string ProgramName { get; set; }
      public int CommitteeCount { get; set; }
    }

    // Nested class to hold student count per program for the chart
    public class ProgramStudentCount
    {
      public string ProgramName { get; set; }
      public int StudentCount { get; set; }
    }
  }

  // UserAdmissionViewModel is assumed to be defined in its own file (e.g., FYP1/ViewModels/UserAdmissionViewModel.cs)
  // and is therefore removed from this file to prevent duplicate class definition errors.
}

using FYP1.Models; // Make sure to include your Models namespace
using System.Collections.Generic;
using Microsoft.AspNetCore.Http; // Required for IFormFile (though not directly used for dynamic inputs in this specific UI)

namespace FYP1.ViewModels
{
  public class ExamSlipViewModel
  {
    // Properties for the current student
    public int StudentId { get; set; }
    public int StudentCurrentYear { get; set; }
    public int StudentCurrentSemester { get; set; }

    // Collection to hold existing exam slips for display purposes
    // This will be populated from the database by the GET action
    public List<ExamSlip> ExamSlips { get; set; }

    // Note: We don't need a separate IFormFile property for each year/semester
    // (e.g., public IFormFile ExamSlip_11 { get; set; })
    // because your UI names the inputs dynamically (e.g., name="ExamSlip_11")
    // and the controller accesses them via Request.Form.Files.
    // This simplifies the ViewModel as it doesn't need to know all possible input names beforehand.
  }
}

// FYP1/Controllers/SupervisorSuperviseeController.cs
using FYP1.Data;
using FYP1.Models.Enums;
using FYP1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System; // Add this using directive for Tuple

namespace FYP1.Controllers
{
  [Route("Supervisor")]
  public class SupervisorSuperviseeController : Controller
  {
    private readonly FYP1DbContext _context;
    public SupervisorSuperviseeController(FYP1DbContext context)
    {
      _context = context;
    }

    [Route("Supervisees")]
    public IActionResult Index(string searchTerm)
    {
      var staffIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
      if (staffIdClaim == null) return Unauthorized();

      int staffId = int.Parse(staffIdClaim.Value);

      // Fetch the latest approved agreements for the current supervisor
      // Removed .Include(a => a.Proposal) as it's not needed for this view
      var latestApprovedAgreements = _context.Agreements
          .Include(a => a.Student) // Eager load the Student data
          .Where(a => a.SupervisorId == staffId && a.AgtApproveStatus == ApprovalStatus.Approved)
          .OrderByDescending(a => a.AgtApprovalDate)  // Get the latest agreement first
          .GroupBy(a => a.StudentId)  // Group by StudentId to get the latest agreement per student
          .Select(g => g.FirstOrDefault())  // Get the latest agreement for each student
          .ToList();

      // Project into a List of Tuple<Student, Agreement>
      var studentsWithAgreements = latestApprovedAgreements.Select(a => new Tuple<Student, Agreement>(a.Student, a)).ToList();

      // Apply search filter (if provided)
      if (!string.IsNullOrEmpty(searchTerm))
      {
        ViewBag.SearchTerm = searchTerm; // Pass search term back to view for display in input
        studentsWithAgreements = studentsWithAgreements
            .Where(t => t.Item1.StudentName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        t.Item1.StudentMatricsNo.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .ToList();
      }

      return View("~/Views/Supervisor/Supervisees.cshtml", studentsWithAgreements);
    }

    [Route("SuperviseeExamSlips/{studentId}")]
    public IActionResult SuperviseeExamSlips(int studentId)
    {
      var student = _context.Students
                            .Include(s => s.ExamSlips)
                            .FirstOrDefault(s => s.StudentId == studentId);

      if (student == null)
      {
        return NotFound();
      }

      return View("~/Views/Supervisor/SuperviseeExamSlips.cshtml", student);
    }
  }
}

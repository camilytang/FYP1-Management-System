using FYP1.Data;
using FYP1.Models;
using FYP1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Linq;
using System.Threading.Tasks;

namespace FYP1.Controllers
{
  [Route("Committee")]
  public class CommitteeAssignDomainController : Controller
  {
    private readonly FYP1DbContext _context;

    public CommitteeAssignDomainController(FYP1DbContext context)
    {
      _context = context;
    }

    // Display all lecturers with domain selection
    [Route("AssignDomain")]
    public async Task<IActionResult> Index()
    { 
      // Fetch lecturers with their domains
      var lecturers = await _context.Staffs
          .Where(s => s.StaffIsLecturer) // Only lecturers
          .Include(s => s.Domain) // Include the Domain navigation property
          .OrderBy(s => s.StaffName)
          .ToListAsync();

      // Fetch all domains (using full Domain model)
      var domains = await _context.Domains
          .Where(d => d.DomainIsEnabled) // Only enabled domains
          .ToListAsync();

      var viewModel = new AssignDomainViewModel
      {
        Lecturers = lecturers,  // Full lecturer objects
        Domains = domains,      // Full domain objects
      };

      return View("~/Views/Committee/AssignDomain.cshtml", viewModel);
    }

    // Handle domain change and save for lecturer
    [Route("AssignDomain"), HttpPost]
    public async Task<IActionResult> AssignDomain(AssignDomainViewModel model)
    {
      ViewData["IsCommittee"] = true;
      var staff = await _context.Staffs.FindAsync(model.SelectedLecturerId);
      if (staff == null)
      {
        return NotFound(); // Return NotFound if staff is not found in the database
      }

      // Check if the SelectedDomainId is null (meaning the user selected "Select Domain")
      if (!model.SelectedDomainId.HasValue)
      {
        staff.DomainId = null;  // Reset the domain to null if no domain is selected
      }
      else
      {
        // Find the domain based on the selected ID
        var domain = await _context.Domains.FindAsync(model.SelectedDomainId);
        if (domain == null)
        {
          return NotFound(); // Return NotFound if the domain does not exist
        }

        staff.DomainId = domain.DomainId;  // Assign the selected domain to the staff
      }

      // Update the staff record in the database and save the changes
      _context.Update(staff);
      await _context.SaveChangesAsync();

      // Display a success message and redirect back to the index view
      TempData["SuccessMessage"] = "Domain assigned successfully.";
      return RedirectToAction("Index");
    }

  }
}

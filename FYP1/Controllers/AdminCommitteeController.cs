using Microsoft.AspNetCore.Mvc;
using FYP1.Data;
using FYP1.Models;
using FYP1.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FYP1.Controllers
{
  [Route("Admin")]
  public class AdminCommitteeController : Controller
  {
    private readonly FYP1DbContext _context;

    // Constructor
    public AdminCommitteeController(FYP1DbContext context)
    {
      _context = context;
    }

    // Committee Members page - list all committee members
    [Route("Committee")]
    public IActionResult Index(string programFilter, string searchTerm)
    {
      var committeeLecturersQuery = _context.Staffs
          .Where(s => s.LecturerIsCommittee && s.StaffIsActive == true)
          .Include(s => s.AcadProgram)
          .AsQueryable();

      // Apply program filter (if provided)
      if (!string.IsNullOrEmpty(programFilter))
      {
        var programId = int.Parse(programFilter);
        committeeLecturersQuery = committeeLecturersQuery.Where(s => s.AcadProgram.AcadProgramId == programId);
      }

      // Apply search filter (if provided)
      if (!string.IsNullOrEmpty(searchTerm))
      {
        committeeLecturersQuery = committeeLecturersQuery
            .Where(s => s.StaffName.Contains(searchTerm) || s.StaffEmail.Contains(searchTerm));
      }

      // Get the filtered committee lecturers
      var committeeLecturers = committeeLecturersQuery.ToList();

      // Pass academic programs for the program filter dropdown in the view
      ViewBag.AcadPrograms = _context.AcadPrograms.ToList();

      // Store filter values in ViewBag to persist them in the form
      ViewBag.ProgramFilter = programFilter;
      ViewBag.SearchTerm = searchTerm;

      return View("~/Views/Admin/Committee.cshtml", committeeLecturers);
    }


    // Committee Add - GET
    [Route("CommitteeAdd")]
    public async Task<IActionResult> CommitteeAdd()
    {
      var lecturers = await _context.Staffs
             .Where(s => s.StaffIsLecturer && !s.LecturerIsCommittee) // Only lecturers who are not committee members
             .Select(s => new SelectListItem
             {
               Value = s.StaffId.ToString(),
               Text = s.StaffName
             }).ToListAsync();

      var programs = await _context.AcadPrograms
             .Select(p => new SelectListItem
             {
               Value = p.AcadProgramId.ToString(),
               Text = p.AcadProgramName
             }).ToListAsync();

      var viewModel = new CommitteeViewModel
      {
        Lecturers = lecturers ?? new List<SelectListItem>(), // Ensure it's never null
        Programs = programs ?? new List<SelectListItem>()   // Ensure it's never null
      };

      return View("~/Views/Admin/CommitteeAdd.cshtml", viewModel);
    }


    // Add committee - post
    [Route("CommitteeAdd"), HttpPost]
    public IActionResult CommitteeAdd(CommitteeViewModel model, string action)
    {
      if (!ModelState.IsValid)
      {
        //// Log model state validation errors
        //foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
        //{
        //  Console.WriteLine($"Validation Error: {error.ErrorMessage}");
        //}

        return View("~/Views/Admin/CommitteeAdd.cshtml", model);
      }

      // Update staff member data in the database
      var staff = _context.Staffs.Find(model.SelectedLecturerId);
      if (staff == null)
      {
        Console.WriteLine("Staff member not found.");
        return NotFound();
      }

      staff.AcadProgramId = model.SelectedProgramId;
      staff.LecturerIsCommittee = true;

      _context.Update(staff);
      _context.SaveChanges();

      TempData["SuccessMessage"] = "Committee added successfully.";

      if (action == "save_add_another")
      {
        return RedirectToAction("CommitteeAdd");
      }

      return RedirectToAction("Index");
    }

    // Edit Committee Member - GET
    [Route("CommitteeEdit/{id}")]
    public async Task<IActionResult> CommitteeEdit(int id)
    {
      var staff = await _context.Staffs
          .Include(s => s.AcadProgram)
          .FirstOrDefaultAsync(s => s.StaffId == id);

      if (staff == null)
        return NotFound();

      var model = new CommitteeViewModel
      {
        StaffId = staff.StaffId,
        StaffName = staff.StaffName,
        AcadProgramId = staff.AcadProgramId
      };

      ViewBag.Programs = await _context.AcadPrograms.ToListAsync();
      return View("~/Views/Admin/CommitteeEdit.cshtml", model);
    }

    // Edit Committee Member - POST
    [Route("CommitteeEdit/{id}"), HttpPost]
    public async Task<IActionResult> CommitteeEdit(int id, CommitteeViewModel model)
    {
      if (id != model.StaffId)
      {
        return BadRequest();
      }

      var staff = await _context.Staffs.FindAsync(id);
      if (staff == null)
        return NotFound();

      staff.AcadProgramId = model.AcadProgramId;

      _context.Update(staff);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Committee member updated successfully.";
      return RedirectToAction("Index");
    }

    // Delete Committee Member (Mark as inactive or remove)
    [Route("CommitteeDelete/{id}"), HttpGet]
    public async Task<IActionResult> CommitteeDelete(int id)
    {
      var staff = await _context.Staffs.FindAsync(id);
      if (staff == null)
      {
        return NotFound();
      }

      // Removing committee member status
      staff.LecturerIsCommittee = false;
      staff.AcadProgramId = null;

      _context.Update(staff);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Committee member removed successfully.";
      return RedirectToAction("Index");
    }
  }
}

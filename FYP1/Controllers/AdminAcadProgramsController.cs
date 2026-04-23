using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FYP1.Data;
using FYP1.Models;
using FYP1.ViewModels;

namespace FYP1.Controllers
{
  // [Authorize(Roles = "Admin")]
  [Route("Admin")] // Attribute prefixes all route in this controller with /Admin
  public class AdminAcadProgramsController : Controller
  {
    private readonly FYP1DbContext _context;

    // Constructor
    public AdminAcadProgramsController(FYP1DbContext context) => _context = context;

    // Academic Programs page
    // When opening /Admin/AcadPrograms, it automatically triggers this action
    [Route("AcadPrograms")]
    public IActionResult Index(string searchTerm, string statusFilter)
    {
      var programsQuery = _context.AcadPrograms.AsQueryable();

      // Apply the search filter (by code or name)
      if (!string.IsNullOrEmpty(searchTerm))
      {
        programsQuery = programsQuery.Where(p => p.AcadProgramCode.Contains(searchTerm) || p.AcadProgramName.Contains(searchTerm));
      }

      // Apply the status filter (Enabled/Disabled)
      if (!string.IsNullOrEmpty(statusFilter))
      {
        bool isEnabled = statusFilter.ToLower() == "enabled";
        programsQuery = programsQuery.Where(p => p.AcadProgramIsEnabled == isEnabled);
      }

      // Sort programs in ascending order by name (or code)
      programsQuery = programsQuery.OrderBy(p => p.AcadProgramName);

      // Fetch the programs from the database
      var programs = programsQuery.ToList();

      // Store filter values in ViewBag to persist them in the form
      ViewBag.StatusFilter = statusFilter;
      ViewBag.SearchTerm = searchTerm;

      return View("~/Views/Admin/AcadPrograms.cshtml", programs);
    }


    [Route("AcadProgramsAdd")]
    // [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult AcadProgramsAdd()
    {
      return View("~/Views/Admin/AcadProgramsAdd.cshtml");
    }

    [Route("AcadProgramsAdd"), HttpPost]
    public IActionResult AcadProgramsAdd(AcadProgramViewModel model, string action)
    {
      if (!ModelState.IsValid)
      {
        return View("~/Views/Admin/AcadProgramsAdd.cshtml", model);
      }

      var acadProgram = new AcadProgram
      {
        AcadProgramCode = model.AcadProgramCode,
        AcadProgramName = model.AcadProgramName,
      };

      _context.AcadPrograms.Add(acadProgram);
      _context.SaveChanges();

      TempData["SuccessMessage"] = "Academic program added successfully.";

      if (action == "save_add_another")
      {
        return RedirectToAction("AcadProgramsAdd");
      }

      // For "save" or other actions, redirect to Index with the message
      return RedirectToAction("Index");
    }

    // Edit Academic Programs
    [Route("AcadProgramsEdit/{id}")]
    public async Task<IActionResult> AcadProgramsEdit(int id)
    {
      var acadProgram = await _context.AcadPrograms.FindAsync(id);
      if (acadProgram == null)
        return NotFound();

      var model = new AcadProgramViewModel
      {
        AcadProgramId = acadProgram.AcadProgramId,
        AcadProgramCode = acadProgram.AcadProgramCode,
        AcadProgramName = acadProgram.AcadProgramName,
       // AcadProgramIsEnabled = acadProgram.AcadProgramIsEnabled
      };

      return View("~/Views/Admin/AcadProgramsEdit.cshtml", model);
    }

    [Route("AcadProgramsEdit/{id}"), HttpPost]
    public async Task<IActionResult> AcadProgramsEdit(int id, AcadProgramViewModel model)
    {
      if (id != model.AcadProgramId)
      {
        return BadRequest();
      }

      if (!ModelState.IsValid)
      {
        return View("~/Views/Admin/AcadProgramsEdit.cshtml", model);
      }

      var existingProgram = await _context.AcadPrograms.FindAsync(id);
      if (existingProgram == null)
        return NotFound();

      existingProgram.AcadProgramCode = model.AcadProgramCode;
      existingProgram.AcadProgramName = model.AcadProgramName;

      _context.AcadPrograms.Update(existingProgram);
      await _context.SaveChangesAsync();

      return RedirectToAction("Index");
    }


    // Delete academic programs
    [Route("AcadProgramsDelete/{id}"), HttpGet]
    public async Task<IActionResult> AcadProgramsDelete(int id)
    {
      var acadProgram = await _context.AcadPrograms.FindAsync(id);
      if (acadProgram == null)
      {
        return NotFound();
      }

      //acadProgram.AcadProgramActiveStatus = acadProgram.AcadProgramActiveStatus == true ? false : true;
      acadProgram.AcadProgramIsEnabled = !acadProgram.AcadProgramIsEnabled;

      _context.AcadPrograms.Update(acadProgram);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = acadProgram.AcadProgramIsEnabled
    ? "Academic program enabled successfully."
    : "Academic program disabled successfully.";

      return RedirectToAction("Index");
    }
  }
}

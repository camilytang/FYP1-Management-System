using Microsoft.AspNetCore.Mvc;
using FYP1.Data;
using FYP1.Models;
using FYP1.ViewModels;

namespace FYP1.Controllers
{
  [Route("Committee")]
  public class CommitteeDomainController : Controller
  {
    private readonly FYP1DbContext _context;

    public CommitteeDomainController(FYP1DbContext context)
    {
      _context = context;
    }

    [Route("Domain")]
    public IActionResult Index(string searchTerm, string statusFilter)
    {
      ViewData["IsCommittee"] = true;

      var domainsQuery = _context.Domains.AsQueryable();

      // Apply the search filter (by domain name)
      if (!string.IsNullOrEmpty(searchTerm))
      {
        domainsQuery = domainsQuery.Where(d => d.DomainName.Contains(searchTerm));
      }

      // Apply the status filter (Enabled/Disabled)
      if (!string.IsNullOrEmpty(statusFilter))
      {
        bool isEnabled = statusFilter.ToLower() == "enabled";
        domainsQuery = domainsQuery.Where(d => d.DomainIsEnabled == isEnabled);
      }

      // Sort domains in ascending order by name
      domainsQuery = domainsQuery.OrderBy(d => d.DomainName);

      // Fetch the domains from the database
      var domains = domainsQuery.ToList();

      // Store filter values in ViewBag to persist them in the form
      ViewBag.StatusFilter = statusFilter;
      ViewBag.SearchTerm = searchTerm;

      return View("~/Views/Committee/Domain.cshtml", domains);
    }


    [Route("DomainAdd")]
    public IActionResult DomainAdd()
    {
      ViewData["IsCommittee"] = true;
      return View("~/Views/Committee/DomainAdd.cshtml");
    }

    [Route("DomainAdd"), HttpPost]
    public IActionResult DomainAdd(DomainViewModel model, string action)
    {
      ViewData["IsCommittee"] = true;

      if (!ModelState.IsValid)
        return View("~/Views/Committee/DomainAdd.cshtml", model);

      var domain = new Domain
      {
        DomainName = model.DomainName
      };

      _context.Domains.Add(domain);
      _context.SaveChanges();

      TempData["SuccessMessage"] = "Domain added successfully.";

      return action == "save_add_another"
          ? RedirectToAction("DomainAdd")
          : RedirectToAction("Index");
    }

    [Route("DomainEdit/{id}")]
    public IActionResult DomainEdit(int id)
    {
      ViewData["IsCommittee"] = true;

      var domain = _context.Domains.Find(id);
      if (domain == null) return NotFound();

      var vm = new DomainViewModel
      {
        DomainId = domain.DomainId,
        DomainName = domain.DomainName
      };

      return View("~/Views/Committee/DomainEdit.cshtml", vm);
    }

    [Route("DomainEdit/{id}"), HttpPost]
    public IActionResult DomainEdit(int id, DomainViewModel model)
    {
      ViewData["IsCommittee"] = true;

      if (id != model.DomainId)
        return BadRequest();

      if (!ModelState.IsValid)
        return View("~/Views/Committee/DomainEdit.cshtml", model);

      var domain = _context.Domains.Find(id);
      if (domain == null) return NotFound();

      domain.DomainName = model.DomainName;

      _context.Domains.Update(domain);
      _context.SaveChanges();

      return RedirectToAction("Index");
    }

    // Toggle Domain status
    [Route("DomainToggle/{id}"), HttpGet]
    public async Task<IActionResult> DomainToggle(int id)
    {
      ViewData["IsCommittee"] = true;

      var domain = await _context.Domains.FindAsync(id);
      if (domain == null)
      {
        return NotFound();
      }

      domain.DomainIsEnabled = !domain.DomainIsEnabled;

      _context.Domains.Update(domain);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = domain.DomainIsEnabled
          ? "Domain enabled successfully."
          : "Domain disabled successfully.";

      return RedirectToAction("Index");
    }

  }

}

using System.Security.Claims;
using BewerbungsTracker.Data;
using BewerbungsTracker.Extensions;
using BewerbungsTracker.Models;
using BewerbungsTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BewerbungsTracker.Controllers;

[Authorize]
public class ApplicationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ApplicationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index([FromQuery] ApplicationsIndexViewModel filters)
    {
        var userId = GetCurrentUserId();
        var viewModel = new ApplicationsIndexViewModel
        {
            SearchTerm = filters.SearchTerm?.Trim(),
            SelectedStatus = filters.SelectedStatus,
            FromDate = filters.FromDate,
            ToDate = filters.ToDate,
            AvailableStatuses = GetStatusOptions()
        };

        if (viewModel.FromDate.HasValue
            && viewModel.ToDate.HasValue
            && viewModel.FromDate.Value.Date > viewModel.ToDate.Value.Date)
        {
            ModelState.AddModelError(nameof(ApplicationsIndexViewModel.ToDate), "Das Bis-Datum darf nicht vor dem Von-Datum liegen.");
        }

        if (ModelState.IsValid)
        {
            var query = _context.Applications
                .AsNoTracking()
                .Where(application => application.UserId == userId);

            if (!string.IsNullOrWhiteSpace(viewModel.SearchTerm))
            {
                var searchTerm = viewModel.SearchTerm;

                query = query.Where(application =>
                    application.CompanyName.Contains(searchTerm)
                    || application.Position.Contains(searchTerm));
            }

            if (viewModel.SelectedStatus.HasValue)
            {
                query = query.Where(application => application.Status == viewModel.SelectedStatus.Value);
            }

            if (viewModel.FromDate.HasValue)
            {
                var fromDate = viewModel.FromDate.Value.Date;
                query = query.Where(application => application.ApplicationDate >= fromDate);
            }

            if (viewModel.ToDate.HasValue)
            {
                var toDateExclusive = viewModel.ToDate.Value.Date.AddDays(1);
                query = query.Where(application => application.ApplicationDate < toDateExclusive);
            }

            viewModel.Applications = await query
                .OrderByDescending(application => application.ApplicationDate)
                .ThenBy(application => application.CompanyName)
                .ToListAsync();
        }

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var application = await _context.Applications
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == GetCurrentUserId());

        if (application is null)
        {
            return NotFound();
        }

        return View(application);
    }

    public IActionResult Create()
    {
        return View(new Application { ApplicationDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CompanyName,Position,Status,ApplicationDate,ContactPerson,Notes")] Application application)
    {
        if (!ModelState.IsValid)
        {
            return View(application);
        }

        application.UserId = GetCurrentUserId();

        _context.Add(application);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Die Bewerbung wurde gespeichert.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();
        var application = await _context.Applications
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);

        if (application is null)
        {
            return NotFound();
        }

        return View(application);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,CompanyName,Position,Status,ApplicationDate,ContactPerson,Notes")] Application application)
    {
        if (id != application.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(application);
        }

        var userId = GetCurrentUserId();
        var existingApplication = await _context.Applications
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);

        if (existingApplication is null)
        {
            return NotFound();
        }

        existingApplication.CompanyName = application.CompanyName;
        existingApplication.Position = application.Position;
        existingApplication.Status = application.Status;
        existingApplication.ApplicationDate = application.ApplicationDate;
        existingApplication.ContactPerson = application.ContactPerson;
        existingApplication.Notes = application.Notes;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ApplicationExists(application.Id))
            {
                return NotFound();
            }

            throw;
        }

        TempData["SuccessMessage"] = "Die Bewerbung wurde aktualisiert.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var application = await _context.Applications
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == GetCurrentUserId());

        if (application is null)
        {
            return NotFound();
        }

        return View(application);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = GetCurrentUserId();
        var application = await _context.Applications
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);

        if (application is not null)
        {
            _context.Applications.Remove(application);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Die Bewerbung wurde gelöscht.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> ApplicationExists(int id)
    {
        var userId = GetCurrentUserId();

        return await _context.Applications.AnyAsync(application =>
            application.Id == id
            && application.UserId == userId);
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("Für diese Aktion muss ein Benutzer angemeldet sein.");
    }

    private static IReadOnlyList<SelectListItem> GetStatusOptions()
    {
        return Enum.GetValues<ApplicationStatus>()
            .Select(status => new SelectListItem
            {
                Value = status.ToString(),
                Text = status.GetDisplayName()
            })
            .ToList();
    }
}

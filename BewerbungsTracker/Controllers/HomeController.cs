using System.Diagnostics;
using System.Security.Claims;
using BewerbungsTracker.Data;
using BewerbungsTracker.Models;
using BewerbungsTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BewerbungsTracker.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var applications = _context.Applications
            .AsNoTracking()
            .Where(application => application.UserId == userId);

        var viewModel = new DashboardViewModel
        {
            TotalApplications = await applications.CountAsync(),
            AppliedApplications = await applications.CountAsync(application => application.Status == ApplicationStatus.Beworben),
            OpenApplications = await applications.CountAsync(application =>
                application.Status == ApplicationStatus.Beworben
                || application.Status == ApplicationStatus.Gespraech),
            Interviews = await applications.CountAsync(application => application.Status == ApplicationStatus.Gespraech),
            Rejections = await applications.CountAsync(application => application.Status == ApplicationStatus.Absage),
            Offers = await applications.CountAsync(application => application.Status == ApplicationStatus.Angebot),
            LatestApplications = await applications
                .OrderByDescending(application => application.ApplicationDate)
                .ThenBy(application => application.CompanyName)
                .Take(5)
                .ToListAsync()
        };

        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [AllowAnonymous]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("Für diese Aktion muss ein Benutzer angemeldet sein.");
    }
}

using System.Diagnostics;
using System.Security.Claims;
using LabourHiringSystem.Data;
using LabourHiringSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabourHiringSystem.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.RecentJobs = await _context.JobPostings
            .Include(j => j.EmployerUser)
            .Where(j => j.Status == "Open")
            .OrderByDescending(j => j.PostedDate)
            .Take(4)
            .ToListAsync();

        ViewBag.TotalJobsCount = await _context.JobPostings.CountAsync(j => j.Status == "Open");
        ViewBag.TotalLabourCount = await _context.LabourProfiles.CountAsync();
        ViewBag.TotalEmployerCount = await _context.EmployerProfiles.CountAsync();

        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                if (User.IsInRole("Labour"))
                {
                    ViewBag.MyApplicationsCount = await _context.JobApplications
                        .CountAsync(a => a.LabourId == userId);
                    ViewBag.LabourProfile = await _context.LabourProfiles
                        .FirstOrDefaultAsync(lp => lp.UserId == userId);
                }
                else if (User.IsInRole("Employer"))
                {
                    ViewBag.MyJobsCount = await _context.JobPostings
                        .CountAsync(j => j.EmployerId == userId);
                    ViewBag.PendingApplicationsCount = await _context.JobApplications
                        .CountAsync(a => a.JobPosting != null && a.JobPosting.EmployerId == userId && a.Status == "Pending");
                    ViewBag.EmployerProfile = await _context.EmployerProfiles
                        .FirstOrDefaultAsync(ep => ep.UserId == userId);
                }
            }
        }

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
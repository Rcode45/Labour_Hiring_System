using System.Security.Claims;
using LabourHiringSystem.Data;
using LabourHiringSystem.Models;
using LabourHiringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabourHiringSystem.Controllers;

public class EmployerProfileController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmployerProfileController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: EmployerProfile/Index - Directory of Employers
    public async Task<IActionResult> Index(string? companyName, string? city)
    {
        var query = _context.EmployerProfiles
            .Include(ep => ep.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(companyName))
        {
            query = query.Where(ep => ep.CompanyName.ToLower().Contains(companyName.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(ep => ep.City.ToLower().Contains(city.ToLower()));
        }

        ViewBag.CompanyName = companyName;
        ViewBag.City = city;

        var employers = await query.ToListAsync();
        return View(employers);
    }

    // GET: EmployerProfile/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var employer = await _context.EmployerProfiles
            .Include(ep => ep.User)
            .FirstOrDefaultAsync(ep => ep.EmployerProfileId == id || ep.UserId == id);

        if (employer == null)
        {
            TempData["Error"] = "Employer Profile not found.";
            return RedirectToAction("Index");
        }

        ViewBag.ActiveJobs = await _context.JobPostings
            .Where(jp => jp.EmployerId == employer.UserId && jp.Status == "Open")
            .ToListAsync();

        return View(employer);
    }

    // GET: EmployerProfile/Manage
    [Authorize]
    public async Task<IActionResult> Manage()
    {
        int userId = GetCurrentUserId();
        var profile = await _context.EmployerProfiles
            .FirstOrDefaultAsync(ep => ep.UserId == userId);

        var viewModel = new EmployerProfileViewModel
        {
            UserId = userId,
            UserEmail = User.FindFirstValue(ClaimTypes.Email) ?? ""
        };

        if (profile != null)
        {
            viewModel.EmployerProfileId = profile.EmployerProfileId;
            viewModel.CompanyName = profile.CompanyName;
            viewModel.IndustryType = profile.IndustryType;
            viewModel.Phone = profile.Phone;
            viewModel.Address = profile.Address;
            viewModel.City = profile.City;
            viewModel.Description = profile.Description;
        }

        return View(viewModel);
    }

    // POST: EmployerProfile/Manage
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Manage(EmployerProfileViewModel model)
    {
        int userId = GetCurrentUserId();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var profile = await _context.EmployerProfiles.FirstOrDefaultAsync(ep => ep.UserId == userId);

        if (profile == null)
        {
            profile = new EmployerProfile
            {
                UserId = userId,
                CompanyName = model.CompanyName,
                IndustryType = model.IndustryType,
                Phone = model.Phone,
                Address = model.Address,
                City = model.City,
                Description = model.Description,
                UpdatedAt = DateTime.Now
            };
            _context.EmployerProfiles.Add(profile);
        }
        else
        {
            profile.CompanyName = model.CompanyName;
            profile.IndustryType = model.IndustryType;
            profile.Phone = model.Phone;
            profile.Address = model.Address;
            profile.City = model.City;
            profile.Description = model.Description;
            profile.UpdatedAt = DateTime.Now;
            _context.EmployerProfiles.Update(profile);
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = "Employer Company Profile updated successfully!";
        return RedirectToAction("Manage");
    }

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (claim != null && int.TryParse(claim.Value, out int userId))
        {
            return userId;
        }
        return HttpContext.Session.GetInt32("UserId") ?? 0;
    }
}

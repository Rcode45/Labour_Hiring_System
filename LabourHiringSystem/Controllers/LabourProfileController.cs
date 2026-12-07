using System.Security.Claims;
using LabourHiringSystem.Data;
using LabourHiringSystem.Models;
using LabourHiringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabourHiringSystem.Controllers;

public class LabourProfileController : Controller
{
    private readonly ApplicationDbContext _context;

    public LabourProfileController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: LabourProfile/Index - Browse Workers
    public async Task<IActionResult> Index(string? searchSkill, string? city, string? status)
    {
        var query = _context.LabourProfiles
            .Include(lp => lp.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchSkill))
        {
            query = query.Where(lp => lp.Skills.ToLower().Contains(searchSkill.ToLower()) ||
                                      (lp.Bio != null && lp.Bio.ToLower().Contains(searchSkill.ToLower())));
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            query = query.Where(lp => lp.City.ToLower().Contains(city.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(lp => lp.AvailabilityStatus == status);
        }

        ViewBag.SearchSkill = searchSkill;
        ViewBag.City = city;
        ViewBag.Status = status;

        var profiles = await query.ToListAsync();
        return View(profiles);
    }

    // GET: LabourProfile/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var profile = await _context.LabourProfiles
            .Include(lp => lp.User)
            .FirstOrDefaultAsync(lp => lp.LabourProfileId == id || lp.UserId == id);

        if (profile == null)
        {
            TempData["Error"] = "Labour Profile not found.";
            return RedirectToAction("Index");
        }

        return View(profile);
    }

    // GET: LabourProfile/Manage
    [Authorize]
    public async Task<IActionResult> Manage()
    {
        int userId = GetCurrentUserId();
        var profile = await _context.LabourProfiles
            .Include(lp => lp.User)
            .FirstOrDefaultAsync(lp => lp.UserId == userId);

        var viewModel = new LabourProfileViewModel
        {
            UserId = userId,
            UserFullName = User.Identity?.Name ?? "",
            UserEmail = User.FindFirstValue(ClaimTypes.Email) ?? ""
        };

        if (profile != null)
        {
            viewModel.LabourProfileId = profile.LabourProfileId;
            viewModel.Skills = profile.Skills;
            viewModel.ExperienceYears = profile.ExperienceYears;
            viewModel.ExpectedDailyWage = profile.ExpectedDailyWage;
            viewModel.City = profile.City;
            viewModel.Phone = profile.Phone;
            viewModel.AvailabilityStatus = profile.AvailabilityStatus;
            viewModel.Bio = profile.Bio;
        }

        return View(viewModel);
    }

    // POST: LabourProfile/Manage
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Manage(LabourProfileViewModel model)
    {
        int userId = GetCurrentUserId();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var profile = await _context.LabourProfiles.FirstOrDefaultAsync(lp => lp.UserId == userId);

        if (profile == null)
        {
            profile = new LabourProfile
            {
                UserId = userId,
                Skills = model.Skills,
                ExperienceYears = model.ExperienceYears,
                ExpectedDailyWage = model.ExpectedDailyWage,
                City = model.City,
                Phone = model.Phone,
                AvailabilityStatus = model.AvailabilityStatus,
                Bio = model.Bio,
                UpdatedAt = DateTime.Now
            };
            _context.LabourProfiles.Add(profile);
        }
        else
        {
            profile.Skills = model.Skills;
            profile.ExperienceYears = model.ExperienceYears;
            profile.ExpectedDailyWage = model.ExpectedDailyWage;
            profile.City = model.City;
            profile.Phone = model.Phone;
            profile.AvailabilityStatus = model.AvailabilityStatus;
            profile.Bio = model.Bio;
            profile.UpdatedAt = DateTime.Now;
            _context.LabourProfiles.Update(profile);
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = "Your Labour Profile has been saved successfully!";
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

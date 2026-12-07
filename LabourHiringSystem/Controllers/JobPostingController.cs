using System.Security.Claims;
using LabourHiringSystem.Data;
using LabourHiringSystem.Models;
using LabourHiringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabourHiringSystem.Controllers;

public class JobPostingController : Controller
{
    private readonly ApplicationDbContext _context;

    public JobPostingController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: JobPosting/Index - All jobs list
    public async Task<IActionResult> Index()
    {
        var jobs = await _context.JobPostings
            .Include(jp => jp.EmployerUser)
            .OrderByDescending(jp => jp.PostedDate)
            .ToListAsync();

        return View(jobs);
    }

    // GET: JobPosting/MyJobs - Employer specific job list
    [Authorize]
    public async Task<IActionResult> MyJobs()
    {
        int userId = GetCurrentUserId();

        var jobs = await _context.JobPostings
            .Include(jp => jp.JobApplications)
            .Where(jp => jp.EmployerId == userId)
            .OrderByDescending(jp => jp.PostedDate)
            .ToListAsync();

        return View(jobs);
    }

    // GET: JobPosting/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var job = await _context.JobPostings
            .Include(jp => jp.EmployerUser)
            .Include(jp => jp.EmployerUser!.EmployerProfile)
            .Include(jp => jp.JobApplications)
            .FirstOrDefaultAsync(jp => jp.JobPostingId == id);

        if (job == null)
        {
            TempData["Error"] = "Job posting not found.";
            return RedirectToAction("Index");
        }

        int currentUserId = GetCurrentUserId();
        bool hasApplied = false;
        if (currentUserId > 0)
        {
            hasApplied = await _context.JobApplications
                .AnyAsync(ja => ja.JobPostingId == id && ja.LabourId == currentUserId);
        }

        ViewBag.HasApplied = hasApplied;
        return View(job);
    }

    // GET: JobPosting/Create
    [Authorize(Roles = "Employer,Admin")]
    public IActionResult Create()
    {
        return View(new JobPostingViewModel());
    }

    // POST: JobPosting/Create
    [HttpPost]
    [Authorize(Roles = "Employer,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(JobPostingViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        int userId = GetCurrentUserId();

        var job = new JobPosting
        {
            EmployerId = userId,
            Title = model.Title,
            Category = model.Category,
            Description = model.Description,
            RequiredSkills = model.RequiredSkills,
            RequiredExperience = model.RequiredExperience,
            DailyRate = model.DailyRate,
            Location = model.Location,
            Status = "Open",
            PostedDate = DateTime.Now
        };

        _context.JobPostings.Add(job);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Job posting created successfully!";
        return RedirectToAction("MyJobs");
    }

    // GET: JobPosting/Edit/5
    [Authorize(Roles = "Employer,Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        int userId = GetCurrentUserId();
        bool isAdmin = User.IsInRole("Admin");

        var job = await _context.JobPostings.FirstOrDefaultAsync(jp => jp.JobPostingId == id);
        if (job == null) return NotFound();

        if (!isAdmin && job.EmployerId != userId)
        {
            TempData["Error"] = "You are not authorized to edit this job posting.";
            return RedirectToAction("MyJobs");
        }

        var viewModel = new JobPostingViewModel
        {
            JobPostingId = job.JobPostingId,
            Title = job.Title,
            Category = job.Category,
            Description = job.Description,
            RequiredSkills = job.RequiredSkills,
            RequiredExperience = job.RequiredExperience,
            DailyRate = job.DailyRate,
            Location = job.Location,
            Status = job.Status
        };

        return View(viewModel);
    }

    // POST: JobPosting/Edit/5
    [HttpPost]
    [Authorize(Roles = "Employer,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, JobPostingViewModel model)
    {
        if (id != model.JobPostingId) return BadRequest();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        int userId = GetCurrentUserId();
        bool isAdmin = User.IsInRole("Admin");

        var job = await _context.JobPostings.FirstOrDefaultAsync(jp => jp.JobPostingId == id);
        if (job == null) return NotFound();

        if (!isAdmin && job.EmployerId != userId)
        {
            TempData["Error"] = "You are not authorized to edit this job posting.";
            return RedirectToAction("MyJobs");
        }

        job.Title = model.Title;
        job.Category = model.Category;
        job.Description = model.Description;
        job.RequiredSkills = model.RequiredSkills;
        job.RequiredExperience = model.RequiredExperience;
        job.DailyRate = model.DailyRate;
        job.Location = model.Location;
        job.Status = model.Status;

        _context.JobPostings.Update(job);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Job posting updated successfully.";
        return RedirectToAction("MyJobs");
    }

    // POST: JobPosting/ToggleStatus/5
    [HttpPost]
    [Authorize(Roles = "Employer,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        int userId = GetCurrentUserId();
        bool isAdmin = User.IsInRole("Admin");

        var job = await _context.JobPostings.FirstOrDefaultAsync(jp => jp.JobPostingId == id);
        if (job == null) return NotFound();

        if (!isAdmin && job.EmployerId != userId)
        {
            TempData["Error"] = "Unauthorized action.";
            return RedirectToAction("MyJobs");
        }

        job.Status = job.Status == "Open" ? "Closed" : "Open";
        _context.JobPostings.Update(job);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Job posting status changed to {job.Status}.";
        return RedirectToAction("MyJobs");
    }

    // POST: JobPosting/Delete/5
    [HttpPost]
    [Authorize(Roles = "Employer,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        int userId = GetCurrentUserId();
        bool isAdmin = User.IsInRole("Admin");

        var job = await _context.JobPostings.FirstOrDefaultAsync(jp => jp.JobPostingId == id);
        if (job == null) return NotFound();

        if (!isAdmin && job.EmployerId != userId)
        {
            TempData["Error"] = "Unauthorized action.";
            return RedirectToAction("MyJobs");
        }

        _context.JobPostings.Remove(job);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Job posting deleted successfully.";
        return RedirectToAction("MyJobs");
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

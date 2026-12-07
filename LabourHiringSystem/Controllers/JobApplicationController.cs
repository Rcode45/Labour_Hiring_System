using System.Security.Claims;
using LabourHiringSystem.Data;
using LabourHiringSystem.Models;
using LabourHiringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabourHiringSystem.Controllers;

[Authorize]
public class JobApplicationController : Controller
{
    private readonly ApplicationDbContext _context;

    public JobApplicationController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: JobApplication/Apply/5
    public async Task<IActionResult> Apply(int id)
    {
        int userId = GetCurrentUserId();

        var job = await _context.JobPostings
            .Include(jp => jp.EmployerUser)
            .FirstOrDefaultAsync(jp => jp.JobPostingId == id);

        if (job == null)
        {
            TempData["Error"] = "Job posting not found.";
            return RedirectToAction("Index", "JobSearch");
        }

        // Check if already applied
        var existingApp = await _context.JobApplications
            .FirstOrDefaultAsync(ja => ja.JobPostingId == id && ja.LabourId == userId);

        if (existingApp != null)
        {
            TempData["Error"] = "You have already submitted an application for this job posting.";
            return RedirectToAction("MyApplications");
        }

        // Get Labour profile for default wage if available
        var labourProfile = await _context.LabourProfiles
            .FirstOrDefaultAsync(lp => lp.UserId == userId);

        decimal defaultWage = labourProfile != null && labourProfile.ExpectedDailyWage > 0
            ? labourProfile.ExpectedDailyWage
            : job.DailyRate;

        var viewModel = new JobApplicationViewModel
        {
            JobPostingId = job.JobPostingId,
            JobTitle = job.Title,
            EmployerName = job.EmployerUser?.Name ?? "Employer",
            Category = job.Category,
            Location = job.Location,
            PostedDailyRate = job.DailyRate,
            ExpectedDailyWage = defaultWage
        };

        return View(viewModel);
    }

    // POST: JobApplication/Apply/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(JobApplicationViewModel model)
    {
        int userId = GetCurrentUserId();

        var job = await _context.JobPostings.FirstOrDefaultAsync(jp => jp.JobPostingId == model.JobPostingId);
        if (job == null)
        {
            TempData["Error"] = "Job posting not found.";
            return RedirectToAction("Index", "JobSearch");
        }

        // Check duplicate
        var existingApp = await _context.JobApplications
            .FirstOrDefaultAsync(ja => ja.JobPostingId == model.JobPostingId && ja.LabourId == userId);

        if (existingApp != null)
        {
            TempData["Error"] = "You have already applied to this job posting.";
            return RedirectToAction("MyApplications");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var application = new JobApplication
        {
            JobPostingId = model.JobPostingId,
            LabourId = userId,
            ApplicationDate = DateTime.Now,
            ExpectedDailyWage = model.ExpectedDailyWage,
            CoverNote = model.CoverNote,
            Status = "Pending"
        };

        _context.JobApplications.Add(application);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Your job application has been submitted successfully!";
        return RedirectToAction("MyApplications");
    }

    // GET: JobApplication/MyApplications (For Labourer)
    public async Task<IActionResult> MyApplications()
    {
        int userId = GetCurrentUserId();

        var applications = await _context.JobApplications
            .Include(ja => ja.JobPosting)
            .Include(ja => ja.JobPosting!.EmployerUser)
            .Where(ja => ja.LabourId == userId)
            .OrderByDescending(ja => ja.ApplicationDate)
            .ToListAsync();

        return View(applications);
    }

    // GET: JobApplication/ApplicantsForJob/5 (For Employer)
    [Authorize(Roles = "Employer,Admin")]
    public async Task<IActionResult> ApplicantsForJob(int id)
    {
        int userId = GetCurrentUserId();
        bool isAdmin = User.IsInRole("Admin");

        var job = await _context.JobPostings
            .FirstOrDefaultAsync(jp => jp.JobPostingId == id);

        if (job == null) return NotFound();

        if (!isAdmin && job.EmployerId != userId)
        {
            TempData["Error"] = "Unauthorized action.";
            return RedirectToAction("MyJobs", "JobPosting");
        }

        var applications = await _context.JobApplications
            .Include(ja => ja.LabourUser)
            .Include(ja => ja.LabourUser!.LabourProfile)
            .Where(ja => ja.JobPostingId == id)
            .OrderByDescending(ja => ja.ApplicationDate)
            .ToListAsync();

        ViewBag.Job = job;
        return View(applications);
    }

    // POST: JobApplication/UpdateStatus (For Employer)
    [HttpPost]
    [Authorize(Roles = "Employer,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(ApplicationStatusUpdateViewModel model)
    {
        var application = await _context.JobApplications
            .Include(ja => ja.JobPosting)
            .FirstOrDefaultAsync(ja => ja.JobApplicationId == model.JobApplicationId);

        if (application == null) return NotFound();

        int userId = GetCurrentUserId();
        bool isAdmin = User.IsInRole("Admin");

        if (!isAdmin && application.JobPosting?.EmployerId != userId)
        {
            TempData["Error"] = "Unauthorized action.";
            return RedirectToAction("MyJobs", "JobPosting");
        }

        application.Status = model.Status;
        application.EmployerComments = model.EmployerComments;

        _context.JobApplications.Update(application);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Application status updated to {model.Status}.";
        return RedirectToAction("ApplicantsForJob", new { id = application.JobPostingId });
    }

    // POST: JobApplication/Cancel/5 (For Labourer)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        int userId = GetCurrentUserId();

        var application = await _context.JobApplications
            .FirstOrDefaultAsync(ja => ja.JobApplicationId == id && ja.LabourId == userId);

        if (application == null) return NotFound();

        application.Status = "Cancelled";
        _context.JobApplications.Update(application);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Application cancelled successfully.";
        return RedirectToAction("MyApplications");
    }

    // GET: JobApplication/AllApplications (For Admin)
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AllApplications()
    {
        var applications = await _context.JobApplications
            .Include(ja => ja.JobPosting)
            .Include(ja => ja.JobPosting!.EmployerUser)
            .Include(ja => ja.LabourUser)
            .OrderByDescending(ja => ja.ApplicationDate)
            .ToListAsync();

        return View(applications);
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

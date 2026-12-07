using System.Security.Claims;
using LabourHiringSystem.Data;
using LabourHiringSystem.Models;
using LabourHiringSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabourHiringSystem.Controllers;

public class JobSearchController : Controller
{
    private readonly ApplicationDbContext _context;

    public JobSearchController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: JobSearch/Index
    public async Task<IActionResult> Index(string? searchTerm, string? category, string? location, decimal? maxDailyRate, int? minExperience)
    {
        var query = _context.JobPostings
            .Include(jp => jp.EmployerUser)
            .Where(jp => jp.Status == "Open")
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string term = searchTerm.ToLower();
            query = query.Where(jp => jp.Title.ToLower().Contains(term) ||
                                      jp.Description.ToLower().Contains(term) ||
                                      jp.RequiredSkills.ToLower().Contains(term) ||
                                      jp.Category.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(jp => jp.Category.ToLower() == category.ToLower());
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            query = query.Where(jp => jp.Location.ToLower().Contains(location.ToLower()));
        }

        if (maxDailyRate.HasValue && maxDailyRate.Value > 0)
        {
            query = query.Where(jp => jp.DailyRate <= maxDailyRate.Value);
        }

        if (minExperience.HasValue && minExperience.Value > 0)
        {
            query = query.Where(jp => jp.RequiredExperience <= minExperience.Value);
        }

        var matchingJobs = await query.OrderByDescending(jp => jp.PostedDate).ToListAsync();

        // Get Available Categories and Locations for Filter Dropdowns
        var categories = await _context.JobPostings
            .Select(jp => jp.Category)
            .Distinct()
            .Where(c => !string.IsNullOrEmpty(c))
            .ToListAsync();

        var locations = await _context.JobPostings
            .Select(jp => jp.Location)
            .Distinct()
            .Where(l => !string.IsNullOrEmpty(l))
            .ToListAsync();

        // Smart Recommendation for Labourer
        int currentUserId = GetCurrentUserId();
        LabourProfile? currentProfile = null;
        List<JobPosting> recommendedJobs = new List<JobPosting>();

        if (currentUserId > 0)
        {
            currentProfile = await _context.LabourProfiles
                .FirstOrDefaultAsync(lp => lp.UserId == currentUserId);

            if (currentProfile != null && !string.IsNullOrWhiteSpace(currentProfile.Skills))
            {
                var workerSkills = currentProfile.Skills
                    .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim().ToLower())
                    .ToList();

                string workerCity = currentProfile.City.ToLower();

                var allOpenJobs = await _context.JobPostings
                    .Include(jp => jp.EmployerUser)
                    .Where(jp => jp.Status == "Open")
                    .ToListAsync();

                recommendedJobs = allOpenJobs
                    .Select(job =>
                    {
                        int score = 0;
                        string jobCat = job.Category.ToLower();
                        string jobSkills = job.RequiredSkills.ToLower();
                        string jobLoc = job.Location.ToLower();

                        // Score location match
                        if (!string.IsNullOrEmpty(workerCity) && jobLoc.Contains(workerCity))
                        {
                            score += 30;
                        }

                        // Score skill match
                        foreach (var skill in workerSkills)
                        {
                            if (jobCat.Contains(skill) || jobSkills.Contains(skill))
                            {
                                score += 25;
                            }
                        }

                        // Experience match
                        if (currentProfile.ExperienceYears >= job.RequiredExperience)
                        {
                            score += 15;
                        }

                        return new { Job = job, Score = score };
                    })
                    .Where(x => x.Score > 0)
                    .OrderByDescending(x => x.Score)
                    .Select(x => x.Job)
                    .Take(5)
                    .ToList();
            }
        }

        var viewModel = new JobSearchViewModel
        {
            SearchTerm = searchTerm,
            Category = category,
            Location = location,
            MaxDailyRate = maxDailyRate,
            MinExperience = minExperience,
            JobPostings = matchingJobs,
            RecommendedJobs = recommendedJobs,
            AvailableCategories = categories,
            AvailableLocations = locations,
            CurrentLabourProfile = currentProfile
        };

        return View(viewModel);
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

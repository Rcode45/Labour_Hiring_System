using System.Collections.Generic;
using LabourHiringSystem.Models;

namespace LabourHiringSystem.ViewModels;

public class JobSearchViewModel
{
    public string? SearchTerm { get; set; }

    public string? Category { get; set; }

    public string? Location { get; set; }

    public decimal? MaxDailyRate { get; set; }

    public int? MinExperience { get; set; }

    public List<JobPosting> JobPostings { get; set; } = new List<JobPosting>();

    public List<JobPosting> RecommendedJobs { get; set; } = new List<JobPosting>();

    public List<string> AvailableCategories { get; set; } = new List<string>();

    public List<string> AvailableLocations { get; set; } = new List<string>();

    public LabourProfile? CurrentLabourProfile { get; set; }
}

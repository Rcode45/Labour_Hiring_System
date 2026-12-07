using System;
using System.Collections.Generic;

namespace LabourHiringSystem.Models;

public class JobPosting
{
    public int JobPostingId { get; set; }

    public int EmployerId { get; set; }

    public User? EmployerUser { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string RequiredSkills { get; set; } = string.Empty;

    public int RequiredExperience { get; set; }

    public decimal DailyRate { get; set; }

    public string Location { get; set; } = string.Empty;

    public string Status { get; set; } = "Open";

    public DateTime PostedDate { get; set; } = DateTime.Now;

    public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
}

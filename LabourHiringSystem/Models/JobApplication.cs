using System;

namespace LabourHiringSystem.Models;

public class JobApplication
{
    public int JobApplicationId { get; set; }

    public int JobPostingId { get; set; }

    public JobPosting? JobPosting { get; set; }

    public int LabourId { get; set; }

    public User? LabourUser { get; set; }

    public DateTime ApplicationDate { get; set; } = DateTime.Now;

    public decimal ExpectedDailyWage { get; set; }

    public string? CoverNote { get; set; }

    public string Status { get; set; } = "Pending";

    public string? EmployerComments { get; set; }
}

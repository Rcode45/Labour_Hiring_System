using System;

namespace LabourHiringSystem.Models;

public class LabourProfile
{
    public int LabourProfileId { get; set; }

    public int UserId { get; set; }

    public User? User { get; set; }

    public string Skills { get; set; } = string.Empty;

    public int ExperienceYears { get; set; }

    public decimal ExpectedDailyWage { get; set; }

    public string City { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string AvailabilityStatus { get; set; } = "Available";

    public string? Bio { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

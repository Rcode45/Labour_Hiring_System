using System;

namespace LabourHiringSystem.Models;

public class EmployerProfile
{
    public int EmployerProfileId { get; set; }

    public int UserId { get; set; }

    public User? User { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string IndustryType { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

using System;
using System.Collections.Generic;

namespace LabourHiringSystem.Models;

public class User
{
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Location { get; set; }

    public int RoleId { get; set; }

    public Role? Role { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public LabourProfile? LabourProfile { get; set; }

    public EmployerProfile? EmployerProfile { get; set; }

    public ICollection<JobPosting> JobPostings { get; set; } = new List<JobPosting>();

    public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
}
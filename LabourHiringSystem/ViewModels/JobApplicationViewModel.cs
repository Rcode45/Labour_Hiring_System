using System.ComponentModel.DataAnnotations;

namespace LabourHiringSystem.ViewModels;

public class JobApplicationViewModel
{
    public int JobPostingId { get; set; }

    public string JobTitle { get; set; } = string.Empty;

    public string EmployerName { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public decimal PostedDailyRate { get; set; }

    [Required(ErrorMessage = "Expected Daily Wage is required.")]
    [Range(100, 100000, ErrorMessage = "Wage must be realistic.")]
    [Display(Name = "Your Expected Daily Wage (₹)")]
    public decimal ExpectedDailyWage { get; set; }

    [Display(Name = "Message / Pitch to Employer")]
    [StringLength(500, ErrorMessage = "Cover note cannot exceed 500 characters.")]
    public string? CoverNote { get; set; }
}

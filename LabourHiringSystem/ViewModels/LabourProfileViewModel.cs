using System.ComponentModel.DataAnnotations;

namespace LabourHiringSystem.ViewModels;

public class LabourProfileViewModel
{
    public int LabourProfileId { get; set; }

    public int UserId { get; set; }

    public string UserFullName { get; set; } = string.Empty;

    public string UserEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please list your primary skills.")]
    [Display(Name = "Skills (e.g. Masonry, Plumbing, Painting)")]
    public string Skills { get; set; } = string.Empty;

    [Required(ErrorMessage = "Experience years is required.")]
    [Range(0, 50, ErrorMessage = "Experience must be between 0 and 50 years.")]
    [Display(Name = "Years of Experience")]
    public int ExperienceYears { get; set; }

    [Required(ErrorMessage = "Expected daily wage is required.")]
    [Range(100, 100000, ErrorMessage = "Daily wage must be a realistic amount.")]
    [Display(Name = "Expected Daily Wage (₹)")]
    public decimal ExpectedDailyWage { get; set; }

    [Required(ErrorMessage = "City is required.")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Availability status is required.")]
    [Display(Name = "Availability Status")]
    public string AvailabilityStatus { get; set; } = "Available";

    [StringLength(500, ErrorMessage = "Bio cannot exceed 500 characters.")]
    public string? Bio { get; set; }
}

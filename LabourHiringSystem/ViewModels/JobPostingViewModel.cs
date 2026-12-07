using System.ComponentModel.DataAnnotations;

namespace LabourHiringSystem.ViewModels;

public class JobPostingViewModel
{
    public int JobPostingId { get; set; }

    [Required(ErrorMessage = "Job Title is required.")]
    [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Job Description is required.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Required skills are required.")]
    [Display(Name = "Required Skills")]
    public string RequiredSkills { get; set; } = string.Empty;

    [Required(ErrorMessage = "Required experience is required.")]
    [Range(0, 40, ErrorMessage = "Experience must be between 0 and 40 years.")]
    [Display(Name = "Required Experience (Years)")]
    public int RequiredExperience { get; set; }

    [Required(ErrorMessage = "Daily rate is required.")]
    [Range(100, 100000, ErrorMessage = "Daily rate must be a valid amount.")]
    [Display(Name = "Daily Wage / Rate (₹)")]
    public decimal DailyRate { get; set; }

    [Required(ErrorMessage = "Location is required.")]
    public string Location { get; set; } = string.Empty;

    public string Status { get; set; } = "Open";
}

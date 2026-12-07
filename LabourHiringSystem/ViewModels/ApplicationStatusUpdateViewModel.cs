using System.ComponentModel.DataAnnotations;

namespace LabourHiringSystem.ViewModels;

public class ApplicationStatusUpdateViewModel
{
    public int JobApplicationId { get; set; }

    public int JobPostingId { get; set; }

    [Required]
    public string Status { get; set; } = "Pending";

    [Display(Name = "Employer Comments / Instructions")]
    [StringLength(300, ErrorMessage = "Comments cannot exceed 300 characters.")]
    public string? EmployerComments { get; set; }
}

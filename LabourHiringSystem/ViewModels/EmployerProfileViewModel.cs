using System.ComponentModel.DataAnnotations;

namespace LabourHiringSystem.ViewModels;

public class EmployerProfileViewModel
{
    public int EmployerProfileId { get; set; }

    public int UserId { get; set; }

    public string UserEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Company/Business Name is required.")]
    [Display(Name = "Company or Business Name")]
    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Industry Type is required.")]
    [Display(Name = "Industry Sector")]
    public string IndustryType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required.")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    public string City { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }
}

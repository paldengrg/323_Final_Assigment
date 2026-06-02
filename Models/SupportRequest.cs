using System.ComponentModel.DataAnnotations;

namespace StudentResourcePortal.Models;

/// <summary>
/// Model representing a wellbeing or academic support request.
/// Includes comprehensive validation rules satisfying the assessment requirement.
/// Can be submitted by both guests and authenticated students.
/// </summary>
public class SupportRequest
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Full name must be between 3 and 100 characters.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Student ID is required.")]
    [StringLength(20, MinimumLength = 5, ErrorMessage = "Student ID must be between 5 and 20 alphanumeric characters.")]
    [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Student ID must contain only letters and numbers.")]
    [Display(Name = "Student ID")]
    public string StudentId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a support category.")]
    [StringLength(50)]
    [Display(Name = "Support Category")]
    public string SupportCategory { get; set; } = string.Empty; // Academic Help, Technical Issue, Assignment Guidance, Career Support, Wellbeing Support

    [Required(ErrorMessage = "Please provide details of your support request.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Your description must be between 10 and 2000 characters.")]
    [Display(Name = "Support Message Details")]
    public string Message { get; set; } = string.Empty;

    [Required(ErrorMessage = "Preferred contact method is required.")]
    [StringLength(50)]
    [Display(Name = "Preferred Contact Method")]
    public string PreferredContactMethod { get; set; } = string.Empty; // Email, Phone Call, Teams Meeting

    [Display(Name = "Submitted Date")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

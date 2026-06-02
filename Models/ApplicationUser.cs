using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace StudentResourcePortal.Models;

/// <summary>
/// Custom user model that extends the default IdentityUser
/// to include Student ID, Full Name, and navigation properties for saved resources and study tasks.
/// Useful for the report's discussion on authentication.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Student ID")]
    public string? StudentId { get; set; }

    // Navigation properties representing relationships
    // One ApplicationUser has many SavedResources
    public virtual ICollection<SavedResource> SavedResources { get; set; } = new List<SavedResource>();
    
    // One ApplicationUser has many StudyTasks
    public virtual ICollection<StudyTask> StudyTasks { get; set; } = new List<StudyTask>();
}

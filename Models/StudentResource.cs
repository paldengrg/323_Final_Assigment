using System.ComponentModel.DataAnnotations;

namespace StudentResourcePortal.Models;

/// <summary>
/// Model representing a Student Resource.
/// Standard properties for learning assets.
/// Relationship: One ResourceCategory has many StudentResources.
/// </summary>
public class StudentResource
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    // Relationship navigation property
    public virtual ResourceCategory? Category { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Resource Type")]
    public string ResourceType { get; set; } = string.Empty; // Notes, Tutorial, Video, Website Link, Template, Checklist

    [Required]
    [Url]
    [StringLength(500)]
    [Display(Name = "File/Link URL")]
    public string FileUrl { get; set; } = string.Empty;

    [Url]
    [StringLength(500)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Author/Source")]
    public string Author { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date Uploaded")]
    public DateTime DateUploaded { get; set; } = DateTime.UtcNow;

    [Display(Name = "Featured Resource?")]
    public bool IsFeatured { get; set; } = false;

    [StringLength(1000)]
    [Display(Name = "Accessibility Notes")]
    public string? AccessibilityNote { get; set; } // Helpful for disadvantaged students discussion

    // Navigation property: One StudentResource has many SavedResources
    public virtual ICollection<SavedResource> SavedResources { get; set; } = new List<SavedResource>();
}

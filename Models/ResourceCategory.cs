using System.ComponentModel.DataAnnotations;

namespace StudentResourcePortal.Models;

/// <summary>
/// Model representing a Resource Category.
/// e.g. Programming, Database, Wellbeing.
/// Relationship: One ResourceCategory has many StudentResources.
/// </summary>
public class ResourceCategory
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Category Name")]
    public string Name { get; set; } = string.Empty;

    // Navigation property
    public virtual ICollection<StudentResource> Resources { get; set; } = new List<StudentResource>();
}

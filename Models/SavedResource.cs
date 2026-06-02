using System.ComponentModel.DataAnnotations;

namespace StudentResourcePortal.Models;

/// <summary>
/// Join entity representing a user's bookmarked/saved student resource.
/// Many-to-Many junction between ApplicationUser and StudentResource.
/// </summary>
public class SavedResource
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public virtual ApplicationUser? User { get; set; }

    [Required]
    public int ResourceId { get; set; }

    public virtual StudentResource? Resource { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace StudentResourcePortal.Models;

/// <summary>
/// Model representing an academic task in the study planner.
/// Unique to each student user.
/// </summary>
public class StudyTask
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public virtual ApplicationUser? User { get; set; }

    [Required(ErrorMessage = "Task Title is required.")]
    [StringLength(100, ErrorMessage = "Task Title cannot exceed 100 characters.")]
    [Display(Name = "Task Title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Unit/Course Name is required.")]
    [StringLength(100, ErrorMessage = "Unit Name cannot exceed 100 characters.")]
    [Display(Name = "Unit Name")]
    public string UnitName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Due Date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Due Date")]
    public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(7);

    [Required(ErrorMessage = "Priority is required.")]
    [StringLength(20)]
    public string Priority { get; set; } = "Medium"; // Low, Medium, High

    [Required(ErrorMessage = "Status is required.")]
    [StringLength(20)]
    public string Status { get; set; } = "Pending"; // Pending, Completed

    [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters.")]
    public string? Notes { get; set; }
}

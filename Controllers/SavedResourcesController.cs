using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentResourcePortal.Data;
using StudentResourcePortal.Models;

namespace StudentResourcePortal.Controllers;

/// <summary>
/// Controller managing student saved resources (bookmarks).
/// Restricted only to authenticated Students.
/// Includes strict safety checks against duplicates.
/// </summary>
[Authorize(Roles = "Student")]
public class SavedResourcesController : Controller
{
    private readonly ApplicationDbContext _context;

    public SavedResourcesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: SavedResources
    public async Task<IActionResult> Index()
    {
        var userEmail = User.Identity?.Name;
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

        if (user == null)
        {
            return Challenge();
        }

        var savedItems = await _context.SavedResources
            .Include(sr => sr.Resource)
            .ThenInclude(r => r!.Category)
            .Where(sr => sr.UserId == user.Id)
            .ToListAsync();

        return View(savedItems);
    }

    // POST: SavedResources/Save
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(int resourceId)
    {
        var userEmail = User.Identity?.Name;
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

        if (user == null)
        {
            return Challenge();
        }

        var resource = await _context.StudentResources.FindAsync(resourceId);
        if (resource == null)
        {
            return NotFound();
        }

        // Prevent duplicate bookmarking
        var alreadySaved = await _context.SavedResources.AnyAsync(sr => sr.UserId == user.Id && sr.ResourceId == resourceId);
        if (!alreadySaved)
        {
            try
            {
                var savedResource = new SavedResource
                {
                    UserId = user.Id,
                    ResourceId = resourceId
                };
                _context.SavedResources.Add(savedResource);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Resource '{resource.Title}' has been added to your Saved Resources.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Could not bookmark this resource: {ex.Message}";
            }
        }
        else
        {
            TempData["ErrorMessage"] = "You have already bookmarked this resource.";
        }

        return RedirectToAction("Details", "Resources", new { id = resourceId });
    }

    // POST: SavedResources/Remove
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id, string? redirectArea)
    {
        var userEmail = User.Identity?.Name;
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

        if (user == null)
        {
            return Challenge();
        }

        // Ensure user can only remove their own bookmark records
        var savedResource = await _context.SavedResources.FirstOrDefaultAsync(sr => sr.Id == id && sr.UserId == user.Id);
        int targetResourceId = 0;
        if (savedResource != null)
        {
            targetResourceId = savedResource.ResourceId;
            try
            {
                _context.SavedResources.Remove(savedResource);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Resource bookmark was successfully removed.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to remove bookmark: {ex.Message}";
            }
        }

        if (redirectArea == "Details" && targetResourceId > 0)
        {
            return RedirectToAction("Details", "Resources", new { id = targetResourceId });
        }

        return RedirectToAction(nameof(Index));
    }
}

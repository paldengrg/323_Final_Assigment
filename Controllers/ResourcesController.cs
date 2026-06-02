using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentResourcePortal.Data;
using StudentResourcePortal.Models;

namespace StudentResourcePortal.Controllers;

/// <summary>
/// Controller managing student resources.
/// Supports public searching/filtering for students,
/// and full authenticated CRUD capabilities for administrators.
/// Includes strong exception handling to prevent server crashes.
/// </summary>
public class ResourcesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ResourcesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Resources
    // Open to all users (Guests, Students, Admins)
    public async Task<IActionResult> Index(string? searchString, int? categoryId, string? resourceType, bool? featuredOnly)
    {
        var query = _context.StudentResources.Include(r => r.Category).AsQueryable();

        // 1. Text Search Filter (Title, Description, Author)
        if (!string.IsNullOrEmpty(searchString))
        {
            string searchLower = searchString.ToLower();
            query = query.Where(r => r.Title.ToLower().Contains(searchLower) 
                                  || r.Description.ToLower().Contains(searchLower) 
                                  || r.Author.ToLower().Contains(searchLower));
        }

        // 2. Category Filter
        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(r => r.CategoryId == categoryId.Value);
        }

        // 3. Resource Type Filter
        if (!string.IsNullOrEmpty(resourceType))
        {
            query = query.Where(r => r.ResourceType == resourceType);
        }

        // 4. Featured Only Filter
        if (featuredOnly == true)
        {
            query = query.Where(r => r.IsFeatured);
        }

        var resources = await query.OrderByDescending(r => r.DateUploaded).ToListAsync();

        // Populate dropdown data for search and filter controls
        ViewBag.Categories = await _context.ResourceCategories.ToListAsync();
        ViewBag.ResourceTypes = new List<string> { "Notes", "Tutorial", "Video", "Website Link", "Template", "Checklist" };
        ViewBag.SearchString = searchString;
        ViewBag.SelectedCategory = categoryId;
        ViewBag.SelectedType = resourceType;
        ViewBag.FeaturedOnly = featuredOnly;

        return View(resources);
    }

    // GET: Resources/Details/5
    // Open to all users
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var resource = await _context.StudentResources
            .Include(r => r.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (resource == null)
        {
            return NotFound();
        }

        // Check if current user has saved this resource (to toggle Saved resource button)
        ViewBag.IsSaved = false;
        if (User.Identity?.IsAuthenticated == true)
        {
            var userEmail = User.Identity.Name;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user != null)
            {
                ViewBag.IsSaved = await _context.SavedResources.AnyAsync(sr => sr.UserId == user.Id && sr.ResourceId == resource.Id);
            }
        }

        return View(resource);
    }

    // GET: Resources/Create
    // Accessible only by Admin
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.CategoryId = new SelectList(await _context.ResourceCategories.ToListAsync(), "Id", "Name");
        ViewBag.ResourceTypes = new SelectList(new List<string> { "Notes", "Tutorial", "Video", "Website Link", "Template", "Checklist" });
        return View();
    }

    // POST: Resources/Create
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentResource resource)
    {
        if (ModelState.IsValid)
        {
            try
            {
                resource.DateUploaded = DateTime.UtcNow;
                _context.Add(resource);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Resource '{resource.Title}' has been added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An unexpected error occurred while saving: {ex.Message}");
            }
        }

        ViewBag.CategoryId = new SelectList(await _context.ResourceCategories.ToListAsync(), "Id", "Name", resource.CategoryId);
        ViewBag.ResourceTypes = new SelectList(new List<string> { "Notes", "Tutorial", "Video", "Website Link", "Template", "Checklist" }, resource.ResourceType);
        return View(resource);
    }

    // GET: Resources/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var resource = await _context.StudentResources.FindAsync(id);
        if (resource == null)
        {
            return NotFound();
        }

        ViewBag.CategoryId = new SelectList(await _context.ResourceCategories.ToListAsync(), "Id", "Name", resource.CategoryId);
        ViewBag.ResourceTypes = new SelectList(new List<string> { "Notes", "Tutorial", "Video", "Website Link", "Template", "Checklist" }, resource.ResourceType);
        return View(resource);
    }

    // POST: Resources/Edit/5
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentResource resource)
    {
        if (id != resource.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(resource);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Resource '{resource.Title}' was updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResourceExists(resource.Id))
                {
                    return NotFound();
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Concurrency collision detected. Another admin may have edited this concurrently.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An unexpected error occurred: {ex.Message}");
            }
        }

        ViewBag.CategoryId = new SelectList(await _context.ResourceCategories.ToListAsync(), "Id", "Name", resource.CategoryId);
        ViewBag.ResourceTypes = new SelectList(new List<string> { "Notes", "Tutorial", "Video", "Website Link", "Template", "Checklist" }, resource.ResourceType);
        return View(resource);
    }

    // GET: Resources/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var resource = await _context.StudentResources
            .Include(r => r.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (resource == null)
        {
            return NotFound();
        }

        return View(resource);
    }

    // POST: Resources/Delete/5
    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var resource = await _context.StudentResources.FindAsync(id);
            if (resource != null)
            {
                _context.StudentResources.Remove(resource);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "The resource was successfully removed.";
            }
            else
            {
                return NotFound();
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Could not delete resource because it is bookmarked by one or more students. Error detail: {ex.Message}";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool ResourceExists(int id)
    {
        return _context.StudentResources.Any(e => e.Id == id);
    }
}

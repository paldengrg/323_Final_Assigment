using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentResourcePortal.Data;
using StudentResourcePortal.Models;

namespace StudentResourcePortal.Controllers;

/// <summary>
/// Controller for the System Administrator Dashboard.
/// Restricts access strictly to users assigned to the "Admin" role.
/// Compiles platform usage metrics, shows user support requests, and enables category editing.
/// </summary>
[Authorize(Roles = "Admin")]
public class AdminDashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminDashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: AdminDashboard
    public async Task<IActionResult> Index()
    {
        // Gather key portal statistics
        ViewBag.TotalResources = await _context.StudentResources.CountAsync();
        ViewBag.TotalCategories = await _context.ResourceCategories.CountAsync();
        ViewBag.TotalUsers = await _context.Users.CountAsync();
        ViewBag.TotalRequests = await _context.SupportRequests.CountAsync();
        ViewBag.TotalTasks = await _context.StudyTasks.CountAsync();

        // Retrieve feed of recent requests (latest 5)
        ViewBag.LatestRequests = await _context.SupportRequests
            .OrderByDescending(r => r.CreatedAt)
            .Take(5)
            .ToListAsync();

        // Retrieve feed of recently added resources (latest 5)
        ViewBag.LatestResources = await _context.StudentResources
            .Include(r => r.Category)
            .OrderByDescending(r => r.DateUploaded)
            .Take(5)
            .ToListAsync();

        return View();
    }

    // GET: AdminDashboard/ManageCategories
    public async Task<IActionResult> ManageCategories()
    {
        var categories = await _context.ResourceCategories
            .Include(c => c.Resources)
            .OrderBy(c => c.Name)
            .ToListAsync();
        return View(categories);
    }

    // POST: AdminDashboard/AddCategory
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCategory(string categoryName)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
        {
            TempData["ErrorMessage"] = "Category name cannot be empty.";
            return RedirectToAction(nameof(ManageCategories));
        }

        var exists = await _context.ResourceCategories.AnyAsync(c => c.Name.ToLower() == categoryName.Trim().ToLower());
        if (exists)
        {
            TempData["ErrorMessage"] = "This category already exists.";
            return RedirectToAction(nameof(ManageCategories));
        }

        try
        {
            var category = new ResourceCategory { Name = categoryName.Trim() };
            _context.ResourceCategories.Add(category);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Category '{category.Name}' was successfully added.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Failed to save category: {ex.Message}";
        }

        return RedirectToAction(nameof(ManageCategories));
    }

    // GET: AdminDashboard/ViewRequests
    public async Task<IActionResult> ViewRequests()
    {
        var requests = await _context.SupportRequests
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return View(requests);
    }

    // GET: AdminDashboard/RequestDetails/5
    public async Task<IActionResult> RequestDetails(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var request = await _context.SupportRequests.FindAsync(id);
        if (request == null)
        {
            return NotFound();
        }

        return View(request);
    }
}

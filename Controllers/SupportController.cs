using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentResourcePortal.Data;
using StudentResourcePortal.Models;

namespace StudentResourcePortal.Controllers;

/// <summary>
/// Controller for the Wellbeing and Academic Support Request form.
/// Open to both guests and authenticated students.
/// Pre-fills fields if the student is logged in to reduce barriers and cognitive load.
/// </summary>
public class SupportController : Controller
{
    private readonly ApplicationDbContext _context;

    public SupportController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Support/Create
    public async Task<IActionResult> Create()
    {
        var model = new SupportRequest();

        // Pre-fill user data if already authenticated, making the portal highly accessible
        if (User.Identity?.IsAuthenticated == true)
        {
            var userEmail = User.Identity.Name;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user != null)
            {
                model.FullName = user.FullName;
                model.Email = user.Email ?? string.Empty;
                model.StudentId = user.StudentId ?? string.Empty;
            }
        }

        return View(model);
    }

    // POST: Support/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupportRequest request)
    {
        if (ModelState.IsValid)
        {
            try
            {
                request.CreatedAt = DateTime.UtcNow;
                _context.SupportRequests.Add(request);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Your request was received successfully!";
                return RedirectToAction(nameof(Success));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred while saving your request: {ex.Message}");
            }
        }
        return View(request);
    }

    // GET: Support/Success
    public IActionResult Success()
    {
        return View();
    }
}

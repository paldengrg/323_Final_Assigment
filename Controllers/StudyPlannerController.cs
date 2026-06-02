using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentResourcePortal.Data;
using StudentResourcePortal.Models;

namespace StudentResourcePortal.Controllers;

/// <summary>
/// Controller for the academic study planner.
/// Only registered Students can add, edit, or check off study tasks.
/// Enforces resource ownership security so students can only modify their own tasks.
/// </summary>
[Authorize(Roles = "Student")]
public class StudyPlannerController : Controller
{
    private readonly ApplicationDbContext _context;

    public StudyPlannerController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: StudyPlanner
    public async Task<IActionResult> Index()
    {
        var userEmail = User.Identity?.Name;
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

        if (user == null)
        {
            return Challenge();
        }

        var tasks = await _context.StudyTasks
            .Where(t => t.UserId == user.Id)
            .OrderBy(t => t.Status == "Completed" ? 1 : 0) // Pending tasks listed first
            .ThenBy(t => t.DueDate)
            .ToListAsync();

        return View(tasks);
    }

    // GET: StudyPlanner/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: StudyPlanner/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudyTask studyTask)
    {
        var userEmail = User.Identity?.Name;
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

        if (user == null)
        {
            return Challenge();
        }

        studyTask.UserId = user.Id;
        studyTask.Status = "Pending"; // default to Pending status

        ModelState.Remove("UserId"); // Remove system generated field validation error

        if (ModelState.IsValid)
        {
            try
            {
                _context.Add(studyTask);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Task '{studyTask.Title}' successfully added to your planner!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Failed to add task: {ex.Message}");
            }
        }
        return View(studyTask);
    }

    // GET: StudyPlanner/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var userEmail = User.Identity?.Name;
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
        if (user == null) return Challenge();

        // Enforce user ownership of the task being edited
        var studyTask = await _context.StudyTasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == user.Id);
        if (studyTask == null)
        {
            return NotFound();
        }
        return View(studyTask);
    }

    // POST: StudyPlanner/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudyTask studyTask)
    {
        if (id != studyTask.Id)
        {
            return NotFound();
        }

        var userEmail = User.Identity?.Name;
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
        if (user == null) return Challenge();

        // Security check: verify this task exists and belongs to this user before updating
        var existingTask = await _context.StudyTasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id && t.UserId == user.Id);
        if (existingTask == null)
        {
            return NotFound();
        }

        studyTask.UserId = user.Id;
        ModelState.Remove("UserId");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(studyTask);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Task '{studyTask.Title}' updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Failed to update task: {ex.Message}");
            }
        }
        return View(studyTask);
    }

    // POST: StudyPlanner/ToggleComplete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleComplete(int id)
    {
        var userEmail = User.Identity?.Name;
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
        if (user == null) return Challenge();

        var studyTask = await _context.StudyTasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == user.Id);
        if (studyTask == null)
        {
            return NotFound();
        }

        studyTask.Status = studyTask.Status == "Completed" ? "Pending" : "Completed";
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = studyTask.Status == "Completed" 
            ? $"Awesome! You finished: '{studyTask.Title}'" 
            : $"Reverted status for: '{studyTask.Title}'";

        return RedirectToAction(nameof(Index));
    }

    // GET: StudyPlanner/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var userEmail = User.Identity?.Name;
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
        if (user == null) return Challenge();

        var studyTask = await _context.StudyTasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == user.Id);
        if (studyTask == null)
        {
            return NotFound();
        }

        return View(studyTask);
    }

    // POST: StudyPlanner/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userEmail = User.Identity?.Name;
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
        if (user == null) return Challenge();

        var studyTask = await _context.StudyTasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == user.Id);
        if (studyTask != null)
        {
            _context.StudyTasks.Remove(studyTask);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "The task has been deleted.";
        }

        return RedirectToAction(nameof(Index));
    }
}

using LabourHiringSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabourHiringSystem.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Admin/Dashboard
    public async Task<IActionResult> Dashboard()
    {
        ViewBag.TotalUsers = await _context.Users.CountAsync();
        ViewBag.TotalEmployers = await _context.Users.CountAsync(u => u.RoleId == 2);
        ViewBag.TotalLabourers = await _context.Users.CountAsync(u => u.RoleId == 3);
        ViewBag.TotalJobs = await _context.JobPostings.CountAsync();
        ViewBag.OpenJobs = await _context.JobPostings.CountAsync(j => j.Status == "Open");
        ViewBag.TotalApplications = await _context.JobApplications.CountAsync();
        ViewBag.PendingApplications = await _context.JobApplications.CountAsync(a => a.Status == "Pending");

        var recentUsers = await _context.Users
            .Include(u => u.Role)
            .OrderByDescending(u => u.CreatedAt)
            .Take(5)
            .ToListAsync();

        return View(recentUsers);
    }

    // GET: Admin/Users
    public async Task<IActionResult> Users()
    {
        var users = await _context.Users
            .Include(u => u.Role)
            .Include(u => u.LabourProfile)
            .Include(u => u.EmployerProfile)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        return View(users);
    }

    // POST: Admin/DeleteUser/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
        if (user == null) return NotFound();

        if (user.Email.ToLower() == "admin@labour.com")
        {
            TempData["Error"] = "Cannot delete primary System Admin user.";
            return RedirectToAction("Users");
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"User '{user.Name}' deleted successfully.";
        return RedirectToAction("Users");
    }
}

using LabourHiringSystem.Data;
using LabourHiringSystem.Models;
using LabourHiringSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LabourHiringSystem.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        User user = new User
        {
            Name = model.Name,
            Email = model.Email,
            Password = model.Password,
            RoleId = model.RoleId
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        return RedirectToAction("Login");
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = _context.Users.FirstOrDefault(x =>
            x.Email == model.Email &&
            x.Password == model.Password);

        if (user == null)
        {
            ViewBag.Error = "Invalid Credentials";
            return View();
        }

        return RedirectToAction("Index", "Home");
    }
}
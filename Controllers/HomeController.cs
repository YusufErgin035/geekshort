using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using webApp.Models;

namespace webApp.Controllers;

public class HomeController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public IActionResult start()
    {
        if (!_userManager.Users.Any())
            return RedirectToAction("Register", "Account");
        else
            return RedirectToAction("Login", "Account");
    }
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
    [HttpGet]
    public IActionResult Privacy()
    {
        return View();
    }
}

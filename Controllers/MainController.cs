using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webApp.Data;
using webApp.Models;

namespace webApp.Controllers;

public class MainController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;

    public MainController(UserManager<ApplicationUser> userManager, ApplicationDbContext db)
    {
        _userManager = userManager;
        _db = db;
    }
    public async Task<IActionResult> home()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _db.Users
            .Include(u => u.links)
            .FirstOrDefaultAsync(u => u.Id == userId);
        if (user.links.Count != 0)
        {
            var expiredLinks = user.links.Where(l => l.ExpireAt < DateTime.Now).ToList();
            foreach (var l in expiredLinks)
            {
                user.links.Remove(l);
                _db.Links.Remove(l);
            }
            await _db.SaveChangesAsync();
        }
        return View(user);
    }

    [HttpPost]
    public async Task<IActionResult> AddLink(Link link)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _db.Users.Include(u => u.links).FirstOrDefaultAsync(u => u.Id == userId);
        DateTime dateTime;

        if (user.links.Count == 0)
        {
            string uniqueShortlink = UniqueRandomString(user.links.Select(l => l.shortlink).ToList(), 3);
            dateTime = DateTime.Now.AddSeconds(30);
            link.shortlink = uniqueShortlink;
            link.ApplicationUserId = user.Id;
            link.ExpireAt = dateTime;
            user.links.Add(link);
            _db.Links.Add(link);
            await _db.SaveChangesAsync();
        }
        else
        {
            foreach (Link l in user.links)
            {
                if (l.URL == link.URL)
                {
                    ViewData["Message"] = "This URL was in your List";
                    return View("home", user);
                }
            }
            string uniqueShortlink = UniqueRandomString(user.links.Select(l => l.shortlink).ToList(), 3);
            dateTime = DateTime.Now.AddSeconds(30);
            link.shortlink = uniqueShortlink;
            link.ApplicationUserId = user.Id;
            link.ExpireAt = dateTime;
            user.links.Add(link);
            _db.Links.Add(link);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction("home", "Main");
    }

    public static string UniqueRandomString(List<string> existingList, int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        string result;
        if (existingList != null)
        {
            do
            {
                result = new string([.. Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)])]);
            }
            while (existingList.Contains(result));
        }
        else
        {
            result = new string([.. Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)])]);
        }

        return result;
    }
}
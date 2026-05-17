using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webApp.Data;

public class RedirectController : Controller
{
    private readonly ApplicationDbContext _db;
    public RedirectController(ApplicationDbContext db)
    {
        _db = db;
    }
    [HttpGet("/{shortlink}")]
    public async Task<IActionResult> Rdrct(string shortlink)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _db.Users
            .Include(u => u.links)
            .FirstOrDefaultAsync(u => u.Id == userId);

        var link = user?.links.FirstOrDefault(l => l.shortlink == shortlink);
        if (link == null || link.ExpireAt < DateTime.Now)
            return NotFound("Link time is up!");

        string targetUrl = link.URL.StartsWith("http://") || link.URL.StartsWith("https://")
            ? link.URL
            : "https://" + link.URL;

        ViewData["TargetUrl"] = targetUrl;
        return View("index");
    }
}
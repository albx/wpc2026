using System.Diagnostics;
using Conference.Web.Data;
using Conference.Web.Models;
using Conference.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Conference.Web.Controllers;

public class HomeController(ConferenceDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            Tracks = await db.Talks.Select(t => t.Track).Distinct().OrderBy(t => t).ToListAsync(),
            FeaturedTalks = await db.Talks.Include(t => t.Speaker).OrderBy(t => t.Id).Take(3).ToListAsync(),
            TalkCount = await db.Talks.CountAsync(),
            SpeakerCount = await db.Speakers.CountAsync()
        };

        return View(model);
    }

    [HttpGet("info")]
    public IActionResult Info() => View();

    [Route("not-found")]
    public IActionResult PageNotFound() => View("NotFound");

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

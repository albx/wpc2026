using Conference.Web.Data;
using Conference.Web.Infrastructure;
using Conference.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Conference.Web.Controllers;

// Resta solo la lista: dettaglio e feedback sono pagine Blazor, la griglia passa a QuickGrid in 09-quickgrid.
[Route("talks")]
public class TalksController(ConferenceDbContext db) : Controller
{
    private const int PageSize = 5;

    // GET /talks?page=2&sort=track&dir=desc
    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1, string sort = "title", string dir = "asc")
    {
        var query = db.Talks.Include(t => t.Speaker).AsQueryable();
        var descending = dir == "desc";

        query = sort switch
        {
            "track" => descending ? query.OrderByDescending(t => t.Track).ThenBy(t => t.Title) : query.OrderBy(t => t.Track).ThenBy(t => t.Title),
            "level" => descending ? query.OrderByDescending(t => t.Level).ThenBy(t => t.Title) : query.OrderBy(t => t.Level).ThenBy(t => t.Title),
            _ => descending ? query.OrderByDescending(t => t.Title) : query.OrderBy(t => t.Title)
        };

        var totalPages = (int)Math.Ceiling(await db.Talks.CountAsync() / (double)PageSize);
        page = Math.Clamp(page, 1, Math.Max(totalPages, 1));

        var model = new TalkListViewModel
        {
            Talks = await query.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync(),
            MyAgenda = HttpContext.Session.GetMyAgenda().ToHashSet(),
            Page = page,
            TotalPages = totalPages,
            Sort = sort is "track" or "level" ? sort : "title",
            Direction = descending ? "desc" : "asc"
        };

        return View(model);
    }
}

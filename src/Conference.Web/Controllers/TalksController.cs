using Conference.Web.Data;
using Conference.Web.Infrastructure;
using Conference.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Conference.Web.Controllers;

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

    // GET /talks/3
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var talk = await db.Talks
            .Include(t => t.Speaker)
            .Include(t => t.Feedbacks.OrderByDescending(f => f.CreatedAt))
            .FirstOrDefaultAsync(t => t.Id == id);

        if (talk is null)
        {
            return NotFound();
        }

        return View(new TalkDetailsViewModel
        {
            Talk = talk,
            InMyAgenda = HttpContext.Session.GetMyAgenda().Contains(id)
        });
    }

    // GET /talks/3/feedback
    [HttpGet("{id:int}/feedback")]
    public async Task<IActionResult> Feedback(int id)
    {
        var talk = await db.Talks.FindAsync(id);
        if (talk is null)
        {
            return NotFound();
        }

        return View(new FeedbackPageViewModel { Talk = talk });
    }

    // POST /talks/3/feedback
    [HttpPost("{id:int}/feedback")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Feedback(int id, [FromForm(Name = "Input")] FeedbackInputModel input)
    {
        var talk = await db.Talks.FindAsync(id);
        if (talk is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(new FeedbackPageViewModel { Talk = talk, Input = input });
        }

        db.Feedbacks.Add(new Feedback
        {
            TalkId = id,
            Rating = input.Rating!.Value,
            Comment = input.Comment!,
            AuthorName = string.IsNullOrWhiteSpace(input.AuthorName) ? null : input.AuthorName.Trim(),
            CreatedAt = DateTime.Now
        });
        await db.SaveChangesAsync();

        // Post-Redirect-Get: il messaggio sopravvive al redirect grazie a TempData.
        TempData["Flash"] = "Grazie per il tuo feedback!";
        return RedirectToAction(nameof(Details), new { id });
    }
}

using Conference.Web.Data;
using Conference.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Conference.Web.Controllers;

// Agenda provvisoria senza login: vive in Session e si perde dopo 20 minuti di inattività.
[Route("my-agenda")]
public class MyAgendaController(ConferenceDbContext db) : Controller
{
    // GET /my-agenda
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var ids = HttpContext.Session.GetMyAgenda();
        var talks = await db.Talks
            .Include(t => t.Speaker)
            .Where(t => ids.Contains(t.Id))
            .OrderBy(t => t.Title)
            .ToListAsync();

        return View(talks);
    }

    // POST /my-agenda/add
    [HttpPost("add")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int talkId, string? returnUrl)
    {
        var talk = await db.Talks.FindAsync(talkId);
        if (talk is null)
        {
            return NotFound();
        }

        var ids = HttpContext.Session.GetMyAgenda();
        if (!ids.Contains(talkId))
        {
            ids.Add(talkId);
            HttpContext.Session.SetMyAgenda(ids);
        }

        TempData["Flash"] = $"\"{talk.Title}\" è nella tua agenda.";
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Action(nameof(Index))!);
    }

    // POST /my-agenda/remove
    [HttpPost("remove")]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int talkId)
    {
        var ids = HttpContext.Session.GetMyAgenda();
        if (ids.Remove(talkId))
        {
            HttpContext.Session.SetMyAgenda(ids);
            TempData["Flash"] = "Talk rimosso dalla tua agenda.";
        }

        return RedirectToAction(nameof(Index));
    }
}

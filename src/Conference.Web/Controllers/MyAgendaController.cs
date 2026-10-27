using Conference.Web.Data;
using Conference.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Conference.Web.Controllers;

// La pagina "La mia agenda" è un componente (Components/Pages/MyAgenda.razor). Qui resta solo
// il POST di "★ Aggiungi", perché il pulsante sta anche nella lista dei talk, che è ancora MVC.
[Route("my-agenda")]
public class MyAgendaController(ConferenceDbContext db) : Controller
{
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
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/my-agenda");
    }
}

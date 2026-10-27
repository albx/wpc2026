using Conference.Web.Data;
using Microsoft.AspNetCore.Mvc;

namespace Conference.Web.ViewComponents;

// Riceve lo Speaker già caricato: nessun accesso ai dati, quindi niente N+1 nell'agenda.
public class SpeakerCardViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(Speaker speaker, bool compact = false) =>
        compact ? View("Compact", speaker) : View(speaker);
}

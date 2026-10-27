# Modernizzare un'app MVC con Blazor: cosa cambia in .NET 11
MVC e Razor Pages hanno costruito buona parte delle applicazioni web .NET degli ultimi anni: solidi, maturi, ancora perfettamente validi. Ma quando si desidera l'interattività ricca e la componibilità di Blazor, la strada sembra una sola: riscrivere tutto da zero. Sorge quindi una domanda: è davvero necessario ripartire da un foglio bianco o i due framework sono più vicini di quanto pensiamo?

In questa sessione scopriremo quanto MVC e Blazor siano parenti stretti e come queste affinità rendano la migrazione un percorso graduale e a basso rischio, non un big bang.

Partiremo da un'app reale e la porteremo a Blazor, tappa per tappa: layout, view che diventano componenti, routing, form e validazione. Vedremo come .NET 11 chiuda gli ultimi gap portando il rendering statico server-side alla parità con MVC e capiremo perché conviene farlo davvero.

## App demo

`src/Conference.Web` è il sito pubblico di **Contoso Conf 2026**, una conferenza immaginaria. È un'app ASP.NET Core MVC, il punto di partenza della migrazione a Blazor.

| URL | Cosa mostra | Tappa della migrazione |
| --- | --- | --- |
| `/` | Home con le track e i talk in evidenza | Componente in una view MVC |
| `/talks?page=&sort=&dir=` | Agenda paginata e ordinabile a mano via query string | QuickGrid con stato nell'URL |
| `/talks/{id:int}` | Dettaglio del talk: View Component `SpeakerCard` e partial `_FeedbackItem` | Componenti con `RenderFragment` |
| `/talks/{id:int}/feedback` | Form con DataAnnotations e jQuery Unobtrusive Validation, poi PRG con flash in TempData | `EditForm`, `[SupplyParameterFromTempData]` |
| `/my-agenda` | "La mia agenda", salvata in Session con serializzazione JSON manuale | `[SupplyParameterFromSession]` |
| `/talks/999` | `NotFound()` + pagina 404 con `UseStatusCodePagesWithReExecute` | `NavigationManager.NotFound()` |

Il layout usa `ViewData["Title"]`, la section `Scripts` e un banner `<environment>` per lo sviluppo. I dati vengono da EF Core su SQLite: il database `conference.db` si crea con i dati di seed al primo avvio.

### Avvio

Serve l'SDK .NET 11 RC3, fissato in `global.json`. È già installato nel devcontainer.

```bash
dotnet run --project src/Conference.Web
```

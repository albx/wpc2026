# Cosa hanno in comune MVC e Blazor: Razor, templating, hosting

Testo per la parte del talk che prepara la migrazione. Ogni blocco ha una tesi da slide, un testo da dire, un confronto con il codice di Contoso Conf (`src/Conference.Web`, tag `00-mvc`) e le differenze oneste. Il filo è uno solo: prima di cambiare qualcosa, il pubblico deve vedere quanto è già uguale.

Durata indicativa: 6–8 minuti in tutto, circa 2 per blocco più le transizioni. Si incastra nell'Atto 1 (hosting) e nell'apertura dell'Atto 2 (Razor e templating).

---

## 1. Razor: lo stesso linguaggio, due compilatori di destinazione

**Tesi per la slide:** *Il Razor che scrivete nelle view è lo stesso che scriverete nei componenti.*

### Da dire

Partiamo da una cosa che spesso si dimentica. Razor non è una feature di MVC: è una sintassi, e Blazor la usa così com'è. `@if`, `@foreach`, `@expr`, `@using`, `@inject`: niente di nuovo da imparare.

Anche la toolchain è la stessa. I file `.cshtml` e i file `.razor` li compila lo stesso Razor SDK, dentro lo stesso progetto. Stesso IntelliSense, stessi errori in fase di build, stesso hot reload.

Il file di import cambia nome ma non ruolo. In MVC c'è `_ViewImports.cshtml`, in Blazor `_Imports.razor`. Tutti e due propagano `@using` e altre direttive ai file della cartella e delle sottocartelle.

Quindi, quando sposteremo una view, il markup lo copieremo quasi riga per riga. Cambierà il "contenitore", non il linguaggio.

### Confronto con Contoso Conf

La partial che mostra un feedback, prima e dopo.

`Views/Talks/_FeedbackItem.cshtml` (MVC, oggi):

```cshtml
@model Conference.Web.Data.Feedback

<li class="list-group-item">
    <div class="d-flex justify-content-between">
        <span class="rating">@(new string('★', Model.Rating))@(new string('☆', 5 - Model.Rating))</span>
        <span class="text-muted small">@Model.CreatedAt.ToString("dd/MM/yyyy HH:mm")</span>
    </div>
    <p class="mb-1">@Model.Comment</p>
    <span class="text-muted small">@(Model.AuthorName ?? "Anonimo")</span>
</li>
```

`Components/FeedbackItem.razor` (Blazor, dopo):

```razor
<li class="list-group-item">
    <div class="d-flex justify-content-between">
        <span class="rating">@(new string('★', Feedback.Rating))@(new string('☆', 5 - Feedback.Rating))</span>
        <span class="text-muted small">@Feedback.CreatedAt.ToString("dd/MM/yyyy HH:mm")</span>
    </div>
    <p class="mb-1">@Feedback.Comment</p>
    <span class="text-muted small">@(Feedback.AuthorName ?? "Anonimo")</span>
</li>

@code {
    [Parameter, EditorRequired]
    public Feedback Feedback { get; set; } = default!;
}
```

Il diff è di tre cose: `@model` sparisce, `Model.` diventa `Feedback.`, compare un blocco `@code` con un `[Parameter]`. Il markup è identico.

| Elemento | MVC (`.cshtml`) | Blazor (`.razor`) |
| --- | --- | --- |
| Espressioni, `@if`, `@foreach`, `@switch` | Identiche | Identiche |
| Import condivisi | `_ViewImports.cshtml` | `_Imports.razor` |
| Dependency injection nel markup | `@inject` | `@inject` |
| Membri C# nel file | `@functions { }` | `@code { }` (alias di `@functions`, quello consigliato) |
| Dati in ingresso | `@model T` + `Model` | Proprietà con `[Parameter]` |
| Attributi sulla classe generata | `@attribute [Authorize]` | `@attribute [Authorize]` |
| Encoding HTML delle stringhe | Automatico | Automatico |
| Compilazione | Razor SDK | Razor SDK |

### Dove la somiglianza finisce

- **Cosa genera il compilatore.** Una view diventa una classe `RazorPage<TModel>` con un metodo `ExecuteAsync` che chiama `WriteLiteral` e `Write`: scrive testo in uno stream. Un componente diventa una classe C# parziale, figlia di `ComponentBase`, con un metodo `BuildRenderTree(RenderTreeBuilder)`: costruisce un *render tree*, cioè una rappresentazione in memoria del DOM. In static SSR quel render tree diventa HTML nella risposta; in modalità interattiva viene confrontato con il precedente per aggiornare solo le differenze.
- **Ciclo di vita.** Una view viene eseguita una volta, dall'alto in basso. Un componente ha un ciclo di vita: `SetParametersAsync`, `OnInitialized{Async}`, `OnParametersSet{Async}`, `OnAfterRender{Async}`. In static SSR conta quasi solo `OnInitializedAsync`: `OnAfterRender{Async}` non viene chiamato durante il rendering sul server.
- **Direttive solo da una parte.** Solo `.cshtml`: `@model`, `@section`, i Tag Helper (`@addTagHelper`), i templated Razor delegate (`@<tag>...</tag>`). Solo `.razor`: `@code`, `@layout`, `@rendermode`, `@typeparam`, `@bind`, `@on{EVENT}`, `@key`, `@ref`, `@formname`.
- **Nomi dei file.** Il nome del componente deve iniziare con una maiuscola (`FeedbackItem.razor`, non `_FeedbackItem.razor`). La convenzione `_Partial` di MVC non si porta dietro.

---

## 2. Templating: layout, sezioni, partial diventano componenti

**Tesi per la slide:** *Ogni meccanismo di templating di MVC ha un equivalente in Blazor, e spesso è più semplice.*

### Da dire

In MVC abbiamo tanti strumenti per comporre una pagina. Il layout con `@RenderBody`, le section, le partial, i View Component, i Tag Helper, gli HTML helper. Ognuno con le sue regole e la sua cartella.

Blazor ne ha uno solo: il componente. Il layout è un componente. Una partial è un componente. Un View Component è un componente che si carica i dati da solo. La sezione è un componente che riceve un pezzo di UI da un altro componente.

Questa è la vera novità per chi viene da MVC: la componibilità. Un componente può ricevere markup dal chiamante, con `ChildContent` o con un `RenderFragment`. Le partial non l'hanno mai potuto fare.

Lo vediamo con `SpeakerCard`. In MVC ha due view, `Default` e `Compact`, scelte con un flag. In Blazor è un solo componente con uno slot facoltativo.

### Confronto con Contoso Conf

| In Contoso Conf oggi (MVC) | Diventa in Blazor | Note |
| --- | --- | --- |
| `Views/Shared/_Layout.cshtml` con `@RenderBody()` | `App.razor` (html, head, `<HeadOutlet />`, `<Routes />`) + `MainLayout.razor` con `@inherits LayoutComponentBase` e `@Body` | `Body` è un `RenderFragment` |
| `ViewData["Title"] = "Agenda"` | `<PageTitle>Agenda</PageTitle>` | Il titolo lo dichiara la pagina, non un dizionario |
| `@await RenderSectionAsync("Scripts", required: false)` + `@section Scripts { }` | `<SectionOutlet SectionName="scripts" />` + `<SectionContent SectionName="scripts">` | Per il `<head>` c'è anche `<HeadContent>` |
| Partial `_FeedbackItem` con `@model Feedback` | `<FeedbackItem Feedback="feedback" />` | Parametri tipizzati, controllati in compilazione |
| Partial `_AgendaButton` con `@model (int TalkId, bool InMyAgenda)` | `<AgendaButton TalkId="talk.Id" InMyAgenda="..." />` | Due `[Parameter]` invece di una tupla |
| View Component `SpeakerCard` con `View("Compact")` | `SpeakerCard` con slot `ChildContent` facoltativo | Vedi lo snippet sotto |
| `<partial name="_FlashMessage" />` nel layout | `<FlashMessage />` nel layout | |
| Tag Helper `asp-controller` / `asp-action` / `asp-route-id` | `href="/talks/@talk.Id"` o `<NavLink>` | In Blazor l'URL lo scrivete voi |
| `<environment include="Development">` | `<EnvironmentView>` | .NET 11 |
| `<label asp-for="Input.Rating">` / `Html.DisplayNameFor` | `<DisplayName For="() => Input.Rating" />` | .NET 11 |
| Templated Razor delegate `@<li>@item.Name</li>` | `RenderFragment<T>` + `@typeparam` | Template tipizzati invece di `dynamic` |

**`SpeakerCard`: da due view a un componente.**

MVC, oggi: `ViewComponents/SpeakerCardViewComponent.cs` più `Default.cshtml` e `Compact.cshtml`.

```csharp
public IViewComponentResult Invoke(Speaker speaker, bool compact = false) =>
    compact ? View("Compact", speaker) : View(speaker);
```

```cshtml
@await Component.InvokeAsync("SpeakerCard", new { speaker = talk.Speaker, compact = true })
```

Blazor, dopo: un solo `SpeakerCard.razor`.

```razor
<div class="d-flex align-items-center gap-2">
    <div class="avatar">@Speaker.Initials</div>
    <div class="lh-sm">
        <div>@Speaker.Name</div>
        <div class="text-muted small">@Speaker.Company</div>
        @ChildContent
    </div>
</div>

@code {
    [Parameter, EditorRequired] public Speaker Speaker { get; set; } = default!;
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
```

```razor
@* Nell'agenda *@
<SpeakerCard Speaker="talk.Speaker" />

@* Nel dettaglio *@
<SpeakerCard Speaker="talk.Speaker"><p>@talk.Speaker.Bio</p></SpeakerCard>
```

Da sottolineare: `Component.InvokeAsync("SpeakerCard", new { ... })` è una stringa più un oggetto anonimo, e un errore si scopre a runtime. `<SpeakerCard Speaker="..." />` è controllato dal compilatore.

### Dove la somiglianza finisce

- **I componenti non usano partial e section di MVC.** Una view può ospitare un componente, ma non vale il contrario. Lo dice la documentazione del Component Tag Helper: la logica di una partial va estratta in un componente.
- **Il layout si applica solo alle pagine.** `@layout` funziona solo sui componenti routable, quelli con `@page`. Un componente inserito in una view MVC usa il layout della view.
- **Niente `ViewData` e `ViewBag`.** I dati passano per `[Parameter]`, oppure dall'alto verso il basso con `[CascadingParameter]` e `<CascadingValue>`. È più esplicito, ma va ripensato chi passa cosa a chi.
- **Niente HTML helper e Tag Helper nei `.razor`.** `asp-for`, `asp-validation-for`, `Html.BeginForm` hanno equivalenti a componenti (`InputText`, `ValidationMessage`, `EditForm`). Non c'è però un mapping automatico.
- **`ChildContent` non passa dal Component Tag Helper.** Da una view MVC non si può passare un `RenderFragment` con `param-ChildContent`. Serve un componente "contenitore" da invocare dalla view.
- **Layout e interattività.** Fino a .NET 10, un layout non può avere un render mode interattivo: `@Body` è un `RenderFragment` e non si serializza. La documentazione indica un cambiamento in .NET 11 (da verificare). Per la nostra demo, tutta in static SSR, non è un problema.

---

## 3. Hosting: un solo processo, una sola pipeline

**Tesi per la slide:** *MVC e Blazor sono due modi di produrre HTML dentro la stessa applicazione ASP.NET Core.*

### Da dire

Qui c'è il punto più importante del talk. Blazor non è un'altra applicazione accanto alla vostra. È un altro tipo di endpoint dentro la stessa applicazione.

Stesso `WebApplication`, stesso `Program.cs`, stesso container di dependency injection. La stessa configurazione da `appsettings.json`, lo stesso logging, gli stessi middleware: Session, autorizzazione, status code pages, file statici.

E lo stesso routing. `MapControllerRoute` e `MapRazorComponents` registrano endpoint nella stessa tabella. Una richiesta a `/talks/3` arriva alla pipeline e un solo endpoint la gestisce: oggi un'action, domani un componente.

Infine il modello di esecuzione. Lo static SSR, il default dal .NET 8, è richiesta e risposta. Arriva una GET, il server esegue il componente, esce HTML, la connessione si chiude. Niente WebSocket, niente circuito. È esattamente MVC.

### Confronto con Contoso Conf

`Program.cs` di oggi, con le righe che aggiungeremo nell'Atto 1:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorComponents();                  // + Blazor, static SSR
builder.Services.AddDbContext<ConferenceDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Conference")));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

app.UseStatusCodePagesWithReExecute("/not-found");
app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.UseAntiforgery();                                    // + per i form dei componenti

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapRazorComponents<App>();                           // + le pagine @page

app.Run();
```

Tre righe nuove, nient'altro cambia. Il `ConferenceDbContext` registrato una volta serve a entrambi:

| Cosa | MVC | Blazor |
| --- | --- | --- |
| Registrazione | `AddControllersWithViews()` | `AddRazorComponents()` |
| Endpoint | `MapControllerRoute(...)` / `[Route]` | `MapRazorComponents<App>()` + `@page` |
| Dependency injection | `TalksController(ConferenceDbContext db)` | `@inject ConferenceDbContext Db` |
| Configurazione | `IConfiguration`, `IOptions<T>` | Le stesse |
| Logging | `ILogger<T>` | Lo stesso |
| Session | `HttpContext.Session` | `[SupplyParameterFromSession]` (.NET 11), stessa `UseSession()` |
| `HttpContext` | Proprietà del controller | `[CascadingParameter] HttpContext` in static SSR |
| Autorizzazione | `[Authorize]` sul controller | `@attribute [Authorize]` sul componente |
| File statici | `MapStaticAssets()` + `.WithStaticAssets()` | Gli stessi, più `@Assets["..."]` |
| Deploy | Container o IIS | Lo stesso, finché resta in static SSR |

Tre modi di far entrare un componente, in ordine di coraggio:

1. **Dentro una view esistente**, con il Component Tag Helper: `<component type="typeof(TrackBadge)" render-mode="Static" />`. La view resta MVC.
2. **Restituito da un'action**: `return new RazorComponentResult<TalkDetails>(new { Id = id });`. `RazorComponentResult` è un `IResult` di `Microsoft.AspNetCore.Http.HttpResults`, disponibile dal .NET 8. Il routing resta quello di MVC.
3. **Come pagina routable** con `@page "/talks/{id:int}"`. L'action si può cancellare.

### La pipeline condivisa

```mermaid
flowchart LR
    R[Richiesta HTTP] --> M["Middleware condivisi<br/>StatusCodePages · HttpsRedirection<br/>Routing · Session · Authorization · Antiforgery"]
    M --> E{Endpoint routing}
    E -->|"/talks, /my-agenda (oggi)"| C["Controller MVC<br/>action → View .cshtml"]
    E -->|"@page (domani)"| B["Componente Razor<br/>static SSR"]
    C --> H[HTML nella risposta]
    B --> H
    DI[(DI: ConferenceDbContext,<br/>configurazione, logging)] -.-> C
    DI -.-> B
```

Versione ASCII per la slide, se Mermaid non va:

```
Richiesta ──► Middleware condivisi ──► Endpoint routing ─┬─► Controller + View (.cshtml) ─┐
              (Session, Auth, ...)                       └─► Componente (.razor, SSR) ────┴─► HTML
                           ▲                                   ▲
                           └──────── stessa DI, config, log ───┘
```

### Dove la somiglianza finisce

- **I filtri MVC non si applicano ai componenti.** Action filter, result filter, model binder custom e Areas sono di MVC. Sulle pagine Blazor si usano middleware, policy di autorizzazione o una classe base.
- **Alcune feature del router Blazor non valgono in static SSR.** La pipeline gestisce routing e autorizzazione lato server. Per esempio, il contenuto `<NotAuthorized>` del router non viene mostrato.
- **Route duplicate.** Se un controller e un componente rispondono allo stesso URL, a runtime c'è un'eccezione di ambiguità. Durante la migrazione si cancella l'action nello stesso commit in cui nasce la `@page`.
- **Antiforgery.** I form dei componenti richiedono il middleware `UseAntiforgery()`. In .NET 11 è diventato opzionale grazie al controllo su `Sec-Fetch-Site`, ma senza la chiamata i form Blazor non emettono più il token. Nell'app ibrida lo teniamo.
- **Enhanced navigation e JavaScript.** Blazor intercetta link e form e aggiorna la pagina senza un reload completo. Gli script "classici", come jQuery Validation, possono non riagganciarsi dopo una navigazione: va considerato durante la transizione.
- **L'interattività cambia il deploy.** Con Interactive Server serve un circuito su SignalR: WebSocket e session affinity. Ma è una scelta per componente, non un prerequisito.

---

## Da portare a casa

> 1. Razor è lo stesso: il markup di una view si sposta in un componente quasi riga per riga.
> 2. Layout, partial, section e View Component diventano componenti, e si guadagna la componibilità.
> 3. MVC e Blazor stanno nello stesso `Program.cs` e nella stessa pipeline: si migra una pagina alla volta.

---

## Fonti

Pagine aperte su Microsoft Learn il 27/10/2026:

- [Razor syntax reference for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/razor?view=aspnetcore-10.0): classe generata con `ExecuteAsync`, `WriteLiteral` e `Write`; direttive solo per `.cshtml` o solo per `.razor`; `@code` come alias di `@functions`; Razor SDK; templated Razor delegate.
- [ASP.NET Core Razor components](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/?view=aspnetcore-10.0): classe parziale generata, render tree, `_Imports.razor`, regole sui nomi.
- [ComponentBase.BuildRenderTree](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.components.componentbase.buildrendertree?view=aspnetcore-10.0)
- [ASP.NET Core Razor component lifecycle](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/lifecycle?view=aspnetcore-10.0): metodi del ciclo di vita, `OnAfterRender` non chiamato durante il prerendering.
- [ASP.NET Core Blazor layouts](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/layouts?view=aspnetcore-10.0): `LayoutComponentBase`, `@Body`, `@layout` solo sulle pagine routable, layout e render mode interattivi.
- [ASP.NET Core Blazor sections](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/sections?view=aspnetcore-10.0): `SectionOutlet`, `SectionContent`, `SectionName`, `SectionId`.
- [Component Tag Helper in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/tag-helpers/built-in/component-tag-helper?view=aspnetcore-10.0): valori di `render-mode`, componenti che non usano partial e section, `ChildContent` non supportato come `param-*`.
- [Integrate ASP.NET Core Razor components with MVC or Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/integration?view=aspnetcore-10.0)
- [RazorComponentResult Class](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpresults.razorcomponentresult?view=aspnetcore-10.0): `IResult`, namespace e versioni (.NET 8–11).
- [ASP.NET Core Blazor render modes](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0): static SSR come default, richieste gestite dalla pipeline per routing e autorizzazione, limiti del router in static SSR.
- [ASP.NET Core Blazor fundamentals](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/?view=aspnetcore-10.0): definizioni di static SSR e interactive SSR, tabella dei render mode.

Le note su `UseAntiforgery()` in .NET 11 e su `EnvironmentView` e `DisplayName` vengono da [novita-aspnetcore-9-10-11.md](novita-aspnetcore-9-10-11.md).

Da verificare con l'SDK finale: il cambiamento su layout e render mode interattivi in .NET 11; il comportamento di jQuery Validation con l'enhanced navigation nell'app ibrida.

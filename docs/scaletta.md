## Il messaggio da portare a casa

MVC e Blazor girano nello stesso host, sulla stessa pipeline e con lo stesso Razor: la migrazione è un refactoring a pagine, non una riscrittura. Con .NET 11 il rendering statico server-side (static SSR) di Blazor ha finalmente TempData, Session e validazione client-side: i motivi tecnici per restare su MVC si riducono a pochi casi precisi.

Le tre frasi che il pubblico deve ricordare:

1. **Quando migrare**: quando servono componenti riusabili, interattività "a isole" o un team che oggi duplica UI tra view, partial e JavaScript.
2. **Quando non migrare**: app stabili e in manutenzione, API pure, o team senza motivazione di prodotto. "Funziona e nessuno la tocca" è un ottimo motivo per lasciarla.
3. **Perché è sempre più facile**: dal .NET 8 si convive nello stesso progetto; con .NET 11 lo static SSR copre i pattern di MVC (PRG con TempData, stato utente in Session, validazione unobtrusive, griglie con stato in URL).

Tesi in una riga per la slide di apertura: *non devi scegliere tra MVC e Blazor, devi scegliere l'ordine delle pagine.*

## Scaletta (50 minuti)

Circa il 55% del tempo è codice dal vivo. Lo schema che propongo è *narratore + driver*: chi non ha la tastiera spiega il perché, chi ce l'ha mostra il come, e ci si scambia a ogni atto. Così non c'è mai un relatore fermo a guardare.

| Minuti | Blocco | Teoria / Demo | Narratore | Driver (tastiera) |
| --- | --- | --- | --- | --- |
| 0–4 | Apertura: "chi ha un'app MVC in produzione?" + tesi del talk | Teoria | Fabio | — |
| 4–12 | Atto 1 – Hosting: MVC e Blazor nello stesso processo | 3' teoria + 5' demo | Fabio | Alberto |
| 12–16 | Atto 2a – Layout: `_Layout.cshtml` → `MainLayout.razor` | Demo | Alberto | Fabio |
| 16–21 | Atto 2b – View e partial → componenti | Demo | Alberto | Fabio |
| 21–24 | Atto 2c – Routing: attribute route → `@page`, link e redirect | Demo | Fabio | Alberto |
| 24–30 | Atto 2d – Form e validazione con `EditForm` | Demo | Fabio | Alberto |
| 30–40 | Atto 3 – .NET 11 chiude i gap: TempData, Session, validazione client-side, QuickGrid | 3' tabella + 7' demo | Alberto | Fabio |
| 40–46 | Quando migrare, quando no | Teoria | Fabio + Alberto (botta e risposta) | — |
| 46–50 | Recap in 3 frasi + Q&A | — | Entrambi | — |

La divisione dei ruoli è una proposta: va bene invertirla se Alberto preferisce la parte di hosting. Il vincolo vero è uno solo: ogni demo deve partire da un commit pronto (vedi sezione sull'app demo), così se una tappa sfora si salta al tag successivo senza perdere il filo.

## Atto 1 – Hosting: un solo processo, due modelli di UI

Dal .NET 8 un componente Razor è un endpoint come un'action di un controller: stessa pipeline, stesso routing, stessi middleware. Per questo si parte dall'hosting: se il pubblico capisce che MVC e Blazor stanno nello stesso `Program.cs`, il resto del talk diventa "sposto una pagina alla volta".

**Il punto teorico (3 minuti)**

- *Prima* (.NET 6/7): Blazor dentro MVC voleva dire `_Host.cshtml`, `MapBlazorHub()`, `AddServerSideBlazor()` e un circuito SignalR per ogni utente. Era un ospite scomodo, e da qui nasce il mito "Blazor = WebSocket".
- *Oggi*: `AddRazorComponents()` + `MapRazorComponents<App>()` accanto a `MapControllerRoute()`. La modalità di default è lo **static SSR**: una richiesta HTTP, HTML in uscita, nessun circuito. È esattamente il modello mentale di MVC.
- L'interattività (Server, WebAssembly, Auto) si accende **per componente**, solo dove serve. È un'aggiunta, non un prerequisito.

**Demo (5 minuti)** – partendo dall'app MVC intatta:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorComponents();          // static SSR
    // .AddInteractiveServerComponents();      // solo quando serve

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorComponents<App>();                  // le pagine @page

app.Run();
```

Poi tre modi di far entrare un componente, in ordine di "coraggio":

1. **Componente dentro una view esistente** con il Component Tag Helper: `<component type="typeof(TrackBadge)" render-mode="Static" />`. Zero rischi, la view resta MVC.
2. **Controller che restituisce un componente**: `return new RazorComponentResult<Info>();` sulla pagina statica "Info pratiche". Il routing resta quello di MVC, cambia solo il rendering. Si vede subito un limite istruttivo: `RazorComponentResult` rende solo il componente, senza `App.razor` né layout, quindi la pagina esce senza CSS.
3. **Pagina routable** con `@page "/info"`. L'action si cancella e l'URL resta lo stesso; la pagina passa da `App.razor` e riprende Bootstrap, ma non ha ancora navbar: è il gancio per l'Atto 2a.

**Cosa dire sul deploy** (un minuto, è la domanda che arriva sempre):

- Con il solo static SSR il deploy è identico a MVC: stesso container o stesso IIS, nessun WebSocket, nessuna sticky session.
- Con Interactive Server servono WebSocket e session affinity; .NET 11 aiuta con la pausa del circuito richiesta dal server e la pausa automatica dopo inattività della tab.
- Se usate TempData via cookie in un farm, le chiavi di Data Protection vanno condivise tra i nodi, esattamente come per il cookie di autenticazione.

## Atto 2 – La migrazione tappa per tappa

Il filo narrativo è il **Talk** dell'app Contoso Conf (agenda, dettaglio, form di feedback) che passa da MVC a Blazor senza cambiare URL. A ogni tappa la stessa domanda al pubblico: *quante righe sono cambiate davvero?* La risposta, quasi sempre, è "poche": Razor è lo stesso linguaggio, cambia il contenitore.

**Tappa A – Layout (4')**

- `_Layout.cshtml` diventa `App.razor` (html, head, `<HeadOutlet />`, `<Routes />`) più `MainLayout.razor` con `@Body` al posto di `@RenderBody()`.
- `ViewData["Title"]` diventa `<PageTitle>`; le section diventano `<HeadContent>` o `<SectionOutlet>`/`<SectionContent>`.
- Momento "wow": stesso CSS, stesso Bootstrap. Si naviga tra una pagina MVC e una Blazor e il pubblico non vede differenze. Chiedete in sala quale delle due è Blazor.
- Trappola che si vede davvero: il footer MVC era posizionato con CSS isolato (`_Layout.cshtml.css`), che non vale per `MainLayout.razor`. La regola passa in `site.css`.
- `NavLink` usato via tag helper dentro `_Layout.cshtml` evidenzia la voce attiva anche nelle pagine MVC: un piccolo guadagno immediato.
- Trappola da mostrare: durante la transizione i layout sono due. Estraete la navbar in un componente e usatelo anche dentro `_Layout.cshtml` con il tag helper: una sola fonte di verità.

**Tappa B – View e partial diventano componenti (5')**

- `@model TalkDetailsViewModel` diventa una proprietà del componente; il caricamento dati passa dall'action a `OnInitializedAsync` con il `DbContext` iniettato (`@inject ConferenceDbContext Db`).
- Il View Component `SpeakerCard` (due view, `Default` e `Compact`) e la partial `_FeedbackItem` diventano componenti con `[Parameter]`. Qui si vede il primo guadagno reale: la variante compatta sparisce grazie a uno slot `ChildContent` facoltativo, una componibilità che partial e View Component non hanno mai avuto.
- Il markup si copia quasi riga per riga: `@foreach`, `@if`, `@Model.Talk.X` diventa `@talk.X`.

**Tappa C – Routing (3')**

- `[Route("talks")]` + `[HttpGet("{id:int}")]` diventano `@page "/talks/{id:int}"`, con gli stessi vincoli.
- Si cancella l'action del controller e lo stesso URL viene servito dal componente: bookmark, link esterni e SEO non se ne accorgono. Attenzione alle route duplicate tra controller e componente.
- `asp-action` diventa un normale `href`; `RedirectToAction` diventa `NavigationManager.NavigateTo`; `return NotFound()` diventa `NavigationManager.NotFound()` (dal .NET 10).
- Trappola che si vede davvero: le view e i controller MVC che restano puntano ancora all'action cancellata. `asp-action="Details"` e `RedirectToAction(nameof(Details))` non danno errori in build. A runtime il primo genera un `href` vuoto e il secondo un'eccezione. Vanno trasformati in URL scritti a mano.
- Un solo 404 per tutta l'app: `NotFound.razor` è la `NotFoundPage` del Router ed è anche la destinazione di `UseStatusCodePagesWithReExecute("/not-found")`, quindi la mostrano anche i `NotFound()` dei controller rimasti.
- Trappola: dopo il PRG il flash lo scrive ancora un controller MVC, ma il redirect atterra su una pagina Blazor che il TempData di MVC non lo legge. In `04-routing` un ponte (`FlashMessage.razor`) lo legge con `ITempDataDictionaryFactory` e chiama `Save()` a mano, perché il filtro di MVC che lo fa di solito qui non c'è. `06-tempdata` lo sostituisce con `[SupplyParameterFromTempData]`.

**Tappa D – Form e validazione (6')**

- Il ViewModel con `[Required]`, `[StringLength]`, `[Display]` **si riusa identico**: è il momento più convincente della demo.
- `<form asp-action>` + `asp-for` + `asp-validation-for` diventano `<EditForm FormName="feedback">`, `InputSelect`/`InputTextArea`/`InputText` con `@bind-Value`, `<ValidationMessage>`. Il binding del POST passa da `[FromForm]` a `[SupplyParameterFromForm]`.
- Dettaglio che rassicura: i campi si chiamano ancora `Input.Rating`, `Input.Comment`, `Input.AuthorName`, come con `asp-for`. Il controller MVC li leggeva con `[FromForm(Name = "Input")]`. GET e POST li gestisce lo stesso componente, e `NavigateTo` dopo il salvataggio diventa un 302 come `RedirectToAction`, a patto di avere `<BlazorDisableThrowNavigationException>` nel `.csproj`.
- Trappola che si vede davvero: Bootstrap colora i campi con `is-invalid`, Blazor li marca con `invalid`. Basta un `FieldCssClassProvider` di tre righe impostato sull'`EditContext`. I messaggi di `<ValidationMessage>` hanno classe `validation-message`: una regola in `site.css` li rende uguali a quelli di MVC.
- L'antiforgery è automatico. In .NET 11 `app.UseAntiforgery()` è opzionale grazie al CSRF basato su `Sec-Fetch-Site`, ma senza quella chiamata i form Blazor non emettono più il token: nell'app ibrida lo teniamo.
- Chiudete con un cliffhanger: dopo l'invio si fa redirect al dettaglio del talk. E il messaggio "Grazie per il tuo feedback!" che in MVC era una riga di TempData? Fino al .NET 10 qui serviva un workaround. Si passa all'Atto 3.

**Tabella di conversione (da mettere in slide o in un handout)**

| In MVC / Razor Pages | In Blazor (static SSR) | Da quando |
| --- | --- | --- |
| `_Layout.cshtml`, `@RenderBody()` | `MainLayout.razor`, `@Body` | .NET 8 |
| `ViewData["Title"]`, `@RenderSection` | `<PageTitle>`, `<HeadContent>`, `<SectionOutlet>` | .NET 8 |
| Partial view, View Component | Componente con `[Parameter]` | sempre |
| `[Route]`, route convenzionali | `@page` con vincoli | sempre |
| `[FromForm]`, `[FromQuery]` | `[SupplyParameterFromForm]`, `[SupplyParameterFromQuery]` | .NET 8 |
| `HttpContext` nell'action | `[CascadingParameter] HttpContext` | .NET 8 |
| `return NotFound()` | `NavigationManager.NotFound()` | .NET 10 |
| `TempData["Msg"]` | `[SupplyParameterFromTempData]` o `ITempData` a cascata | .NET 11 |
| `HttpContext.Session` | `[SupplyParameterFromSession]` | .NET 11 |
| jQuery Unobtrusive Validation | Validazione client-side nativa in static SSR | .NET 11 |
| `<environment>` tag helper | `<EnvironmentView>` | .NET 11 |
| `@Html.DisplayNameFor` | `<DisplayName For="..." />` | .NET 11 |
| Response/Output caching di una partial | `<CacheView>` su un sotto-albero | .NET 11 |

## Atto 3 – Cosa chiude .NET 11

.NET 11 porta nello static SSR i due store di stato che MVC usa da oltre dieci anni, TempData e Session, più la validazione nel browser senza round-trip. RC1 ha già la licenza go-live e la GA è prevista a .NET Conf di novembre: al momento del talk sarà una release STS appena uscita o imminente. Ricontrollate nomi delle API e default sull'SDK finale.

**Demo 1 – Post-Redirect-Get con TempData (2')**

Chiude il cliffhanger dell'Atto 2. Nessuna registrazione extra: TempData arriva con `AddRazorComponents()`, salvato in un cookie cifrato con Data Protection (`.AspNetCore.Components.TempData`).

Chi scrive è la pagina del form (`TalkFeedback.razor`):

```
[SupplyParameterFromTempData]
public string? Flash { get; set; }

private async Task SaveAsync()
{
    // ... salvataggio
    Flash = "Grazie per il tuo feedback!";   // era TempData["Flash"] = ...
    Navigation.NavigateTo($"/talks/{Id}");
}
```

Chi legge è un componente nel layout (`FlashMessage.razor`), con `ITempData` a cascata:

```
[CascadingParameter]
public ITempData? TempData { get; set; }

protected override void OnInitialized()
{
    notice = TempData?.Get("Flash") as string;   // Get, Peek, Keep: come in MVC
}
```

Perché il lettore non usa l'attributo: `[SupplyParameterFromTempData]` riscrive in TempData il valore della proprietà a fine richiesta. Il layout viene renderizzato anche durante il POST, quindi un `FlashMessage` con l'attributo riscriverebbe `null` sopra il messaggio appena scritto dalla pagina, e il flash sparirebbe senza errori. Inoltre due componenti non possono legarsi alla stessa chiave: la seconda sottoscrizione lancia `InvalidOperationException`. Regola pratica: l'attributo per chi scrive (o per una pagina che legge e scrive la sua chiave), `ITempData` per chi legge in un componente condiviso.

**Demo 2 – "La mia agenda" in Session (2')**

```csharp
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddRazorComponents();
// ...
app.UseSession();   // prima di MapRazorComponents
```

```
[SupplyParameterFromSession(Name = "my_agenda")]
public List<int>? MyAgendaIds { get; set; }

private Task RemoveAsync(int talkId)
{
    MyAgendaIds?.Remove(talkId);          // a fine richiesta torna in Session da solo
    TempData["Flash"] = "Talk rimosso dalla tua agenda.";
    Navigation.NavigateTo("/my-agenda");
    return Task.CompletedTask;
}
```

Il "prima/dopo": in MVC `MyAgendaSession` serializza a mano la lista di id in JSON; nella pagina sparisce. Differenza da sottolineare: TempData si cancella dopo la lettura, Session no; resta fino al timeout di inattività (20 minuti di default). Con un form "Rimuovi" per riga serve un `@formname` univoco per riga (`remove-{id}`): è così che il POST arriva al gestore giusto.

La trappola vera, verificata su RC3: la Session è la stessa, il formato no. Blazor salva una busta `{"type":"System.Collections.Generic.List`1[System.Int32]","value":[3,5]}`, MVC aveva scritto `[3,5]`. Blazor non riesce a deserializzare (solo un warning nel log), la proprietà resta `null` e a fine richiesta il `null` finisce in Session: l'agenda sparisce. Finché un controller scrive la stessa chiave (in `07-session` il POST di "★ Aggiungi", perché la lista dei talk è ancora MVC), l'helper MVC deve usare la busta di Blazor.

**Demo 3 – Validazione client-side senza jQuery (2')**

Si tolgono `jquery.validate` e `jquery.validate.unobtrusive` dal layout. Il form Blazor in static SSR mostra gli errori senza round-trip: lo si dimostra con la tab Network aperta. È attiva di default su ogni form statico con `DataAnnotationsValidator`, sia enhanced sia no.

Si accende con una riga: `<script src="@Assets["_framework/blazor.web.js"]"></script>` in `App.razor`. Le regole arrivano già nell'HTML del server (`data-val-*`, gli stessi attributi di MVC); il JS di Blazor le applica al blur e al submit.

Due cose che si vedono solo dal vivo (verificate su RC3):

- Il JS applica le classi di Blazor (`invalid`, `validation-message`) e ignora il `FieldCssClassProvider`. Il bordo rosso di Bootstrap si ottiene con una regola in `site.css` su `.form-control.invalid`, che vale sia per gli errori del server sia per quelli del browser. Così il provider di `05-forms` diventa superfluo e si cancella.
- `blazor.web.js` porta con sé l'enhanced navigation. Un link da una pagina Blazor a una pagina MVC (la lista dei talk) prima tenta un fetch, poi scrive in console "Enhanced navigation failed … Falling back to full page load" e ricarica la pagina. Funziona, ma costa una richiesta in più: durante la transizione si può mettere `data-enhance-nav="false"` sui link verso le pagine MVC.

**Demo 4 – opzionale, se avanza tempo: QuickGrid con stato nell'URL (1')**

In .NET 11 paginazione e ordinamento di `QuickGrid` finiscono in query string (`?page=2&sort=Titolo&direction=asc`) e funzionano in static SSR senza interattività. È il sostituto diretto della classica tabella MVC paginata a mano: `TalksController.Index`, `TalkListViewModel` con `NextDirection`/`SortIndicator` e il pager della view spariscono, al loro posto tre `GridSort` e un `<Paginator>`.

Con `09-quickgrid` non resta nessun controller per le pagine (solo `HomeController.Error`), e anche "★ Aggiungi" diventa un form gestito dalla pagina. Tre cose viste dal vivo su RC3:

- Il valore di `sort` è il `Title` della colonna (`Titolo`, `Track`, `Livello`), non più `title`/`track`/`level`: il path resta uguale, la query string cambia. I nomi dei parametri si cambiano con `QueryParameterNameOptions`, i valori no.
- QuickGrid porta CSS isolato (frecce di ordinamento, paginatore): senza `<link href="@Assets["Conference.Web.styles.css"]">` in `App.razor` la griglia esce senza stile. Noi l'avevamo tolto in `02-layout` perché il bundle era vuoto.
- Un form con `@formname` dentro una riga della griglia (un "★ Aggiungi" per riga) manda in errore il renderer ("The renderer does not have a component with ID …") su ogni pagina diversa dalla prima, perché la griglia ri-renderizza le righe. Soluzione: un solo form attorno alla griglia, un `<button name="AgendaTalkId" value="@id">` per riga, e l'id letto con `[SupplyParameterFromForm(FormName = "agenda-add")]`.

`Paginator` permette di tradurre il riepilogo (`SummaryTemplate`), ma non "Page 2 of 3".

**Limiti da dire ad alta voce** (la credibilità del talk dipende da questo):

- TempData e Session funzionano **solo in static SSR**. In un componente Interactive Server o WebAssembly la proprietà resta al valore di default.
- I tipi ammessi sono una lista chiusa (primitivi, `Guid`, `DateTime`, enum, collezioni e dizionari di questi). Una classe custom non passa: si salvano i singoli campi.
- Il cookie di TempData ha il limite di circa 4 KB; oltre si passa al provider basato su Session, che richiede session affinity. Lo stesso vale per pagine con streaming rendering.
- Restano differenze strutturali: niente action filter MVC sulle pagine Blazor (si usano middleware, policy di autorizzazione o una classe base), niente model binder custom, niente Areas.

Una slide di contesto su cosa è arrivato prima rende chiaro il trend: .NET 8 static SSR e form, .NET 9 `MapStaticAssets` e render mode per pagina, .NET 10 `NotFound()` e `[PersistentState]`, .NET 11 TempData, Session, validazione client-side, QuickGrid in URL, `EnvironmentView`, `DisplayName`, `CacheView`, validazione asincrona.

## Quando migrare, quando no

La decisione dipende da due domande: quanta UI riusabile o interattiva vi serve, e quanto l'app continuerà a evolvere. Se entrambe le risposte sono "poco", restate su MVC e ditelo dal palco senza imbarazzo: è la frase che rende credibile tutto il resto.

| Segnale nella vostra app | Scelta | Perché |
| --- | --- | --- |
| Stabile, in manutenzione, nessuna feature in roadmap | Resta su MVC | MVC è supportato e maturo; migrare costa senza restituire valore |
| API pure, nessuna UI server-side | Nessuna migrazione | Blazor non c'entra; Minimal API o controller restano la scelta giusta |
| Molte partial e View Component duplicati, jQuery sparso per l'interattività | Migra progressivamente | La componibilità è il guadagno principale; il JavaScript sparso diventa C# |
| Serve interattività solo in alcune schermate (dashboard, editor, griglie) | Isole Blazor dentro MVC | Componenti interattivi nelle view esistenti, nessun big bang |
| Nuove sezioni in arrivo, team già su Blazor altrove | Nuove pagine in Blazor, vecchie in MVC | Stesso host, stesso layout; il vecchio si sposta quando lo si tocca |
| Uso pesante di action filter custom, model binder, Areas, view engine personalizzati | Valuta con calma | Sono i punti in cui il porting non è uno a uno |
| Team senza esperienza Blazor e scadenze strette | Rimanda | Il rischio vero è il ciclo di vita dei componenti, non la sintassi |

Tre argomenti per il "perché ora":

- **Il costo d'ingresso è crollato**: con lo static SSR il modello mentale è quello di MVC (una richiesta, una risposta). Nessun circuito obbligatorio, nessun WebSocket in produzione.
- **I gap sono chiusi**: con .NET 11 TempData, Session e validazione client-side non sono più motivi per restare.
- **Si investe dove va il framework**: le novità su UI server-side (QuickGrid, componenti AI, `CacheView`) arrivano su Blazor. MVC resta supportato, ma la direzione è chiara. Dite anche che .NET 8 e 9 escono dal supporto a novembre 2026: chi deve aggiornare comunque può approfittarne.

Idea per la slide: una matrice 2×2 con "bisogno di UI ricca e riusabile" su un asse e "evoluzione prevista dell'app" sull'altro, con i quattro esiti qui sotto.

[embed: node/ae09b6b4-5625]

Il quadrante evidenziato è il caso del talk: l'app demo parte in basso a sinistra e, con l'arrivo di nuove esigenze, si sposta in alto a destra una pagina alla volta.

## App demo e preparazione dell'hands-on

Serve un'app piccola ma "vera", costruita apposta perché ogni novità di .NET 11 abbia un equivalente MVC da sostituire sul palco. Dominio scelto: **gestione conferenze** (vedi [proposals.md](proposals.md)). L'app è `src/Conference.Web`, il sito pubblico di "Contoso Conf 2026", con EF Core su SQLite, Bootstrap, jQuery Validation, un messaggio flash in TempData dopo il feedback e "La mia agenda" in Session.

**Pagine dell'app di partenza (tutta MVC)**

- `/`: home con i badge delle track scritti a mano (diventeranno il componente `TrackBadge`).
- `/talks`: agenda paginata e ordinabile a mano via query string (diventerà QuickGrid).
- `/talks/{id:int}`: dettaglio con il View Component `SpeakerCard` e la partial `_FeedbackItem` (diventeranno componenti).
- `/talks/{id:int}/feedback`: form con DataAnnotations e validazione unobtrusive, poi PRG con flash in TempData (diventerà `EditForm` + `[SupplyParameterFromTempData]`).
- `/my-agenda`: "La mia agenda" in Session con serializzazione JSON manuale (diventerà `[SupplyParameterFromSession]`).
- `/talks/999`: `NotFound()` con pagina 404 (diventerà `NavigationManager.NotFound()`).
- Un `<environment>` nel layout per il banner di sviluppo (diventerà `<EnvironmentView>`).

**Un tag Git per ogni tappa**, così se una demo sfora si fa checkout del tag successivo e si riparte:

| Tag | Stato del codice | Tappa del talk |
| --- | --- | --- |
| `00-mvc` | App MVC originale (tag già creato) | Apertura |
| `01-hosting` | `AddRazorComponents`, `TrackBadge` nella Home MVC, `/info` come prima pagina `@page` (il commit precedente la serve con `RazorComponentResult`) | Atto 1 |
| `02-layout` | `MainLayout.razor` con `<EnvironmentView>` e `<SectionOutlet>`, `<BasePath />` e `@Assets[...]` in `App.razor`, navbar estratta in `NavBar.razor` e usata anche da `_Layout.cshtml` | Atto 2a |
| `03-components` | `SpeakerCard` (un componente con `ChildContent` al posto del View Component con due view), `FeedbackItem`, `AgendaButton`; il corpo del dettaglio diventa `TalkDetails.razor`, ancora ospitato da `Details.cshtml` | Atto 2b |
| `04-routing` | Stessi URL, ora serviti da componenti: `/` (`Home.razor`) e `/talks/{id:int}` (`TalkDetails.razor` con `@page`, dati in `OnInitializedAsync`); `HomeController.Index` e `TalksController.Details` cancellati; 404 unico con `NavigationManager.NotFound()` e `NotFoundPage` del Router, raggiunto anche dai `NotFound()` di MVC via `UseStatusCodePagesWithReExecute`; `FlashMessage.razor` legge a mano il TempData di MVC (ponte fino a `06-tempdata`) | Atto 2c |
| `05-forms` | `/talks/{id:int}/feedback` diventa `TalkFeedback.razor`: `EditForm` con `FormName`, `[SupplyParameterFromForm]` sullo stesso `FeedbackInputModel`, `InputSelect`/`InputTextArea`/`InputText`, `<DisplayName>` nelle label, `FieldCssClassProvider` per le classi di Bootstrap, `NavigateTo` dopo il salvataggio con `BlazorDisableThrowNavigationException`; le action `Feedback` di MVC cancellate; il flash passa ancora dal TempData di MVC | Atto 2d |
| `06-tempdata` | Flash con TempData di Blazor: `TalkFeedback.razor` scrive con `[SupplyParameterFromTempData]`, `FlashMessage.razor` nel layout legge con `ITempData.Get`; il layout legge anche il TempData di MVC, perché `MyAgendaController` lo scrive ancora (due store separati) | Atto 3 |
| `07-session` | `/my-agenda` diventa `MyAgenda.razor` con `[SupplyParameterFromSession]` e un form "Rimuovi" per riga (`@formname="remove-{id}"`); `MyAgendaController` tiene solo il POST di "★ Aggiungi", e `MyAgendaSession` scrive nella busta JSON di Blazor per condividere la chiave | Atto 3 |
| `08-client-validation` | `blazor.web.js` in `App.razor` accende la validazione client-side nativa; jQuery, jQuery Validation e `_ValidationScriptsPartial` cancellati; lo stile di errore passa da `FieldCssClassProvider` a una regola su `.invalid` in `site.css`, perché il JS usa le classi di Blazor | Atto 3 |
| `09-quickgrid` | `/talks` diventa `Talks.razor` con `QuickGrid` (EF Core adapter), `GridSort` per colonna e `Paginator`, stato in URL; "★ Aggiungi" è un form unico attorno alla griglia gestito dalla pagina con `[SupplyParameterFromSession]`; cancellati `TalksController`, `MyAgendaController`, `MyAgendaSession`, le view MVC rimaste e il ponte sul TempData di MVC; `Conference.Web.styles.css` torna in `App.razor` | Atto 3 (opzionale) |

**Checklist tecnica per il giorno del talk**

- SDK .NET 11 fissato con `global.json` e cache NuGet calda: il Wi-Fi delle conferenze è nemico.
- Snippet pronti nell'IDE per i blocchi lunghi (Program.cs, `App.razor`); dal vivo si scrivono solo le righe che cambiano.
- Font dell'editor a 20pt o più, tema chiaro, notifiche disattivate.
- Una sola macchina, scambio di tastiera tra Fabio e Alberto: evita il cambio di proiettore.
- Piano B: registrazione video di ogni demo da 30–60 secondi, pronta in una cartella.
- Prova generale cronometrata almeno due volte; l'Atto 2 è quello che sfora.

**Hands-on anche per il pubblico**: repository pubblico con un README che ripercorre i tag passo per passo, e un QR code nell'ultima slide. Chi vuole rifà la migrazione a casa nello stesso ordine del talk.

## Domande attese e trappole sul palco

**Domande che arriveranno quasi certamente**

- *"Blazor non vuol dire SignalR sempre aperto?"* – No: lo static SSR è HTTP puro. Il circuito esiste solo se accendete Interactive Server su un componente.
- *"E la SEO?"* – Lo static SSR produce HTML completo lato server, come MVC.
- *"Posso usare TempData in un componente interattivo?"* – No, solo in static SSR. Per lo stato interattivo ci sono `[PersistentState]`, il circuito o il browser.
- *"Le performance?"* – Per lo static SSR il profilo è paragonabile a MVC; non citate numeri se non li avete misurati sull'app demo.
- *"E Razor Pages?"* – Stesso discorso di MVC: `@page` esiste già, il passaggio è ancora più diretto (PageModel → `@code`).
- *"Conviene aspettare .NET 12?"* – La convivenza funziona dal .NET 8; si può iniziare oggi con le pagine nuove.

**Trappole da evitare dal vivo**

- `UseSession()` dopo `MapRazorComponents`: la Session non arriva e la demo fallisce in silenzio.
- Route duplicate tra un controller e una pagina `@page` durante la transizione: eccezione di ambiguità a runtime.
- Classi custom in Session o TempData: non sono supportate, salvate i singoli campi.
- Session tra MVC e Blazor: stesso middleware e stessi valori, ma Blazor scrive una busta `{ type, value }`. Un valore scritto da MVC in un altro formato non si deserializza e Blazor lo sovrascrive con `null` a fine richiesta (verificato su RC3).
- TempData tra MVC e Blazor durante la transizione: **sono due store separati** (verificato su RC3). MVC usa il cookie `.AspNetCore.Mvc.CookieTempDataProvider`, Blazor `.AspNetCore.Components.TempData`. Un flash scritto da un controller non arriva a una pagina Blazor e viceversa: compare in ritardo, alla prima pagina dell'altro mondo. In `06-tempdata` il layout Blazor legge anche il TempData di MVC con `ITempDataDictionaryFactory`, finché `MyAgendaController` non diventa una pagina in `07-session`.
- `[SupplyParameterFromTempData]` in un componente del layout: riscrive la proprietà a fine richiesta e cancella il flash appena scritto da una pagina durante il POST. Nel layout si legge con `ITempData.Get`.
- Classi CSS della validazione: Blazor usa `invalid`/`valid`, MVC `input-validation-error`, Bootstrap `is-invalid`. In `05-forms` lo risolve un `FieldCssClassProvider`.
- Feature uscite in preview e rinominate: la prima preview parlava di `EnvironmentBoundary`, la documentazione attuale di `EnvironmentView`. Verificate tutto sull'SDK con cui presentate.

## Fonti

- What's new in ASP.NET Core in .NET 11 – Microsoft Learn (TempData, Session, validazione client-side, QuickGrid, EnvironmentView, DisplayName, CacheView, antiforgery)
- Integrate Razor components with MVC or Razor Pages – Microsoft Learn
- State Without a Circuit: TempData and Session in Blazor .NET 11 Static SSR – ABP.IO (limiti, tipi supportati, esempi PRG e wizard)
- Blazor SSR Finally Gets TempData in .NET 11 – Start Debugging
- .NET 11 RC1 Gets Go-Live Support – Visual Studio Magazine
- What .NET 11 means for ASP.NET Core and Blazor – Iron Software (GA a novembre 2026, fine supporto .NET 8 e 9)
- ASP.NET Core 11 Preview 1 – InfoQ
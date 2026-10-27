# Novità di ASP.NET Core 9, 10 e 11 per la migrazione da MVC a Blazor

Questo documento raccoglie le novità delle ultime tre release di ASP.NET Core che servono al talk. Ogni novità è collegata alla tappa del talk e alla fonte su Microsoft Learn. Le sezioni sono in ordine dalla più recente: .NET 11, poi .NET 10, poi .NET 9.

## Il trend in una tabella (per la slide)

| Release | Supporto | Cosa porta al confronto con MVC | Gap che restano aperti |
| --- | --- | --- | --- |
| .NET 9 | STS (fine supporto: novembre 2026, da verificare) | `MapStaticAssets()` per MVC e Blazor; render mode per pagina con `[ExcludeFromInteractiveRouting]`; `RendererInfo` / `AssignedRenderMode`; riconnessione migliorata | `<NotFound>` del Router non funziona in static SSR; niente TempData né Session; validazione solo al POST |
| .NET 10 | LTS (fino al 14/11/2028) | `NavigationManager.NotFound()` + `Router.NotFoundPage`, con un 404 vero; `NavigateTo` senza eccezione in static SSR (`BlazorDisableThrowNavigationException`); `AddValidation()` per oggetti annidati; `[PersistentState]` e persistenza del circuito; `ReconnectModal` | Validazione client-side in static SSR; TempData e Session in Blazor |
| .NET 11 | STS (GA prevista a novembre 2026) | Validazione client-side nativa al posto di jQuery Unobtrusive; `[SupplyParameterFromTempData]`, `ITempData`, `[SupplyParameterFromSession]`; QuickGrid con stato nell'URL; `EnvironmentView`, `CacheView`, `DisplayName`; validazione asincrona; CSRF automatico | Niente action filter, model binder custom o Areas sulle pagine Blazor; TempData e Session solo in static SSR |

In una riga: .NET 9 sistema gli asset e la convivenza dei render mode, .NET 10 sistema routing e redirect, .NET 11 porta in static SSR lo stato e la validazione di MVC.

## Da verificare prima del talk

- **TempData condiviso tra MVC e Blazor**: verificato su RC3 il 27/10/2026, **non è condiviso**. MVC scrive `.AspNetCore.Mvc.CookieTempDataProvider`, Blazor `.AspNetCore.Components.TempData`; un flash scritto da un controller non arriva a un componente e viceversa. Vedi `06-tempdata` per il ponte usato durante la transizione.
- **`UseAntiforgery()` in .NET 11**: è opzionale grazie al CSRF automatico, ma senza la chiamata i form Blazor non emettono più il token. Nell'app ibrida conviene tenerlo, quindi va corretta la frase della scaletta "non serve nemmeno `app.UseAntiforgery()`".
- **`BlazorDisableThrowNavigationException`**: il template lo attiva di default, ma un'app MVC migrata a mano deve aggiungerlo al `.csproj`.
- **Classi CSS della validazione**: Blazor usa classi diverse da MVC (`input-validation-error` contro `invalid`), quindi il CSS dell'app va adattato.
- **Tag helper MVC con `MapStaticAssets`**: non è documentato se riscrivono da soli gli URL con fingerprint.
- **Data di fine supporto di .NET 9**: le release notes non la riportano.

## .NET 11

Fonte principale: [What's new in ASP.NET Core in .NET 11](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11) (ms.date 19/10/2026). Letta per intero dal sorgente Markdown del repo `dotnet/AspNetCore.Docs`, branch `live`, cioè lo stesso contenuto pubblicato su Learn.

Stato della release. La pagina non dichiara in modo esplicito se si tratta di preview, RC o GA. Dice solo: "This article will be updated as new preview releases are made available". I riferimenti più recenti sono PR su `release/11.0-rc1` e un commento interno che rimanda a "RC2" per stabilizzare l'API `BrowserOptions`. Quindi il contenuto copre le preview e arriva almeno a RC1. La data della GA non c'è: va verificata. Alcune API sono ancora marcate experimental: `AnchorMode` e `ItemComparer` su QuickGrid (`ASP0030`) e il package `Microsoft.AspNetCore.Components.AI`.

Per alcune tappe del talk .NET 11 non porta novità: Component Tag Helper, `RazorComponentResult`, `PageTitle`, `SectionOutlet`/`SectionContent`, `NotFound`, `@page`. Queste sono feature di .NET 8–10 e nelle release notes di .NET 11 non compaiono.

### Novità rilevanti

| Novità | Cosa sostituisce in MVC / quale gap chiude | Tappa del talk | Rilevanza | Fonte |
|---|---|---|---|---|
| Client-side validation in static SSR (attiva di default con `DataAnnotationsValidator`) | Sostituisce jQuery Unobtrusive Validation (`jquery.validate` + `jquery.validate.unobtrusive`). Chiude il gap più visibile tra form MVC e form Blazor static SSR | Validazione client-side | Alta | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#static-ssr-supports-client-side-validation), [Client-side validation in static SSR](https://learn.microsoft.com/en-us/aspnet/core/blazor/forms/validation-client-side?view=aspnetcore-11.0) |
| TempData in static SSR (`ITempData` cascading, `[SupplyParameterFromTempData]`) | Sostituisce `TempData` di controller e view. Abilita PRG e flash message senza controller | Stato | Alta | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#persist-temporary-data-between-http-requests-during-static-server-side-rendering-static-ssr), [Temporary data persistence](https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management/server?view=aspnetcore-11.0#temporary-data-persistence) |
| Session in static SSR (`[SupplyParameterFromSession]`) | Sostituisce `HttpContext.Session` usato nei controller (carrello, wizard multi-step) | Stato | Alta | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#persist-session-data-between-http-requests-during-static-server-side-rendering-static-ssr), [Session data persistence](https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management/server?view=aspnetcore-11.0#session-data-persistence) |
| QuickGrid con paginazione e sort via URL (`?page=&sort=&direction=`), funziona in static SSR | Sostituisce la griglia MVC fatta a mano (action con `page`/`sort` in query string + partial del pager). Prima QuickGrid richiedeva interattività | Griglie paginate | Alta | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#quickgrid-improvements), [QuickGrid](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/quickgrid?view=aspnetcore-11.0) |
| `EnvironmentView` (`Include`/`Exclude`) | Equivalente diretto del tag helper `<environment>` di MVC, con la stessa semantica | Layout | Alta | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#environmentview-component) |
| `CacheView` (cache di un subtree in static SSR) | Equivalente del `<cache>` Tag Helper di MVC (`vary-by-query`, `expires-after`, ecc.) | View/partial/View Component → componenti, deploy (performance) | Alta | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#cache-rendered-output-of-a-component-subtree-during-static-ssr), [CacheView component](https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management/cacheview-component?view=aspnetcore-11.0) |
| CSRF automatico (`Sec-Fetch-Site`/`Origin`), `app.UseAntiforgery()` opzionale, breaking change sull'antiforgery di Blazor SSR | Unifica la protezione CSRF di MVC (`[ValidateAntiForgeryToken]`) e Blazor SSR in un unico middleware. Tocca direttamente il `Program.cs` condiviso | Hosting, form | Alta | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#antiforgery-middleware-appuseantiforgery-optional-in-blazor-web-apps), [Automatic CSRF protection](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-11.0#automatic-csrf-protection-in-aspnet-core), [Breaking change](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/blazor-server-side-rendering-deferred-cross-site-request-forgery-protection) |
| Componente `DisplayName` (`[Display]`/`[DisplayName]`) | Sostituisce `<label asp-for>` e `@Html.DisplayNameFor(...)` | Form e validazione, griglie (intestazioni) | Alta | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#new-displayname-component-and-support-for-display-and-displayname-attributes) |
| Async validation (`AsyncValidationAttribute`, `IAsyncValidatableObject`, `RegisterAsyncFieldValidator`) | Sostituisce il pattern `[Remote]` di MVC e i check manuali nel controller (per esempio "email già usata" su EF Core) | Form e validazione | Media | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#asynchronous-form-validation-support), [Advanced validation](https://learn.microsoft.com/en-us/aspnet/core/blazor/forms/validation-advanced?view=aspnetcore-11.0#asynchronous-validation) |
| Validation localization built-in in `Microsoft.Extensions.Validation` (`AddLocalization` + `AddValidation`) | Equivalente di `AddDataAnnotationsLocalization()` di MVC. Le stesse regole valgono per minimal API e Blazor, e anche per i messaggi client-side in static SSR | Form e validazione | Media | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#validation-localization-is-built-in) |
| `ValidatableTypeAttribute`/`SkipValidationAttribute` non più experimental | Servono a validare oggetti annidati e collection, anche lato client in static SSR. Si eliminano le soppressioni `ASP0029` | Form e validazione | Media | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#validation-attributes-are-no-longer-experimental) |
| Componente `BasePath` (`<BasePath />`) | Sostituisce `<base href="/">` hardcoded. Segue il `PathBase` della richiesta, come fa `~/` in MVC | Layout, deploy (sub-path / IIS virtual dir) | Media | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#new-basepath-component), [App base path](https://learn.microsoft.com/en-us/aspnet/core/blazor/host-and-deploy/app-base-path?view=aspnetcore-11.0) |
| Fix TempData/Session con streaming SSR (session cookie emesso prima dello streaming) | Rende affidabile lo stato con `[StreamRendering]` | Stato | Media | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#fixes-to-tempdata-and-supplyparameterfromsession-persistence-for-streaming-ssr) |
| `WithBrowserOptions` / `<ConfigureBrowser>` (incluso `StaticServer.PreserveDom`) | Configura `Blazor.start` da C# (enhanced navigation, reconnect, log level) senza JS a mano. Non ha equivalente in MVC | Hosting, isole interattive | Bassa | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#configure-blazor-client-behavior-from-the-server) |
| `NavMenu` del template senza inline JS (modulo JS collocato) | Il layout del template diventa CSP-friendly. Utile se l'app MVC ha una CSP | Layout | Bassa | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#inline-js-event-handler-removed-from-the-navmenu-component), [Migrazione 10→11](https://learn.microsoft.com/en-us/aspnet/core/migration/100-to-110) |
| `RelativeToCurrentUri` su `NavigateTo`/`NavLink` | Navigazione relativa al path corrente, come un `href` relativo o `Url.Action` nel controller corrente | Routing | Bassa | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#navigateto-and-navlink-support-for-relative-navigation) |
| `GetUriWithFragment` su `NavigationManager` | Link ad ancore che rispettano il base path | Routing | Bassa | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#geturiwithfragment-extension-method) |
| `QuickGrid.OnRowClick` | Riga cliccabile (dettaglio) | Griglie, isole interattive | Bassa (solo interattivo, vedi Dettagli) | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#row-click-event-onrowclick) |
| `[ShortCircuit]` attribute per controller MVC e minimal API | Novità lato MVC: endpoint come `robots.txt` o health check saltano il resto della pipeline. Utile nella convivenza MVC + Blazor | Hosting | Bassa | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#short-circuit-endpoints-with-an-attribute) |
| Authorization metadata coerente (MVC, SignalR, `AuthorizeView`/`AuthorizeRouteView`, `AuthorizationPolicy.CombineAsync`) | Le stesse policy attribute funzionano su controller e componenti. La demo non ha autenticazione | (fuori scaletta) | Bassa | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#consistent-authorization-metadata-across-the-stack) |
| Template Blazor Web App con "Enable container support" (Visual Studio) | Containerizzazione pronta, come già succede per MVC | Deploy | Bassa | [Release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#enable-container-support-in-blazor-web-app-template) |
| OpenTelemetry tracing nativo, Zstandard compression, `Vary: Accept-Encoding`, `IOutputCachePolicyProvider` | Migliorano l'host condiviso e valgono sia per MVC sia per Blazor. Non spostano il confronto | Deploy | Bassa | [Miscellaneous](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11#miscellaneous) |

### Dettagli

**Client-side validation in static SSR.** Si attiva da sola quando il componente è static SSR (nessun `@rendermode`), il form contiene `<DataAnnotationsValidator />` e il model usa DataAnnotations. Non servono package, servizi o JS. Le regole vengono emesse dal server come metadata e il JS di Blazor (`blazor.web.js`) le applica. Funziona con form enhanced e non enhanced.
- Attributi supportati: `Required`, `StringLength`, `MinLength`, `MaxLength`, `Range` (solo con operando numerico), `RegularExpression`, `EmailAddress`, `Url`, `Phone`, `CreditCard`, `Compare`, `FileExtensions`. Gli attributi custom girano solo sul server, a meno di implementare `IClientValidationRuleProvider`, restituire `ClientValidationRule` e registrare il validator in JS con `Blazor.formValidation.addValidator(name, fn)`.
- Opt-out a tre livelli: per form `<DataAnnotationsValidator DisableClientValidation="true" />`, per app `AddRazorComponents(o => o.DisableClientValidation = true)`, per singolo bottone `formnovalidate`.
- Timing: la validazione parte al blur. Dopo il primo errore o il primo submit si rivalida a ogni keystroke. Il submit viene bloccato e il focus va sul primo campo invalido.
- CSS: le classi sono quelle di Blazor (`valid`/`invalid`/`modified`, `validation-message`, `validation-summary-errors`), non quelle di MVC (`input-validation-error`, `field-validation-error`). Il CSS dell'app MVC va adattato.
- Tranelli. Senza `AddValidation()` vengono validate solo le proprietà top-level del model: per oggetti annidati e collection serve `Microsoft.Extensions.Validation`. Gli input aggiunti da un aggiornamento di streaming rendering successivo non ricevono la validazione client. I validator JS custom sono solo sincroni. Il validator JS va registrato dallo startup (script subito dopo `blazor.web.js`, oppure l'`afterWebStarted` di un JS initializer), non da un componente.

**TempData in static SSR.** È disponibile con il solo `AddRazorComponents()`. Si usa in due modi:
```csharp
[CascadingParameter] public ITempData? TempData { get; set; }
// oppure, per un singolo valore:
[SupplyParameterFromTempData] public string? Message { get; set; }
```
I metodi sono `Get`, `Peek`, `Keep` e `Keep(string)`, con la stessa semantica di MVC. Le chiavi sono case-insensitive. Il provider di default usa un cookie protetto con Data Protection, chiamato `.AspNetCore.Components.TempData`. Le opzioni sono in `options.TempDataCookie` (`Name`, `HttpOnly`, `SameSite` = `Lax`, `SecurePolicy` = `SameAsRequest`).
- Solo static SSR: in interactive Server o WebAssembly il valore non viene fornito.
- Tipi supportati (gli stessi della Session): scalari (`string`, `int`, `bool`, `Guid`, `DateTime`, enum con underlying `int`) e le loro versioni nullable, `T[]`, `List<T>`, `HashSet<T>`, `Collection<T>`, `Dictionary<string,T>`, `object[]`. Classi custom no. Un tipo non supportato fallisce quando la response viene persistita, quindi anche dopo il render.
- Limite di 4 KB per cookie (il chunking è automatico). Con streaming SSR il cookie non può essere scritto dopo l'inizio della response: in quel caso serve il provider su Session.
- Nell'esempio della documentazione il redirect PRG usa `NavigationManager.NavigateTo(..., forceLoad: true)`.
- Verificato su RC3: TempData di MVC e di Blazor **non** condividono i valori (due cookie, due store).
- Verificato su RC3: `[SupplyParameterFromTempData]` riscrive a fine richiesta il valore della proprietà, anche se è `null`. Due componenti legati alla stessa chiave lanciano `InvalidOperationException` ("A callback is already registered for the TempData key").

**Session in static SSR.** Richiede `AddDistributedMemoryCache()`, `AddSession()` e `app.UseSession()`, come in MVC. Poi:
```csharp
[SupplyParameterFromSession(Name = "checkout_step")]
public int CurrentStep { get; set; }
```
Il valore non si cancella dopo la lettura. È serializzato con System.Text.Json, ma i tipi ammessi sono la stessa lista ristretta di TempData. Un tipo non supportato lancia un'eccezione già alla subscription. Solo static SSR. In load balancing richiede sticky session. Con streaming SSR la sessione va creata prima del primo flush. `IdleTimeout` di default: 20 minuti. Verificato su RC3: i valori sono condivisi con `HttpContext.Session` dei controller MVC, ma Blazor li salva in una busta JSON `{"type":"System.Collections.Generic.List`1[System.Int32]","value":[...]}`. Un valore scritto da MVC in un altro formato fallisce la deserializzazione (warning `SessionCascadingValueSupplier`), la proprietà resta `null` e a fine richiesta Blazor salva quel `null` sopra il valore originale.

**QuickGrid con navigazione via URL.** È il default in .NET 11. Header ordinabili e paginator vengono renderizzati come `<a href>`: nessuna interattività richiesta, e funzionano back/forward e link condivisibili. Query string: `page` (1-based, omesso sulla prima pagina), `sort` (il `Title` della colonna), `direction` (`asc`/`desc`). I nomi si cambiano con `QueryParameterNameOptions` (prefisso nel costruttore, oppure proprietà `Sort`/`Direction`/`Page`).
```razor
<QuickGrid Items="@products" Pagination="@pagination">
    <PropertyColumn Property="@(p => p.Name)" Sortable="true" />
</QuickGrid>
<Paginator State="@pagination" />
```
- Tranelli. Il sort è legato al `Title` della colonna: rinominarlo rompe gli URL salvati, e la griglia torna in silenzio al sort di default. Con più griglie nella stessa pagina servono nomi di query param diversi e un `PaginationState` per griglia. Breaking CSS: `button.col-title` diventa `a.col-title`, `nav button:disabled` diventa `nav a[aria-disabled="true"]`. Per tornare ai `<button>` c'è l'AppContext switch `Microsoft.AspNetCore.Components.QuickGrid.EnableUrlBasedQuickGridNavigationAndSorting` = `false`, ma serve interattività.
- `OnRowClick` è un callback .NET. Le release notes non dicono che funzioni in static SSR, e per un evento click serve logicamente un render mode interattivo: va verificato.
- Dentro un `CacheView`, QuickGrid richiede `VaryByQuery`, altrimenti lancia un'eccezione.

**`EnvironmentView`.** Namespace `Microsoft.AspNetCore.Components.Web`. Parametri `Include` ed `Exclude`, con liste separate da virgola e match case-insensitive. La semantica è dichiarata identica a quella di `EnvironmentTagHelper`. Funziona sia server-side sia client-side.
```razor
<EnvironmentView Include="Development"><script src="lib/debug.js"></script></EnvironmentView>
<EnvironmentView Exclude="Development"><link rel="stylesheet" href="css/site.min.css" /></EnvironmentView>
```

**`CacheView`.** Cachea il markup di un subtree in static SSR. Sui cache hit i componenti figli non vengono istanziati.
```razor
<CacheView VaryByQuery="category" ExpiresAfter="TimeSpan.FromMinutes(5)">
    <ProductList Category="@Category" />
</CacheView>
```
- Parametri: `VaryByQuery` (accetta `"*"`), `VaryByRoute`, `VaryByHeader`, `VaryByCookie`, `VaryByUser`, `VaryByCulture`, `VaryBy`, `ExpiresAfter`, `ExpiresOn`, `ExpiresSliding`, `CacheKey`, `Enabled`.
- Default: scadenza 30 secondi se non specificata. Store in memoria con limite di 100 MB (`RazorComponentsServiceOptions.CacheViewSizeLimit`). Se è registrato `HybridCache` viene usato automaticamente, ma senza sliding expiration.
- Limiti. Solo richieste `GET` in static SSR. Non si può annidare. In un loop serve `CacheKey`: con chiavi duplicate nella stessa richiesta lancia `InvalidOperationException`. `Virtualize` dentro `CacheView` lancia sempre. `AuthorizeView` richiede `VaryByUser`. Antiforgery token, `HeadOutlet` e i boundary interattivi vengono renderizzati freschi. Un `EditForm` senza `action` dentro un `CacheView` cachea anche l'URL della action, quindi serve `VaryByQuery`.
- Per i component author ci sono `[CacheBehavior(CacheBehavior.Rerender | Throw)]` e `[CacheCondition(CacheVaryBy.X)]`.

**CSRF automatico e antiforgery.** In .NET 11 `WebApplication.CreateBuilder` inietta di default un middleware CSRF che controlla `Sec-Fetch-Site`/`Origin`. Gira dopo authentication/authorization e registra un verdict su `IAntiforgeryValidationFeature`. Protegge in automatico tutti gli endpoint Blazor SSR, le minimal API con form binding e le action MVC con `[ValidateAntiForgeryToken]`/`[AutoValidateAntiforgeryToken]`. Il template Blazor non contiene più `app.UseAntiforgery()`.
- Breaking change per Blazor SSR. L'endpoint non valida più il token da solo: si fida del verdict del middleware. Senza `UseAntiforgery()` i form non emettono più il token antiforgery.
- Se `UseAntiforgery()` è presente, la validazione a token gira dopo il middleware CSRF e prevale.
- Per l'app ibrida conviene tenere `app.UseAntiforgery()`. I form MVC con tag helper generano il token, e mantenere la difesa a token rende il comportamento identico a .NET 10. Se si toglie e si disabilita anche il middleware CSRF, gli endpoint che richiedono antiforgery lanciano un'eccezione.
- Opt-out per una pagina Blazor: `@attribute [RequireAntiforgeryToken(false)]`.
- Da verificare: la frase del breaking change "directly or implicitly through `AddRazorComponents`" lascia intendere un `UseAntiforgery` implicito, ma la stessa pagina dice che senza la chiamata esplicita i token non vengono generati. Va controllato con l'SDK.

**`DisplayName` component.**
```razor
<label><DisplayName For="@(() => Model!.ProductionDate)" /> <InputDate @bind-Value="Model!.ProductionDate" /></label>
```
`[Display(Name=...)]` ha la precedenza su `[DisplayName]`. Se mancano entrambi si usa il nome della proprietà. `[Display]` supporta `ResourceType` per la localizzazione. Le release notes non dicono se il componente usa anche `GroupName`, `Prompt` o `ShortName`: va verificato. Si usa anche per le intestazioni di una tabella fatta a mano. QuickGrid ha già un proprio `Title`.

### Idee per la demo

- Tappa validazione client-side: stesso model con DataAnnotations. A sinistra la view MVC con `_ValidationScriptsPartial` (jQuery + unobtrusive), a destra la pagina Blazor static SSR con solo `<DataAnnotationsValidator />`. Si tolgono i tre script jQuery da `_Layout`/`MainLayout` e si mostra che la validazione al blur funziona lo stesso. Con DevTools in "Disable JavaScript" si fa vedere che la validazione server resta autoritativa.
- Bottone "Salva bozza" con `formnovalidate` per mostrare l'opt-out per bottone, in una riga.
- Attributo custom (per esempio `[StartsWith]`) che passa solo lato server, poi `IClientValidationRuleProvider` più `Blazor.formValidation.addValidator`. È il parallelo diretto con `IClientModelValidator` + `$.validator.unobtrusive.adapters` di MVC.
- Tappa stato: rifare il flusso PRG "Prodotto salvato" da `TempData["Message"]` nel controller a `[SupplyParameterFromTempData] public string? Message`. Poi il carrello o wizard da `HttpContext.Session` a `[SupplyParameterFromSession]`. Mostrare in DevTools il cookie `.AspNetCore.Components.TempData`. Avvertire del limite sui tipi: un `List<CartItem>` non passa, va salvato un `List<int>` di id.
- Tappa griglie: sostituire la action `Index(int page, string sort)` più la partial del pager con `<QuickGrid>` più `<Paginator>` su `IQueryable` di EF Core (adapter `Microsoft.AspNetCore.Components.QuickGrid.EntityFrameworkAdapter`), in static SSR. Cliccare un header, copiare l'URL `?page=2&sort=Name&direction=asc` in un'altra tab, usare il back del browser. Tutto senza circuito SignalR (mostrarlo nella tab Network).
- Tappa layout: in `_Layout.cshtml` c'è `<environment include="Development">`, in `MainLayout.razor` c'è `<EnvironmentView Include="Development">`. Lo stesso per `<base href="~/">` contro `<BasePath />`. Slide "uno a uno" con la tabella dei tag helper e dei relativi componenti.
- View Component → componente con `CacheView`: un "Top 5 prodotti" costoso. In MVC era `<cache expires-after="...">`, in Blazor diventa `<CacheView ExpiresAfter="..." VaryByQuery="category">`. Un log nel `OnInitialized` del figlio mostra che sui cache hit non viene eseguito.
- Tappa hosting: nel `Program.cs` condiviso commentare cosa cambia con .NET 11 sul CSRF. Mostrare un `curl -X POST -H "Origin: https://evil.example"` che riceve 400 sia sulla action MVC sia sulla pagina Blazor, con lo stesso middleware.
- Tappa form: `<label asp-for="Name">` diventa `<DisplayName For="() => Model.Name" />`. Per "email già esistente" passare da `[Remote]` di MVC a un `AsyncValidationAttribute` che interroga EF Core. Precisare che in static SSR l'async gira solo al submit, lato server.
- Slide finale "gap residui": la parità è quasi completa, ma restano tipi limitati per TempData/Session, nessuna validazione client async, classi CSS di validazione diverse, possibili differenze di condivisione TempData tra MVC e Blazor (da verificare).

### Escluse

Escluse perché non toccano il confronto MVC → Blazor static SSR: Blazor WebAssembly (Gateway dev server, `IHostedService`, env vars in `IConfiguration`, trimming, metrics, service defaults template, `UseCultureFromServer`), circuit pause e auto-pause, `ConfigureConnection`, refresh dell'autenticazione su SignalR e sui circuiti, Virtualize (`AnchorMode`, `ScrollToItemAsync`, CSP) e le API di virtualizzazione di QuickGrid, MathML, analyzer BL0010, `IComponentPropertyActivator`, Web Worker template, Blazor AI components, startup options format, cancellazione delle invocazioni SignalR, endpoint filter sui binding failure, C# union types, tutto OpenAPI, Identity/passkey/`user-jwts`/Negotiate/device-bound sessions/TLS channel binding, MCP server template, dev-cert su WSL, Kestrel (parser, HTTP/3, trailer timeout, TLS observability), runtime-async, Retry-After del rate limiting.

## .NET 10

- Tipo di release: **LTS**. Rilascio 11 novembre 2025, supporto fino al 14 novembre 2028. La pagina delle release notes non lo dice: il dato viene dalla [.NET Support Policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core).
- Per la slide del trend: .NET 8 è LTS, .NET 9 è STS. Entrambi vanno fuori supporto il 10 novembre 2026, quindi prima del talk chi è su 8/9 deve passare a 10 (o a 11).
- Fonte principale: [What's new in ASP.NET Core in .NET 10](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0). Pagina letta per intero (due blocchi).

Abbreviazione usata sotto: RN = `https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0`.

### Novità rilevanti

| Novità | Cosa sostituisce in MVC / quale gap chiude | Tappa del talk | Rilevanza | Fonte |
|---|---|---|---|---|
| `NavigationManager.NotFound()` + `Router.NotFoundPage` + `NotFound.razor` nel template | Sostituisce `return NotFound()` nel controller. In static SSR imposta un 404 vero. Prima in Blazor serviva il `<NotFound>` render fragment, ora non più supportato | Routing | Alta | [RN, Not Found responses](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#not-found-responses-using-navigationmanager-for-static-ssr-and-global-interactive-rendering), [Navigation, Not Found responses](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/navigation?view=aspnetcore-10.0#not-found-responses) |
| Supporto Not Found senza il router Blazor (`UseStatusCodePagesWithReExecute(..., createScopeForStatusCodePages: true)`) | Una sola pagina 404 per endpoint MVC e componenti. Utile alla convivenza nello stesso host | Hosting / Routing | Alta | [RN, Not Found without router](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#support-for-not-found-responses-in-apps-without-blazors-router) |
| `BlazorDisableThrowNavigationException` (MSBuild, `true` nel template) | `NavigateTo` in static SSR non lancia più `NavigationException`. Il pattern PRG (`RedirectToAction` dopo un POST) diventa lineare e il debugger non si ferma più | Routing (redirect), Form | Alta | [RN, NavigationException](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#opt-in-to-avoiding-a-navigationexception-during-static-server-side-rendering-with-navigationmanagernavigateto) |
| Validazione migliorata: `AddValidation()` + `[ValidatableType]`, oggetti annidati e collezioni, `[SkipValidation]`, basata su source generator | Chiude il gap con il model binding MVC, che valida già i grafi annidati. Rende obsoleto `ObjectGraphDataAnnotationsValidator` (pacchetto sperimentale) | Form e validazione | Alta | [RN, Improved form validation](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#improved-form-validation), [Blazor forms validation](https://learn.microsoft.com/en-us/aspnet/core/blazor/forms/validation?view=aspnetcore-10.0) |
| Validazione nelle minimal API (`AddValidation()`, 400 + ProblemDetails) e API spostate in `Microsoft.Extensions.Validation` | Stesso motore di validazione per minimal API e Blazor. Le DataAnnotations del modello diventano davvero condivise | Form e validazione | Alta | [RN, Validation support in Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#validation-support-in-minimal-apis), [RN, Microsoft.Extensions.Validation](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#validation-apis-moved-to-microsoftextensionsvalidation) |
| `[PersistentState]` dichiarativo (sostituisce `PersistentComponentState` + `RegisterOnPersisting`) | Nessun equivalente MVC. Evita il doppio caricamento dei dati prerender → interattivo. Riduce il codice delle isole | Stato, Isole interattive | Alta | [RN, Declarative persisting state](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#declarative-model-for-persisting-state-from-components-and-services) |
| Circuit state persistence + `Blazor.pauseCircuit()` / `Blazor.resumeCircuit()` | Riduce il timore principale di chi viene da MVC stateless: "se cade la connessione perdo tutto". Solo Interactive Server | Circuiti, Deploy | Alta | [RN, Circuit state persistence](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#circuit-state-persistence), [Server-side state management](https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management/server?view=aspnetcore-10.0#circuit-state-persistence) |
| `ReconnectModal` nel template (CSS e JS collocati, CSP-friendly), evento `components-reconnect-state-changed`, stato `retrying` | UI di riconnessione personalizzabile e compatibile con CSP `style-src` restrittive | Circuiti, Deploy | Alta | [RN, Reconnection UI](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#reconnection-ui-component-added-to-the-blazor-web-app-project-template) |
| Blazor script (`blazor.web.js`) servito come static web asset, compresso e con fingerprint | Allinea lo script a `MapStaticAssets`. Tranello: è incluso solo se il progetto ha almeno un file `.razor` | Hosting, Deploy | Media | [RN, Blazor script as static web asset](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#blazor-script-as-static-web-asset) |
| Persistent state durante enhanced navigation (`AllowUpdates`, `RestoreBehavior.SkipInitialValue` / `SkipLastSnapshot`, `RegisterOnRestoring`) | Controllo fine su quando ripristinare lo stato. Rilevante solo con isole interattive | Stato | Media | [RN, Persistent state for enhanced navigation](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#persistent-component-state-support-for-enhanced-navigation) |
| `RegisterPersistentService<T>(RenderMode)` e serializer custom (`PersistentComponentStateSerializer<T>`) | Stato persistito a livello di servizio scoped, non solo di componente | Stato | Media | [RN, Serialization extensibility](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#serialization-extensibility-for-persistent-component-state) |
| `InputHidden` | Sostituisce `<input asp-for="Id" type="hidden">` / `@Html.HiddenFor` nei form di edit | Form | Media | [RN, InputHidden](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#new-inputhidden-component-to-handle-hidden-input-fields-in-forms) |
| QuickGrid `RowClass` e `HideColumnOptionsAsync()` | Stile per riga condizionale (es. riga "archiviata"), come i `class` calcolati nel `foreach` della view MVC | Griglie paginate | Media | [RN, QuickGrid RowClass](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#quickgrid-rowclass-parameter), [RN, Close column options](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#close-quickgrid-column-options) |
| `NavLinkMatch.All` ignora query string e fragment | Il link attivo resta evidenziato su `/products?page=2`. Prima serviva logica custom (in MVC si confrontava `ViewContext.RouteData`) | Layout (menu), Griglie paginate | Media | [RN, NavLinkMatch.All](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#ignore-the-query-string-and-fragment-when-using-navlinkmatchall) |
| `NavigateTo` non scrolla più in cima per navigazioni sulla stessa pagina | Cambio di pagina o filtro via query string senza salto di scroll | Griglie paginate | Bassa | [RN, NavigateTo scroll](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#navigateto-no-longer-scrolls-to-the-top-for-same-page-navigations) |
| Metrics e tracing Blazor (lifecycle, navigazione, eventi, circuiti) | Osservabilità paragonabile a quella degli endpoint MVC | Deploy | Media | [RN, Metrics and tracing](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#metrics-and-tracing), [Performance, metrics and tracing](https://learn.microsoft.com/en-us/aspnet/core/blazor/performance/?view=aspnetcore-10.0#metrics-and-tracing) |
| `OwningComponentBase` implementa `IAsyncDisposable` | Scope DI per componente con dispose asincrono, utile con `DbContext` di EF Core | View → componenti | Bassa | [RN, OwningComponentBase](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#owningcomponentbase-now-implements-iasyncdisposable) |
| Stringa vuota → `null` per value type nullable in `[FromForm]` (minimal API) | Allinea il binding dei form delle minimal API a quello di MVC | Form (solo citazione) | Bassa | [RN, Empty string as null](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#treating-empty-string-in-form-post-as-null-for-nullable-value-types) |
| `RedirectHttpResult.IsLocalUrl(url)` | Equivalente di `Url.IsLocalUrl` fuori da MVC, per i redirect `returnUrl` sicuri | Routing (redirect) | Bassa | [RN, IsLocalUrl](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#detect-if-url-is-local-using-redirecthttpresultislocalurl) |
| JSON con `PipeReader` in MVC e minimal API | Tranello di migrazione per controller con `JsonConverter` custom: devono gestire `HasValueSequence`. Switch `Microsoft.AspNetCore.UseStreamBasedJsonParsing` | Hosting (upgrade a .NET 10) | Bassa | [RN, Json+PipeReader](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#jsonpipereader-deserialization-support-in-mvc-and-minimal-apis) |
| `ExceptionHandlerOptions.SuppressDiagnosticsCallback` e nuovo default (nessun log per eccezioni gestite da `IExceptionHandler`) | Breaking change di comportamento della pipeline condivisa MVC + Blazor | Deploy | Bassa | [RN, Exception handler diagnostics](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#configure-suppressing-exception-handler-diagnostics) |
| Test di app con top-level statements (`public partial class Program` generato) | `WebApplicationFactory<Program>` senza codice extra, sia per MVC sia per Blazor | Deploy / test | Bassa | [RN, Testing top-level statements](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#better-support-for-testing-apps-with-top-level-statements) |
| `.localhost` TLD (`--localhost-tld`, cert `*.dev.localhost`) | Comodo per demo con due app (MVC originale e migrata) senza conflitti di cookie | Demo / setup | Bassa | [RN, .localhost TLD](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0#support-for-the-localhost-top-level-domain) |

Gap ancora aperti in .NET 10 (utili per la slide del trend). La documentazione li mostra solo con il moniker `aspnetcore-11.0`, quindi arrivano con .NET 11:
- **Validazione client-side in static SSR.** In .NET 10: "A static SSR form is validated on the server when posted and doesn't provide live field validation between requests." Il sostituto di jQuery Unobtrusive Validation è [Blazor client-side form validation in static SSR](https://learn.microsoft.com/en-us/aspnet/core/blazor/forms/validation-client-side?view=aspnetcore-11.0), solo .NET 11.
- **TempData e Session in Blazor** (`[SupplyParameterFromTempData]`, `[SupplyParameterFromSession]`, `ITempData`). Nella pagina [Server-side state management](https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management/server?view=aspnetcore-11.0) compaiono solo per .NET 11. In .NET 10 il flash message dopo un PRG va fatto a mano (query string, cookie o `HttpContext.Session` via `[CascadingParameter] HttpContext`).
- **Localizzazione dei messaggi** tramite `Microsoft.Extensions.Validation`. È documentata per .NET 11, non per .NET 10.
- **Validazione asincrona** (`ValidateAsync`, `AsyncValidationAttribute`). Solo .NET 11.

### Dettagli

**`NavigationManager.NotFound()` e `Router.NotFoundPage`.**
- In static SSR imposta il codice 404 sulla risposta. Se è configurato `NotFoundPage` (o `NotFoundEventArgs.Path`), il router renderizza quella pagina.
- Con rendering interattivo globale segnala al router di mostrare la pagina Not Found.
- Con render mode per pagina/componente funziona solo durante il prerendering. Dopo è un no-op e la UI deve gestire il caso da sola.
- Il template include `Pages/NotFound.razor` con `@page "/not-found"` e lo assegna in `Routes.razor`:
```razor
<Router AppAssembly="typeof(Program).Assembly" NotFoundPage="typeof(Pages.NotFound)">
```
```csharp
var product = await db.Products.FindAsync(Id);
if (product is null) { Navigation.NotFound(); return; }
```
- Tranelli:
  - `NotFound()` non termina il metodo: serve il `return`.
  - Il render fragment `<NotFound>...</NotFound>` è ignorato in .NET 10 o successivi.
  - In streaming rendering si possono renderizzare solo componenti con una route. Il `DefaultNotFound` (testo "Not found") non ha route.
  - Precedenza dei contenuti: `NotFoundEventArgs.Path`, poi `Router.NotFoundPage`, poi la pagina di re-execution.
  - Per URL senza endpoint (link rotto, URL digitato a mano) vince `UseStatusCodePagesWithReExecute`.
  - `NavigationManager.OnNotFound` scatta solo per le chiamate a `NotFound()`. Non scatta per un 404 impostato a mano su `Response.StatusCode`.

**Not Found condiviso con MVC.** `app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);` è l'approccio raccomandato quando non c'è il router Blazor, e funziona a prescindere dallo stato della risposta. Nell'app ibrida un `return NotFound()` di un controller MVC e una `Navigation.NotFound()` di un componente finiscono sulla stessa pagina `/not-found` (componente Razor). Va verificato se il template .NET 10 chiama già `UseStatusCodePagesWithReExecute` in `Program.cs`: la documentazione letta non lo dice esplicitamente.

**`BlazorDisableThrowNavigationException`.**
```xml
<PropertyGroup>
  <BlazorDisableThrowNavigationException>true</BlazorDisableThrowNavigationException>
</PropertyGroup>
```
- Con la proprietà attiva, `NavigateTo` in static SSR non lancia più eccezioni. Il codice dopo la chiamata viene eseguito prima del redirect, come in rendering interattivo.
- Il template .NET 10 la imposta già a `true`. Un'app MVC a cui si aggiunge Blazor a mano non la ha: va aggiunta al `.csproj`.
- Tranello: dopo `NavigateTo` serve un `return` esplicito se non si vuole eseguire altro codice. Il codice che contava sull'eccezione va rivisto (es. `IdentityRedirectManager` con `[DoesNotReturn]`).

**Validazione migliorata nei form Blazor.**
- Opt-in in tre passi:
  1. `builder.Services.AddValidation();`
  2. modelli in file `.cs`, non `.razor`;
  3. `[ValidatableType]` sul modello radice.
- Senza questi passi il comportamento resta quello di .NET 9: valida solo le proprietà di primo livello.
- `<DataAnnotationsValidator />` dentro `EditForm` resta invariato.
- Ordine di validazione allineato a `System.ComponentModel.DataAnnotations.Validator`: prima le proprietà (ricorsivamente), poi gli attributi di tipo, poi `IValidatableObject.Validate`. Al primo step con errori si salta il resto.
- Tranelli:
  - `ValidatableTypeAttribute` e `SkipValidationAttribute` sono API **sperimentali** in .NET 10 (warning da sopprimere; il codice diagnostico esatto va verificato in [Validation in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/validation?view=aspnetcore-10.0#experimental-api-in-apps-that-target-net-10)).
  - Il vincolo dei file `.cs` nasce perché anche il Razor compiler è un source generator, e l'output di un generator non è input di un altro.
  - `AddValidation` scopre i tipi solo nell'assembly chiamante. Per modelli in una class library serve un metodo di estensione nella libreria che chiami `AddValidation`.
  - Per i modelli dell'app demo (`.cs`, DataAnnotations già presenti) la migrazione da MVC è quasi a costo zero.

**Validazione nelle minimal API e `Microsoft.Extensions.Validation`.**
- `builder.Services.AddValidation();` attiva la validazione di query, header e body. Gli errori diventano un 400 con ProblemDetails, personalizzabile via `IProblemDetailsService`.
- `.DisableValidation()` la esclude per un singolo endpoint.
- Funziona con classi e record.
- Le API sono ora nel pacchetto/namespace `Microsoft.Extensions.Validation`, utilizzabile fuori da HTTP. Comportamento invariato e nessuna modifica al codice.
- Tranello: la pagina non dice che i controller MVC usino questo motore. Il `ModelState` di MVC resta il suo; va verificato se e come convergano.

**`[PersistentState]`.**
```razor
@code {
    [PersistentState]
    public List<Product>? Products { get; set; }

    protected override async Task OnInitializedAsync()
        => Products ??= await Db.Products.ToListAsync();
}
```
- Le proprietà devono essere `public`.
- Serve solo se il componente è prerenderizzato e poi diventa interattivo. In pura static SSR non c'è nulla da persistere: niente equivalente di TempData.
- Lo stato deve essere serializzabile JSON: attenzione alle entity EF Core con riferimenti ciclici, meglio proiettare in DTO.
- Default su enhanced navigation: lo stato si legge solo al primo caricamento. `AllowUpdates = true` è pensato per dati read-only.

**Circuit state persistence e pause/resume.**
- Attiva di default quando si chiama `AddInteractiveServerComponents()`.
- Storage di default: `MemoryCache`, fino a 1.000 circuiti per 2 ore. Si configura con `CircuitOptions.PersistedCircuitInMemoryMaxRetained` e `PersistedCircuitInMemoryRetentionPeriod`.
- Con un `HybridCache` registrato (es. Redis) diventa distribuita: `PersistedCircuitDistributedRetentionPeriod`, default 8 ore.
- Persiste solo le proprietà marcate `[PersistentState]` e i servizi registrati con `RegisterPersistentService`.
- Lato client: `Blazor.pauseCircuit()` e `Blazor.resumeCircuit()`, ad esempio sul `visibilitychange`.
- Limiti:
  - solo Interactive Server;
  - un refresh completo della pagina perde lo stato;
  - nessuna garanzia di recupero;
  - usare `@key` nei loop.
- Per .NET 11 la doc mostra in più auto-pause (pacchetto `Microsoft.AspNetCore.Components.Server.AutoPause`) e `Circuit.RequestCircuitPauseAsync`: materiale per la slide del trend.

**`ReconnectModal`.**
- Il template .NET 10 genera `ReconnectModal.razor` con `.razor.css` e `.razor.js` collocati.
- Non inietta stili da codice, quindi rispetta CSP `style-src` restrittive.
- Novità lato client:
  - evento `components-reconnect-state-changed`;
  - nuovo stato `retrying`, esposto sia come classe CSS sia nell'evento.
- Se l'app non definisce una UI propria, il framework usa ancora la UI di default come fallback.
- Tranello: un'app MVC migrata a mano non ha il file. Va copiato da un progetto template.

### Idee per la demo

- **Tappa routing.** Prima `ProductsController.Details` con `return NotFound()`. Dopo `Details.razor` con `@page "/products/{id:int}"` e `Navigation.NotFound(); return;`. Mostrare in DevTools che lo status è 404 in entrambi i casi. Con `UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true)` anche un controller MVC rimasto finisce sulla stessa pagina `NotFound.razor`: un'unica pagina 404 per due stack.
- **Tappa redirect / PRG.** Mostrare `Create.razor` con `NavigateTo("/products")` dopo il salvataggio. Commentare `BlazorDisableThrowNavigationException` nel `.csproj` e far vedere il debugger che si ferma su `NavigationException`. Poi riattivarlo: "in .NET 10 il redirect è come `RedirectToAction`".
- **Tappa form.** Usare lo stesso modello `Product.cs` con DataAnnotations del progetto MVC. Aggiungere `AddValidation()` e `[ValidatableType]` per validare un `Address` annidato o una lista di righe, cosa che con MVC funziona da sempre.
- **Tappa form (Id nascosto).** Sostituire l'Id nascosto (`asp-for` hidden) con `<InputHidden @bind-Value="Model.Id" />`.
- **Tappa validazione client-side.** Dire chiaramente che in .NET 10 un form static SSR si valida solo al POST: jQuery Unobtrusive non ha ancora un sostituto. Ponte verso .NET 11, dove arriva la validazione client-side per static SSR.
- **Tappa griglie.** In QuickGrid usare `RowClass` per evidenziare i prodotti esauriti. Col `NavLinkMatch.All` il menu "Prodotti" resta attivo anche su `?page=3`.
- **Tappa isole interattive.** Mostrare un componente prerenderizzato che carica dati due volte, poi la stessa cosa con `[PersistentState]`: una riga al posto di quindici (prima/dopo dalle release notes).
- **Tappa circuiti.** Spegnere il Wi-Fi o mettere offline la rete in DevTools e mostrare `ReconnectModal`. Poi `Blazor.pauseCircuit()` da console e `resumeCircuit()`, con un contatore `[PersistentState]` che sopravvive.
- **Tappa hosting / deploy.** Tranello da citare: `blazor.web.js` è ora uno static web asset e viene incluso solo se il progetto contiene almeno un `.razor`. In un'app MVC che usa solo il Component Tag Helper con componenti in una libreria serve `<RequiresAspNetWebAssets>true</RequiresAspNetWebAssets>` (caso da verificare sul progetto demo).
- **Tappa deploy (osservabilità).** Citare metrics e tracing Blazor per circuiti e navigazione, con i nomi delle metriche da verificare nella pagina performance.
- **Slide del trend, riga .NET 10.** "Not Found vero (404) in SSR, redirect senza eccezioni, validazione annidata con source generator, `[PersistentState]` dichiarativo, persistenza del circuito, `ReconnectModal`". Gap ancora aperti verso .NET 11: validazione client-side SSR, TempData/Session in Blazor, localizzazione e validazione asincrona.
- **Setup demo.** `dotnet new blazor --localhost-tld` permette di tenere `mvcapp.dev.localhost` e `blazorapp.dev.localhost` affiancate senza conflitti di cookie.

### Escluse

OpenAPI 3.1/YAML/XML comments e transformer, Server-Sent Events, JSON Patch con System.Text.Json, passkey/Identity, metriche di autenticazione/Identity e redirect cookie per endpoint API (la demo non ha autenticazione), Blazor WebAssembly (response streaming, fingerprinting client, preload/`ResourcePreloader`, boot config inline, env standalone, Hot Reload WASM, profiling, cultura UI, PWA, `BlazorCacheBootResources`), JS interop e bundler, samples di sicurezza, Blazor Hybrid/MAUI, memory pool eviction, security descriptor HTTP.sys, route template highlighting nell'IDE.

## .NET 9

Release STS (Standard Term Support). La pagina delle release notes non lo dice: il dato viene dalla support policy di .NET. Secondo la policy aggiornata nel 2025, STS dura 24 mesi e la fine del supporto di .NET 9 cade a novembre 2026, cioè subito dopo WPC 2026. Verificare la data esatta su https://dotnet.microsoft.com/platform/support/policy/dotnet-core prima di metterla in slide.

Fonte principale: [What's new in ASP.NET Core in .NET 9](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0).

Il tema di .NET 9 per il talk: è la release "di consolidamento" dopo .NET 8, che aveva introdotto Blazor Web App e static SSR. Porta una pipeline di static asset unica per MVC e Blazor e rende pratico il mix tra pagine statiche e interattive.

### Novità rilevanti

| Novità | Cosa sostituisce in MVC / quale gap chiude | Tappa del talk | Rilevanza | Fonte |
| --- | --- | --- | --- | --- |
| `MapStaticAssets()` (compressione gzip/brotli a build time, fingerprint, ETag basati su SHA-256, cache `immutable`) | Sostituisce `UseStaticFiles()`. Vale per MVC, Razor Pages e Blazor: è la stessa pipeline per entrambi i mondi | Hosting, Static asset, Deploy | Alta | [Static asset delivery optimization](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#static-asset-delivery-optimization), [Serve static files](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/static-files?view=aspnetcore-9.0) |
| `WithStaticAssets()` sulle route MVC/Razor Pages | Aggancia la `ResourceAssetCollection` agli endpoint MVC, così le view usano gli URL con fingerprint. È l'equivalente MVC di `@Assets[...]` | Hosting, Static asset | Alta | [API WithStaticAssets (controller)](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.builder.controlleractionendpointconventionbuilderresourcecollectionextensions.withstaticassets?view=aspnetcore-9.0) |
| `ComponentBase.Assets` (`@Assets["app.css"]`) e componente `<ImportMap />` | Prende il posto di `~/css/site.css` + `asp-append-version="true"` nel `_Layout`. Risolve l'URL con fingerprint | Layout, Static asset | Alta | [Blazor static files](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/static-files?view=aspnetcore-9.0#deliver-assets-with-map-static-assets-routing-endpoint-conventions) |
| `[ExcludeFromInteractiveRouting]` + `HttpContext.AcceptsInteractiveRouting()` | Permette pagine static SSR (stile MVC, request/response, cookie) dentro un'app con interattività globale. In .NET 8 serviva il workaround con area/folder o reflection | Routing, Stato, Isole interattive | Alta | [Add static SSR pages to a globally-interactive Blazor Web App](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#add-static-server-side-rendering-ssr-pages-to-a-globally-interactive-blazor-web-app), [Render modes](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-9.0#static-ssr-pages-in-an-interactive-app) |
| `RendererInfo.Name`, `RendererInfo.IsInteractive`, `AssignedRenderMode` | Un componente sa se gira in static SSR, in prerendering o in modalità interattiva. Utile per far convivere il fallback `<form>` HTML in stile MVC e l'handler `@onclick` nello stesso componente | Form, Isole interattive | Alta | [Detect rendering location...](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-9.0#detect-rendering-location-interactivity-and-assigned-render-mode-at-runtime) |
| Reconnection migliorata per Interactive Server (retry immediato al ritorno sul tab, refresh automatico se il circuito è perso, backoff calcolato, nuova UI) | Non c'è un equivalente MVC. Riduce il costo "percepito" delle isole Interactive Server rispetto a pagine MVC stateless | Isole interattive, Deploy | Media | [Improved server-side reconnection](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#improved-server-side-reconnection-experience), [SignalR guidance](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/signalr?view=aspnetcore-9.0#adjust-the-server-side-reconnection-retry-count-and-interval) |
| Constructor injection nei componenti (anche primary constructor nel code-behind) | Avvicina i componenti ai controller MVC, che usano già la constructor injection. Il refactoring controller → componente diventa più meccanico | View → componenti | Media | [Constructor injection](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#constructor-injection), [DI](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/dependency-injection?view=aspnetcore-9.0#request-a-service-in-a-component) |
| Eventi JS `enhancednavigationstart` / `enhancednavigationend` | Static SSR con enhanced navigation non ricarica la pagina, quindi gli script jQuery "on document ready" non ripartono. Questi eventi danno un hook prima e dopo la navigazione | Validazione client-side, Static asset | Media | [Enhanced navigation events](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#new-enhanced-navigation-events), [JS con static SSR](https://learn.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability/static-server-rendering?view=aspnetcore-9.0) |
| WebSocket compression attiva di default + CSP `frame-ancestors 'self'` per Interactive Server | Nessun equivalente MVC. È un tranello: un'app MVC finita in un `<iframe>` di un'altra origin smette di funzionare quando si aggiungono isole Interactive Server | Isole interattive, Deploy | Media | [Websocket compression](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#websocket-compression-for-interactive-server-components) |
| Template aggiornati: Bootstrap 5.3.3, jQuery 3.7.1, jQuery Validation 1.21.0 | Riguarda il template MVC, cioè l'app di partenza della demo. Serve come baseline per la tappa validazione client-side | Validazione client-side | Media | [Templates updated](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#templates-updated-to-latest-bootstrap-jquery-and-jquery-validation-versions) |
| Fix ANCM per i 503 durante il recycle IIS (`shutdownDelay`, default 1 s) | Vale per MVC e Blazor allo stesso modo. È rilevante solo per il deploy su IIS | Deploy | Bassa | [Fix for 503's](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#fix-for-503s-during-app-recycle-in-iis) |
| `QuickGrid` `OverscanCount` (default 3) | Ha effetto solo con `Virtualize="true"`. Non serve con `Paginator`, che è l'equivalente della griglia paginata MVC | Griglie paginate | Bassa | [OverscanCount](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#added-overscancount-parameter-to-quickgrid) |
| `InputNumber` con `type="range"` | Equivale a `<input asp-for type="range">` in MVC, con binding e validazione | Form | Bassa | [InputNumber range](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#inputnumber-component-supports-the-typerange-attribute) |
| Developer exception page con i metadata dell'endpoint | Aiuta il debug quando gli endpoint MVC e Razor component convivono nello stesso host | Hosting | Bassa | [Developer exception page](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#developer-exception-page-improvements) |
| `ExceptionHandlerOptions.StatusCodeSelector` | Mappa le eccezioni sugli status code nell'handler globale, che resta condiviso fra MVC e Blazor | Hosting | Bassa | [ExceptionHandlerMiddleware option](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-9.0?view=aspnetcore-10.0#exceptionhandlermiddleware-option-to-choose-the-status-code-based-on-the-exception-type) |

### Dettagli

**MapStaticAssets.** API: `app.MapStaticAssets();` (estensione di `IEndpointRouteBuilder`). È un drop-in replacement di `UseStaticFiles()`. Il build genera il manifest `{AssemblyName}.staticwebassets.endpoints.json` e a runtime viene registrato un endpoint per ogni asset. Comprime con gzip in development e con gzip + brotli in publish. Il fingerprint è l'hash SHA-256 in Base64 e gli asset con fingerprint ricevono `Cache-Control: immutable`. Su Bootstrap + jQuery del template la doc riporta un 80% in meno (331 KB → 65.5 KB).
```csharp
app.UseHttpsRedirection();
app.MapStaticAssets();          // al posto di app.UseStaticFiles();
```
Limiti e tranelli:
- Serve solo i file presenti nel manifest a build time. Per file aggiunti dopo il deploy, file fuori da `wwwroot`, embedded resource, directory browsing, header custom con `OnPrepareResponse`, MIME custom e default document serve ancora `UseStaticFiles()`.
- Non fa minificazione.
- Sopra circa 1.000 asset conviene un bundler o la combinazione con `UseStaticFiles()` più `StaticWebAssetEndpointExclusionPattern`, perché carica i metadata in memoria in modo eager.
- In Development la cache è disabilitata (`no-cache`). Si cambia con `EnableStaticAssetsDevelopmentCaching`.
- Gli asset sono endpoint, quindi una fallback authorization policy li protegge. La soluzione è `app.MapStaticAssets().Add(b => b.Metadata.Add(new AllowAnonymousAttribute()))`. L'app della demo non ha autenticazione, ma il punto va citato.
- `.ShortCircuit()` evita di eseguire il resto della pipeline.
- La compressione si controlla con le proprietà MSBuild `CompressionEnabled` e `CompressionExcludePatterns`.

**WithStaticAssets (MVC).** Firma: `ControllerActionEndpointConventionBuilder WithStaticAssets(this ControllerActionEndpointConventionBuilder builder, string manifestPath = default)` in `Microsoft.AspNetCore.Mvc.ViewFeatures`. Esiste da .NET 9. Aggiunge la `ResourceAssetCollection` come metadata degli endpoint MVC.
```csharp
app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")
   .WithStaticAssets();
```
La pagina non documenta due punti. Primo, se i tag helper `<link>`/`<script>` MVC riscrivono da soli gli URL con fingerprint grazie a questo metadata. Secondo, come `<script type="importmap"></script>` nel `_Layout` del template MVC .NET 9 interagisce con `asp-append-version`. Verificare su un progetto `dotnet new mvc` .NET 9.

**@Assets e ImportMap (Blazor).** `ComponentBase.Assets` restituisce l'URL con fingerprint di un asset: `<link rel="stylesheet" href="@Assets["app.css"]" />`. Va usato anche per lo stylesheet della CSS isolation (`@Assets["MyApp.styles.css"]`). `<ImportMap />` nel `<head>` di `App.razor` genera l'import map dagli asset. Si personalizza con `ImportMapDefinition`, che è costosa da creare: va messa in cache. Tranello: `<ImportMap />` emette uno `<script>` inline, quindi una CSP con `script-src` stretto lo blocca e serve SRI o un nonce. Nel passaggio `_Layout.cshtml` → `App.razor`/`MainLayout.razor` si sostituiscono `~/css/site.css` + `asp-append-version` con `@Assets["css/site.css"]`. La tilde `~` funziona solo in Razor view/page, non nei componenti.

**ExcludeFromInteractiveRouting.** Si applica su una pagina componente con `@attribute [ExcludeFromInteractiveRouting]`. La navigazione verso quella pagina esce dall'interactive routing e forza un full-page reload. `App.razor` viene ri-renderizzato dal server e può scegliere un render mode diverso.
```razor
<HeadOutlet @rendermode="@PageRenderMode" />
<Routes @rendermode="@PageRenderMode" />
@code {
    [CascadingParameter] private HttpContext HttpContext { get; set; } = default!;
    private IComponentRenderMode? PageRenderMode
        => HttpContext.AcceptsInteractiveRouting() ? InteractiveServer : null;
}
```
Limiti e tranelli:
- Serve solo con interattività globale. Se l'app è static SSR di default con isole per componente, come nel percorso del talk, non serve.
- La doc lo consiglia solo per pagine che devono leggere o scrivere cookie, cioè lavorare nel ciclo request/response. Forzare static SSR dove l'interattività funziona è "less efficient".
- Il render mode `null` non forza static SSR: eredita quello del parent. Qui funziona solo perché `App` è statico.
- Alternativa: leggere `HttpContext.GetEndpoint()?.Metadata`.
- In 8.0 e 9.0, durante static SSR il `<NotFound>` del Router non viene mostrato. Il 404 va gestito con il middleware, per esempio `UseStatusCodePagesWithRedirects`. È un gap chiuso dopo .NET 9: utile per la slide del trend.

**RendererInfo e AssignedRenderMode.** Proprietà di `ComponentBase`:
- `RendererInfo.Name` vale `"Static"`, `"Server"`, `"WebAssembly"` o `"WebView"`.
- `RendererInfo.IsInteractive` vale `false` in prerendering e in static SSR.
- `AssignedRenderMode` è `InteractiveServerRenderMode`, `InteractiveWebAssemblyRenderMode`, `InteractiveAutoRenderMode` oppure `null` (static SSR).

Pattern utili:
```razor
<button @onclick="Send" disabled="@(!RendererInfo.IsInteractive)">Send</button>

@if (AssignedRenderMode is null)
{
    <form action="/movies"><input name="titleFilter" /><input type="submit" /></form>
}
else
{
    <input @bind="titleFilter" /><button @onclick="FilterMovies">Search</button>
}
```
Tranello: `Name == "Server"` vale anche durante il prerendering. Per sapere se gli eventi funzionano si controlla `IsInteractive`, non `Name`. La doc mostra anche il pattern "form disabilitata con `<fieldset disabled>` finché `IsInteractive` non diventa vero", da usare insieme a `[SupplyParameterFromForm]`.

### Idee per la demo

- Tappa hosting / static asset: nel `Program.cs` dell'app MVC, dal vivo, si sostituisce `app.UseStaticFiles()` con `app.MapStaticAssets()` e si aggiunge `.WithStaticAssets()` a `MapControllerRoute`. Poi DevTools → Network: `Content-Encoding: br` dopo il publish, URL con fingerprint, `immutable`. Messaggio: "la prima riga di migrazione a Blazor migliora già MVC".
- Si mostrano `_Layout.cshtml` con `asp-append-version="true"` e `App.razor` con `@Assets["css/site.css"]` affiancati: stesso risultato, due sintassi, una sola pipeline.
- Tranello da raccontare: i file caricati a runtime (upload, immagini da DB salvate su disco) non stanno nel manifest. Per quelli resta `UseStaticFiles()`.
- Tappa form / isole: un componente di ricerca usa `AssignedRenderMode is null` per mostrare la `<form method="get">` classica in static SSR e la ricerca live quando diventa isola interattiva. È lo stesso codice nei due mondi.
- Il bottone "Salva" ha `disabled="@(!RendererInfo.IsInteractive)"`: mostra il prerendering senza spiegare la teoria.
- Tappa validazione client-side: con enhanced navigation, jQuery Unobtrusive Validation non si ri-aggancia ai form caricati. Si mostra il fix con `blazor.addEventListener("enhancednavigationend", () => $.validator.unobtrusive.parse(document))`. Lo snippet è nostro, non è nella doc: va provato.
- Tappa stato (TempData/Session): se si sceglie interattività globale, le pagine che usano cookie o Session vanno marcate `[ExcludeFromInteractiveRouting]`. Un esempio basta, poi si dice che col percorso "static SSR di default" non serve.
- Isole Interactive Server: si spegne il server per 5 secondi, si mostra la nuova reconnect UI e il refresh automatico quando il circuito è perso.
- Slide del trend, riga .NET 9: "Una pipeline di asset per MVC e Blazor (`MapStaticAssets`); mix static/interattivo per pagina (`[ExcludeFromInteractiveRouting]`); il componente sa dove gira (`RendererInfo`); reconnection più robusta; constructor injection". Gap ancora aperto in .NET 9: `<NotFound>` non funziona in static SSR.

### Escluse

Template MAUI Blazor Hybrid, auth state serialization (l'app non ha autenticazione), `KeyboardEventArgs.IsComposing`, client-side request streaming WASM, SignalR (tipi polimorfici, Activity, Native AOT), Minimal APIs (`TypedResults.InternalServerError`, `ProducesProblem` su group), OpenAPI built-in, OIDC/PAR, HTTP.sys auth flags, `HybridCache`, debug dei dizionari, analyzer ASP0026, metriche Kestrel, named pipe, opt-out delle metriche HTTP, eliminazione chiavi Data Protection, Keyed DI nel middleware, dev-cert su Linux.

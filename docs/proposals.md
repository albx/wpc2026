# Proposte per la demo

Confronto tra i possibili domini applicativi per la demo della sessione, considerando una durata di **50 minuti** (circa 35–40 minuti di demo effettiva).

La demo deve coprire tutte le tappe della migrazione da MVC a Blazor: layout, view che diventano componenti, routing, form e validazione, rendering statico server-side (SSR) e, infine, interattività.

## Tabella di confronto

| # | Dominio | Pro | Contro | Adatto a 50'? |
|---|---|---|---|---|
| 1 | **Gestione conferenze** | Il pubblico capisce subito il dominio, che rispecchia WPC stesso. Copre tutte le tappe: layout, agenda/dettaglio del talk (routing con parametri), form di feedback (validazione), "la mia agenda" (Session). | Rischio di gonfiare il dominio (speaker, sale, slot, track, iscrizioni). Servono quindi tagli netti. | ✅ Sì, con il perimetro limitato a talk, speaker, feedback e agenda personale |
| 2 | **Community meetup hub** | Più leggero della 1 e con poche entità (gruppi, eventi, RSVP). Il form RSVP con email permette di confrontare `[Remote]` con la validazione asincrona di .NET 11. "La mia città" è un uso credibile della Session. | Pagine più povere e meno effetto "meta" della 1. La validazione asincrona in static SSR scatta solo al submit, un limite da spiegare. | ✅ Sì, con un form più ricco della 1 |
| 3 | **Piattaforma streaming** | Visivamente accattivante e perfetta per l'interattività (watchlist, rating live). | Ha pochi form significativi, quindi la tappa form e validazione resta debole. Il focus scivola sulla UI e sui media invece che sulla migrazione. | ⚠️ Rischiosa: sbilanciata verso l'interattività |
| 4 | **Help desk / ticketing** | Tanti form, validazione e stati: ottimo per l'SSR statico e i form enhanced. È uno scenario enterprise credibile per chi ha app MVC. | Poco accattivante sul palco. Le logiche di workflow (stati, assegnazioni) portano via tempo. | ⚠️ Sì, ma meno coinvolgente |
| 5 | **Biblioteca / prestiti** | CRUD classico, zero tempo per spiegare il dominio. | Molto "visto e rivisto" e poco memorabile. Le regole di prestito aggiungono logica non pertinente al talk. | ✅ Sì, ma è poco distintivo |

## Superficie richiesta dalla scaletta

Requisiti derivati da [scaletta.md](scaletta.md). Qualunque dominio scegliamo deve offrire tutti questi elementi, ognuno legato a una tappa del talk e a un tag Git.

| # | Elemento dell'app MVC di partenza | Diventa in Blazor | Tappa / tag |
| --- | --- | --- | --- |
| S1 | Un componente piccolo da inserire in una view esistente e un'action che restituisce `RazorComponentResult` | Component Tag Helper, `RazorComponentResult`, prima `@page` | Atto 1 – `01-hosting` |
| S2 | `_Layout.cshtml` con navbar, `ViewData["Title"]`, section e `<environment>` per il banner di sviluppo | `App.razor` + `MainLayout.razor`, `<PageTitle>`, `<SectionOutlet>`, `<EnvironmentView>` | Atto 2a – `02-layout` |
| S3 | Un'entità "filo narrativo" con lista, dettaglio e un form, sempre sugli stessi URL | Le stesse pagine con `@page` | Atti 2b-2d |
| S4 | Una partial (o un View Component) per le righe figlie nel dettaglio | Componente con `[Parameter]` / `RenderFragment` | Atto 2b – `03-components` |
| S5 | Attribute route con vincoli (`{id:int}`), `RedirectToAction`, `NotFound()` | `@page` con vincoli, `NavigateTo`, `NavigationManager.NotFound()` | Atto 2c – `04-routing` |
| S6 | Form con DataAnnotations (`[Required]`, `[StringLength]`, `[Range]`, `[Display]`) e jQuery Unobtrusive Validation | `EditForm` + `[SupplyParameterFromForm]`, poi validazione client-side nativa | Atto 2d / Atto 3 – `05-forms`, `08-client-validation` |
| S7 | Messaggio flash in TempData dopo l'invio del form (PRG) | `[SupplyParameterFromTempData]` | Atto 3 – `06-tempdata` |
| S8 | Wizard in 3 passi con stato in Session | `[SupplyParameterFromSession]` | Atto 3 – `07-session` |
| S9 | Lista paginata e ordinabile a mano via query string | `QuickGrid` con stato nell'URL | Atto 3 – `09-quickgrid` (opzionale) |

Vincoli trasversali: il dominio va spiegato in 30 secondi, i dati vengono da EF Core su SQLite con seed e non serve autenticazione.

> **Decisione (27/10/2026)**: il dominio scelto è la **gestione conferenze** (soluzione 1). Sostituisce la "gestione ordini" della prima versione della scaletta. L'app di partenza è `src/Conference.Web`, al tag `00-mvc`. Il confronto tra `[Remote]` e la validazione asincrona della soluzione 2 resta un possibile extra per slide o hands-on, non per la demo dal vivo.

## Dettaglio delle soluzioni

### 1. Gestione conferenze

> Stato: **scelta** – è il dominio della demo.

**Idea**: il sito pubblico di una conferenza. I partecipanti consultano l'agenda, si costruiscono una "agenda personale" e lasciano un feedback sui talk. L'entità "filo narrativo" è il **Talk**. Non ci sono back-office, modifica dei talk o call for papers.

**Modello dati minimo**

- `Talk`: titolo, abstract, livello, track, speaker. L'entità si chiama `Talk` e non `Session`, per non confonderla con la Session HTTP della tappa S8.
- `Speaker`: nome, foto, azienda, bio.
- `Feedback`: talk, voto, commento, nome facoltativo, data.

**Dati di seed**: talk, speaker e feedback fittizi, tutti legati al mondo .NET (ad esempio "Minimal API in produzione", "EF Core senza segreti", "Blazor per chi viene da MVC"). Nessun riferimento a sessioni o persone reali.

**Mappatura sulla superficie**

| # | Nel dominio conferenze |
| --- | --- |
| S1 | Componente `TrackBadge` (o `RatingStars`) dentro la view Home MVC. `TalksController.Details` restituisce `RazorComponentResult<TalkDetails>`. |
| S2 | Layout del sito con navbar (Agenda, La mia agenda) e un banner "Ambiente di sviluppo – dati di test" nell'`<environment>`. |
| S3 | `/talks` (agenda), `/talks/{id:int}` (dettaglio con speaker e feedback ricevuti), `/talks/{id:int}/feedback` (form) e `/my-agenda`. |
| S4 | **View Component `SpeakerCard`**, riusato nell'agenda (una card per riga, dentro il `@foreach`) e nel dettaglio del talk. Vedi il paragrafo dedicato più sotto. |
| S5 | `/talks/999` mostra `NotFound()`. Dopo l'invio del feedback il redirect porta al dettaglio del talk. |
| S6 | **Form di feedback**: voto `[Required][Range(1, 5)]`, commento `[Required][StringLength(500, MinimumLength = 10)]`, nome `[StringLength(50)]` facoltativo, con `[Display]` su ogni campo. Il view model si riusa identico tra MVC e Blazor. |
| S7 | Flash "Grazie per il tuo feedback!" sul dettaglio dopo il redirect. Il nuovo feedback compare subito nell'elenco. |
| S8 | **La mia agenda**: vedi il paragrafo dedicato più sotto. |
| S9 | Agenda paginata e ordinabile per titolo, track e livello. |

**S4 – SpeakerCard: dal View Component al `RenderFragment`**

- **In MVC**: il View Component riceve lo `Speaker` già caricato, quindi non fa accessi ai dati e non c'è rischio di N+1. Ha due view, `Default.cshtml` (completa, nel dettaglio) e `Compact.cshtml` (nell'agenda), scelte con `View("Compact")`.
- **In Blazor**: un solo componente `SpeakerCard` con una parte fissa (foto, nome, azienda) e uno slot `ChildContent` facoltativo.
  - Nell'agenda: `<SpeakerCard Speaker="talk.Speaker" />`.
  - Nel dettaglio: `<SpeakerCard Speaker="talk.Speaker"><p>@talk.Speaker.Bio</p></SpeakerCard>`.
- **Il messaggio**: la variante "compatta" che in MVC richiedeva una seconda view sparisce grazie al `RenderFragment`. È la componibilità che partial e View Component non hanno mai avuto.
- **Trappola da citare a voce, senza mostrarla**: se il View Component caricasse lo speaker da un id, l'agenda farebbe una query per riga, e la versione Blazor erediterebbe lo stesso N+1.

**S8 – La mia agenda (stato in Session)**

- **In MVC**: ogni riga dell'agenda ha un piccolo form con il pulsante "★ Aggiungi". La POST legge `HttpContext.Session.GetString("my_agenda")`, deserializza la lista di id, aggiunge l'id, riserializza e fa redirect con un flash in TempData. La pagina `/my-agenda` mostra i talk scelti, ciascuno con il pulsante "Rimuovi".
- **In Blazor .NET 11**: `[SupplyParameterFromSession(Name = "my_agenda")] public List<int>? MyAgenda { get; set; }`. Sparisce la serializzazione manuale: è questo il "prima/dopo".
- **Demo (2')**:
  1. Si aggiungono due talk e si naviga.
  2. Si fa refresh: l'agenda c'è ancora, mentre il flash di TempData no. È la differenza tra i due store.
  3. Si apre una finestra in incognito: l'agenda è vuota, perché è per utente.
- **Momento didattico**: più form nella stessa pagina in static SSR richiedono un `FormName` univoco per riga.
- **Limite da dire ad alta voce**: è un'"agenda provvisoria senza login", che si perde dopo 20 minuti di inattività. In un'app reale finirebbe nel database.

**Pro**

- Tutto è pubblico e lato utente: il dominio si spiega in una frase.
- Un solo form (feedback), piccolo ma completo: `Required`, `Range` e `StringLength`.
- Il ciclo "dettaglio → feedback → redirect con flash → nuovo feedback visibile" è un PRG da manuale.
- `SpeakerCard` dà riuso e componibilità senza dover costruire una pagina speaker.
- "La mia agenda" è un caso d'uso naturale della Session e si mostra in 2 minuti.
- È un dominio "meta": il pubblico di WPC è dentro una conferenza e lo capisce senza spiegazioni.

**Contro e rischi**

- "La mia agenda" in Session è meno realistica di un wizard o di un carrello: va giustificata a voce.
- I form per riga in static SSR aggiungono markup.
- Il dominio invita a rami secondari (sale, slot, iscrizioni, pagina speaker) che vanno tagliati senza pietà.

**Cosa resta fuori**: autenticazione, back-office, modifica dei talk, call for papers, pagina speaker, gestione di sale e slot, iscrizioni, upload, moderazione dei feedback, interattività (`InteractiveServer`).

**Decisioni prese**

- Il form di feedback sostituisce la modifica del talk.
- La partial migrata in S4 è il View Component `SpeakerCard`, con slot `RenderFragment` invece di un parametro `Compact` o di un "view more".
- La tappa Session usa "La mia agenda"; la call for papers è eliminata.
- L'entità si chiama `Talk`.
- I dati di seed sono fittizi e legati al mondo .NET.

### 2. Community meetup hub

> Stato: **scartata** – resta come riferimento per il confronto tra `[Remote]` e validazione asincrona.

**Idea**: il portale delle community tecniche locali, in stile Meetup. Gli utenti consultano i prossimi eventi, vedono il gruppo che li organizza e si iscrivono (RSVP). L'entità "filo narrativo" è l'**Evento**. Non c'è back-office: gruppi ed eventi arrivano dal seed.

**Modello dati minimo**

- `Group`: nome, città, logo, descrizione (ad esempio "DotNet Torino", "Azure Meetup Bologna").
- `Event`: titolo, descrizione, data, luogo, gruppo.
- `Rsvp`: evento, nome, email, numero di ospiti, data.

**Dati di seed**: gruppi ed eventi fittizi legati al mondo .NET, con date successive alla conferenza (fine novembre 2026). Per l'hands-on, che resta disponibile anche dopo il talk, conviene usare date fisse nel 2027 o calcolarle rispetto a `DateTime.Today`.

**Mappatura sulla superficie**

| # | Nel dominio meetup |
| --- | --- |
| S1 | Componente `RsvpCount` (badge "12 iscritti") dentro la view Home MVC. `EventsController.Details` restituisce `RazorComponentResult<EventDetails>`. |
| S2 | Layout con navbar (Eventi, La mia città) e un banner "Ambiente di sviluppo – dati di test" nell'`<environment>`. |
| S3 | `/events` (prossimi eventi), `/events/{id:int}` (dettaglio con gruppo e numero di iscritti) e `/events/{id:int}/rsvp` (form). |
| S4 | **View Component `GroupCard`**, riusato nell'elenco eventi (logo e nome) e nel dettaglio, dove lo slot `ChildContent` riceve la descrizione del gruppo. Stesso schema di `SpeakerCard` nella soluzione 1. |
| S5 | `/events/999` mostra `NotFound()`. Dopo l'RSVP il redirect porta al dettaglio dell'evento. |
| S6 | **Form di RSVP**: nome `[Required][StringLength(50)]`, email `[Required][EmailAddress]`, ospiti `[Range(0, 2)]`, con `[Display]` su ogni campo. Più la regola asincrona "email già iscritta a questo evento" (vedi sotto). |
| S7 | Flash "Iscrizione confermata, ti aspettiamo!" sul dettaglio dopo il redirect. Il badge degli iscritti si aggiorna. |
| S8 | **La mia città**: preferenza salvata in Session (vedi sotto). |
| S9 | Elenco eventi paginato e ordinabile per data, gruppo e città, con stato nell'URL. |

**S6 – Email già iscritta: da `[Remote]` alla validazione asincrona di .NET 11**

- **In MVC**: `[Remote(action: "CheckEmail", controller: "Rsvp", AdditionalFields = "EventId")]` sulla proprietà `Email`. jQuery Validate chiama l'action via AJAX **mentre l'utente compila il form** (on blur) e mostra subito l'errore.
- **In Blazor .NET 11 (static SSR)**: la stessa regola diventa un `AsyncValidationAttribute` (oppure `IAsyncValidatableObject` sul model), eseguito da `DataAnnotationsValidator`. L'`EditForm` attende i validatori asincroni **al submit**.

> ⚠️ **Da evidenziare sul palco: non è una sostituzione 1:1.**
> - In static SSR la validazione client-side di .NET 11 applica nel browser solo le regole sincrone (`Required`, `EmailAddress`, `Range`...). La regola asincrona richiede un lookup nel database, quindi gira **solo al submit**, con un round-trip.
> - Il controllo "mentre scrivi" di `[Remote]` si perde. In Blazor si ottiene solo con un render mode interattivo (`EditContext.RegisterAsyncFieldValidator` su `OnFieldChanged`, con `IsValidationPending` per il "Verifica in corso..."), che però accende un circuito.
> - Messaggio: la regola si scrive una volta sola sul model, ma l'esperienza utente cambia. Chi dipende molto da `[Remote]` deve valutarlo nella decisione "quando migrare".

**S8 – La mia città (preferenza in Session)**

- **Idea**: l'utente sceglie una volta "la mia città" (ad esempio Milano) e la scelta diventa il filtro predefinito dell'elenco eventi per tutta la navigazione.
- **Distinzione chiave**: la **preferenza** sta in Session, mentre i **filtri espliciti**, la pagina e l'ordinamento restano nell'URL (coerente con QuickGrid in .NET 11). Così i link restano condivisibili e il tasto "indietro" funziona.
- **In MVC**: una POST salva `HttpContext.Session.SetString("my_city", city)`; l'action dell'elenco la legge come valore predefinito quando la query string non specifica una città.
- **In Blazor .NET 11**: `[SupplyParameterFromSession(Name = "my_city")] public string? MyCity { get; set; }`.
- **Demo (2')**:
  1. Si sceglie "Milano" e l'elenco si filtra.
  2. Si naviga e si torna all'elenco: il filtro è ancora lì, a differenza del flash di TempData.
  3. Si apre un link condiviso con `?city=Torino`: vince l'URL.
  4. Si apre una finestra in incognito: nessuna preferenza.
- **Momento didattico**: "URL o Session: quando usare cosa". Ciò che deve essere condivisibile va nell'URL, ciò che è personale va in Session.

**Pro**

- Il form di RSVP è più ricco del feedback della soluzione 1: `EmailAddress`, `Range` e una regola asincrona.
- Il confronto tra `[Remote]` e la validazione asincrona di .NET 11 è un argomento concreto e onesto per chi viene da MVC con jQuery Validate.
- "La mia città" è un uso credibile della Session e chiarisce la differenza con lo stato nell'URL.
- Gran parte del pubblico di WPC frequenta o organizza user group: il dominio è familiare.
- Più semplice da realizzare: nessuna relazione molti-a-molti, solo gruppo → evento → RSVP.

**Contro e rischi**

- **È una "conferenza light"**: pagine più povere (data e luogo invece di abstract e speaker) e meno effetto "meta".
- La regola asincrona introduce un limite di static SSR da spiegare: aggiunge valore, ma anche tempo nell'Atto 3.
- L'email nel form può attirare domande su privacy e conferme via mail, che sono fuori tema.
- Il precedente tra filtro da URL e preferenza in Session va spiegato bene, altrimenti sembra un bug.

**Cosa resta fuori**: autenticazione, back-office, creazione di gruppi ed eventi, capienza e lista d'attesa, cancellazione dell'RSVP, invio di email, mappe, interattività (`InteractiveServer`).

**Decisioni prese**

- Niente capienza: la regola di business è "email già iscritta", implementata con la validazione asincrona.
- La validazione asincrona si mostra in static SSR (solo al submit), evidenziando la differenza con `[Remote]`.
- La tappa Session usa "La mia città" come preferenza; filtri, pagina e ordinamento restano nell'URL.
- La partial migrata in S4 è il View Component `GroupCard`, con slot `RenderFragment`.
- Le date degli eventi sono successive alla conferenza.

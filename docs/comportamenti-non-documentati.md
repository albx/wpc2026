# Comportamenti non documentati trovati durante la migrazione

Documento da rivedere (Alberto). Raccoglie quello che abbiamo visto succedere migrando Contoso Conf da MVC a Blazor e che la documentazione di Microsoft Learn non dice, o dice solo in parte. Per ogni punto ci sono il comportamento, come riprodurlo, l'impatto, cosa abbiamo fatto nell'app e il tag in cui si vede.

Tutto è stato provato con l'SDK `11.0.100-rc.3.26522.148` e il runtime RC3, salvo dove è indicato RC2. Le prove sono richieste HTTP con `curl` e, per il JavaScript, un browser pilotato con Playwright. Non abbiamo letto il codice sorgente del framework: le spiegazioni sul "perché" sono deduzioni dal comportamento e vanno prese come tali.

Legenda dello stato:

- **Non documentato**: non abbiamo trovato niente nella documentazione.
- **Parziale**: la documentazione descrive il meccanismo, ma non la conseguenza che abbiamo visto.
- **Da segnalare**: secondo noi è un bug e vale la pena aprire una issue su `dotnet/aspnetcore`.

## Riepilogo

| # | Comportamento | Stato | Impatto | Tag |
| --- | --- | --- | --- | --- |
| 1 | TempData di MVC e di Blazor sono due store separati | Non documentato | Messaggi flash persi o mostrati in ritardo durante la transizione | `06-tempdata` |
| 2 | `[SupplyParameterFromTempData]` riscrive la proprietà a fine richiesta, anche se è `null` | Parziale | Un flash scritto da una pagina sparisce senza errori | `06-tempdata` |
| 3 | Due componenti non possono legarsi alla stessa chiave di TempData | Non documentato | Eccezione a runtime | `06-tempdata` |
| 4 | Session condivisa, ma Blazor usa una busta JSON `{ type, value }` e sovrascrive con `null` quello che non sa leggere | Non documentato | Perdita di dati in Session | `07-session` |
| 5 | La validazione client-side ignora `FieldCssClassProvider` | Non documentato | Stile degli errori diverso tra server e browser | `08-client-validation` |
| 6 | Enhanced navigation verso una pagina MVC: due richieste e un warning in console | Parziale | Una richiesta in più per ogni link verso MVC | `08-client-validation` |
| 7 | Un form con `@formname` dentro le righe di QuickGrid manda in errore il renderer | Da segnalare | 500 su ogni pagina della griglia diversa dalla prima | `09-quickgrid` |
| 8 | QuickGrid: il valore di `sort` nell'URL è il `Title` della colonna; "Page X of Y" non si traduce | Parziale | URL che cambiano con la lingua; testo in inglese | `09-quickgrid` |
| 9 | Nuovo analyzer `BL0008` con i pacchetti RC3 | Non documentato | Warning nuovi passando da RC2 a RC3 | `05-forms` |
| 10 | Leggere il TempData di MVC da un componente richiede `Save()` a mano | Non documentato | Il messaggio ricompare alla richiesta dopo | `04-routing` |
| 11 | `<AntiforgeryToken />` in un componente è accettato da `[ValidateAntiForgeryToken]` di MVC | Non documentato (positivo) | Si migra il markup di un form senza toccare il controller | `03-components` |
| 12 | `NavLink` dentro una view MVC evidenzia la voce attiva | Non documentato (positivo) | Una sola navbar per i due layout | `02-layout` |

Più una sezione finale con cose **documentate ma facili da mancare** in una migrazione fatta a mano.

---

## 1. TempData di MVC e di Blazor sono due store separati

**Comportamento.** MVC salva TempData nel cookie `.AspNetCore.Mvc.CookieTempDataProvider`, Blazor (.NET 11) nel cookie `.AspNetCore.Components.TempData`. I valori non passano da uno all'altro: `TempData["Flash"]` scritto da un controller non arriva a `ITempData` o a `[SupplyParameterFromTempData]` in un componente, e viceversa. Il valore però non si perde: resta nel suo cookie finché non lo legge qualcuno dello stesso mondo.

**Come riprodurlo.** Un controller MVC scrive `TempData["Flash"]` e fa redirect a una pagina Blazor che legge la chiave `Flash`: la pagina non la vede. Navigando poi su una pagina MVC, il messaggio compare lì, in ritardo. Lo stesso succede nell'altro verso.

**Impatto.** In un'app ibrida il Post-Redirect-Get si rompe ogni volta che chi scrive e chi legge stanno in mondi diversi. Il sintomo confonde: il messaggio non sparisce, compare una pagina dopo.

**Cosa abbiamo fatto.** Finché un controller scriveva TempData, `FlashMessage.razor` leggeva entrambi gli store: prima `ITempData`, poi il TempData di MVC con `ITempDataDictionaryFactory` (vedi il punto 10). Il ponte è stato tolto in `09-quickgrid`, quando non è rimasto nessun controller che scrive.

**Cosa dice la documentazione.** Che TempData in Blazor usa un cookie dedicato, con le opzioni in `RazorComponentsServiceOptions.TempDataCookie`. Non dice niente sulla convivenza con MVC.

## 2. `[SupplyParameterFromTempData]` riscrive la proprietà a fine richiesta, anche se è `null`

**Comportamento.** A fine richiesta il valore corrente della proprietà viene salvato in TempData sotto la sua chiave, anche quando è `null`, e prende il posto di quello che c'era. Un componente del layout viene renderizzato anche durante il POST di un form. Se quel componente ha `[SupplyParameterFromTempData] public string? Flash`, durante il POST la sua proprietà vale `null`. Intanto la pagina scrive `Flash = "Grazie…"` (con l'attributo o con `ITempData`), ma a fine richiesta il `null` del layout sovrascrive il messaggio.

**Come riprodurlo.** In `06-tempdata` mettere in `FlashMessage.razor` (nel layout) `[SupplyParameterFromTempData] public string? Flash` al posto di `ITempData.Get`. Nella pagina del form scrivere il messaggio tramite `ITempData`. Dopo il redirect il flash non compare, il log non riporta errori e il cookie viene scritto lo stesso.

**Impatto.** Perdita silenziosa del messaggio. È il caso più naturale da scrivere: un componente "flash" nel layout con l'attributo.

**Cosa abbiamo fatto.** La regola che seguiamo: l'attributo lo usa chi scrive (la pagina del form), mentre chi legge in un componente condiviso usa `[CascadingParameter] ITempData` e `Get("Flash")`. `Get` legge e marca la chiave per la cancellazione, come in MVC.

**Cosa dice la documentazione.** Le fonti secondarie consigliano di azzerare la proprietà dopo averla letta, per evitare che il messaggio ricompaia. Non dicono che la riscrittura avviene anche con `null`, né che un componente renderizzato durante il POST può cancellare il valore scritto da un altro.

## 3. Due componenti non possono legarsi alla stessa chiave di TempData

**Comportamento.** Se due componenti renderizzati nella stessa richiesta hanno `[SupplyParameterFromTempData]` sulla stessa chiave, la seconda sottoscrizione lancia:

```
System.InvalidOperationException: A callback is already registered for the TempData key 'Flash'.
Multiple components cannot use the same TempData key for multiple [SupplyParameterFromTempData] attributes.
```

**Come riprodurlo.** Mettere l'attributo sulla chiave `Flash` sia nella pagina del form sia in `FlashMessage.razor` nel layout, poi aprire la pagina del form. La GET va in errore.

**Impatto.** Errore a runtime, non in build. Si scopre aprendo la pagina.

**Cosa abbiamo fatto.** Ci si arriva solo con il pattern del punto 2. Con "attributo per chi scrive, `ITempData` per chi legge" non succede.

**Cosa dice la documentazione.** Non abbiamo trovato riferimenti a questo limite.

## 4. Session condivisa, ma con un formato diverso: Blazor sovrascrive con `null` quello che non sa leggere

**Comportamento.** MVC e Blazor usano la stessa `ISession`: stesso middleware, stesse chiavi. `[SupplyParameterFromSession]` però non salva il valore così com'è: lo salva in una busta JSON.

```json
{"type":"System.Collections.Generic.List`1[System.Int32]","value":[3,5]}
```

Se la chiave contiene un valore scritto da MVC in un altro formato (per noi `[3,5]`, scritto con `session.SetString(key, JsonSerializer.Serialize(list))`), Blazor non riesce a deserializzarlo. Logga solo un warning:

```
warn: Microsoft.AspNetCore.Components.Endpoints.SessionCascadingValueSupplier[2]
      Deserialization of the element from session failed.
```

La proprietà resta `null`, e a fine richiesta quel `null` viene salvato in Session al posto del valore originale.

**Come riprodurlo.** In `07-session` riportare `Infrastructure/MyAgendaSession.cs` al formato originale (lista serializzata senza busta). Aggiungere due talk all'agenda dal controller MVC e aprire `/my-agenda`: la pagina è vuota. Tornare sulla lista MVC: anche lì l'agenda non c'è più.

**Impatto.** Perdita di dati in Session, senza eccezioni. È il punto più pericoloso di tutta la migrazione: basta che una pagina Blazor legga una chiave scritta da MVC.

**Cosa abbiamo fatto.** Per tutto il tempo in cui un controller scriveva la chiave `my_agenda`, `MyAgendaSession` ha scritto e letto la stessa busta di Blazor. Il nome del tipo lo dà `typeof(List<int>).ToString()`. Il file è stato cancellato in `09-quickgrid`, quando non è rimasto nessun controller.

**Cosa dice la documentazione.** Elenca i tipi supportati e dice che la serializzazione usa System.Text.Json. Non descrive la busta, non dice che i valori sono condivisi con `HttpContext.Session` e non dice che un valore illeggibile viene sovrascritto.

## 5. La validazione client-side ignora `FieldCssClassProvider`

**Comportamento.** Dopo un POST, le classi che il server mette sui campi con errori sono quelle restituite dal `FieldCssClassProvider` impostato sull'`EditContext`: per noi `is-invalid`, la classe di Bootstrap. La validazione client-side di .NET 11 invece applica sempre le classi di Blazor, `invalid`, `valid` e `modified`, e il provider non lo considera.

**Come riprodurlo.** In `08-client-validation` rimettere il `BootstrapFieldCssClassProvider` di `05-forms` e togliere la regola `.invalid` da `site.css`. Uscendo da un campo vuoto il messaggio compare, ma il bordo rosso no: il campo ha classe `form-control modified invalid`. Gli errori arrivati dal server invece hanno `is-invalid`.

**Impatto.** Lo stesso errore ha un aspetto diverso a seconda che l'abbia trovato il browser o il server.

**Cosa abbiamo fatto.** Abbiamo tolto il provider e dato l'aspetto di Bootstrap alle classi di Blazor con una regola CSS su `.form-control.invalid` e `.form-select.invalid`. La regola vale sia per gli errori del server sia per quelli del browser.

**Cosa dice la documentazione.** Elenca le classi CSS della validazione client-side. Non dice che `FieldCssClassProvider` non viene applicato.

## 6. Enhanced navigation verso una pagina MVC: due richieste e un warning

**Comportamento.** Con `blazor.web.js` caricato, un link da una pagina Blazor verso una pagina servita da MVC prima tenta un fetch (enhanced navigation). Poi scrive in console:

```
Enhanced navigation failed for destination http://localhost:5048/talks. Falling back to full page load.
```

e ricarica la pagina. La pagina MVC si vede correttamente, ma con una richiesta in più.

**Come riprodurlo.** In `08-client-validation` aprire `/talks/4` (Blazor) e cliccare "Agenda" nella navbar (`/talks`, ancora MVC). Nella tab Network compaiono due GET a `/talks`.

**Impatto.** Una richiesta in più per ogni link verso una pagina MVC, finché la transizione non è finita, più un warning in console che spaventa.

**Cosa abbiamo fatto.** Niente nel codice: è documentato in scaletta. La soluzione è `data-enhance-nav="false"` sui link verso le pagine MVC.

**Cosa dice la documentazione.** Dice che, se la destinazione non è un endpoint Blazor, l'enhanced navigation ricade su un caricamento completo. Non dice che la prima richiesta viene comunque fatta.

## 7. Un form con `@formname` dentro le righe di QuickGrid manda in errore il renderer

**Comportamento.** Se una colonna di QuickGrid contiene un form con `@formname` (per noi un "★ Aggiungi" per riga, `@formname="agenda-add-{id}"`), la prima pagina della griglia funziona. Su ogni altra pagina, o con un ordinamento diverso da quello iniziale, la richiesta finisce in errore 500:

```
System.ArgumentException: The renderer does not have a component with ID 45.
   at Microsoft.AspNetCore.Components.RenderTree.Renderer.GetRequiredComponentState(Int32 componentId)
   at Microsoft.AspNetCore.Components.HtmlRendering.Infrastructure.StaticHtmlRenderer.FindFormMappingContext(Int32 forComponentId)
   at Microsoft.AspNetCore.Components.HtmlRendering.Infrastructure.StaticHtmlRenderer.TryCreateScopeQualifiedEventName(...)
   at Microsoft.AspNetCore.Components.Endpoints.EndpointHtmlRenderer.ProcessNamedSubmitEventAdditions(...)
```

Il motivo, dedotto dal comportamento: la griglia renderizza prima le righe dello stato iniziale e poi, quando legge pagina e ordinamento dall'URL, le sostituisce. I componenti con il form vengono eliminati, ma il renderer cerca ancora il contesto dei loro form con nome.

**Come riprodurlo.** In `09-quickgrid` rimettere in `AgendaButton.razor` un `<form method="post" @formname="@($"agenda-add-{TalkId}")" @onsubmit="...">` e usare il componente in una `TemplateColumn`. `GET /talks` risponde 200, `GET /talks?page=2` risponde 500.

**Impatto.** Le pagine della griglia oltre la prima non si aprono. Un form per riga è il pattern più naturale, ed è quello che si usava in MVC.

**Cosa abbiamo fatto.** Un solo form attorno alla griglia, con `@formname="agenda-add"`, e un `<button name="AgendaTalkId" value="@id">` per riga. L'id arriva alla pagina con `[SupplyParameterFromForm(FormName = "agenda-add")] public int? AgendaTalkId`.

**Da segnalare.** Secondo noi è un bug di `EndpointHtmlRenderer`/QuickGrid in static SSR. Prima di aprire la issue va preparata una riproduzione minima, cioè una QuickGrid con un form per riga e `?page=2`.

## 8. QuickGrid: valori di `sort` nell'URL e testo del paginatore

**Comportamento.** In .NET 11 QuickGrid salva lo stato nell'URL (`?page=2&sort=Track&direction=desc`). Il valore di `sort` è il `Title` della colonna, quindi con titoli in italiano diventa `sort=Titolo` o `sort=Livello`. `QueryParameterNameOptions` permette di rinominare i parametri (`sort`, `direction`, `page`), ma non i valori. Inoltre `Paginator` permette di personalizzare solo il riepilogo (`SummaryTemplate`): la scritta "Page 2 of 3" resta in inglese.

**Impatto.** Gli URL della lista cambiano rispetto a MVC (`sort=track&dir=desc`) e cambierebbero di nuovo se si traducessero i titoli delle colonne. Nell'interfaccia resta un testo in inglese.

**Cosa abbiamo fatto.** Abbiamo accettato il cambio della query string: il percorso `/talks` resta uguale. Il riepilogo è tradotto con `SummaryTemplate`, "Page 2 of 3" no.

**Cosa dice la documentazione.** Descrive i parametri e `QueryParameterNameOptions`. Il fatto che il valore sia il titolo visibile della colonna si capisce dagli esempi, ma non c'è un avvertimento sugli effetti della localizzazione.

## 9. Nuovo analyzer `BL0008` con i pacchetti RC3

**Comportamento.** Passando i pacchetti da RC2 a RC3 compare un warning che con RC2 non c'era:

```
warning BL0008: Property 'TalkFeedback.Input' has [SupplyParameterFromForm] and a property initializer.
This can be overwritten with null during form posts.
```

Scatta su `[SupplyParameterFromForm] private FeedbackInputModel Input { get; set; } = new();`.

**Impatto.** Nuovi warning dopo l'aggiornamento. Il pattern con l'inizializzatore è molto diffuso negli esempi in rete.

**Cosa abbiamo fatto.** Abbiamo seguito il pattern della documentazione: proprietà nullable senza inizializzatore, `Input ??= new();` in `OnInitializedAsync` e `Input!.` nel markup. La correzione è applicata a tutti i passi da `05-forms` in poi.

**Cosa dice la documentazione.** Gli esempi di Learn usano già il pattern nullable. L'analyzer non compare nelle release notes che abbiamo letto: va verificato se è citato nella pagina dei diagnostici di Blazor.

## 10. Leggere il TempData di MVC da un componente richiede `Save()` a mano

**Comportamento.** In un componente il TempData di MVC si raggiunge con `ITempDataDictionaryFactory.GetTempData(HttpContext)`. Leggere una chiave la marca per la cancellazione, ma in MVC chi poi salva davvero è il filtro `SaveTempDataFilter` a fine action. In una pagina Blazor quel filtro non c'è, quindi va chiamato `tempData.Save()` dopo la lettura.

**Impatto.** Senza `Save()`, ci aspettiamo che il messaggio ricompaia alla richiesta successiva. **Attenzione:** noi abbiamo sempre chiamato `Save()`, quindi la versione senza non l'abbiamo provata. Da verificare prima di portarlo sul palco.

**Cosa abbiamo fatto.** `FlashMessage.razor` in `04-routing` e in `06`–`08` chiama `Save()` subito dopo la lettura.

## 11. `<AntiforgeryToken />` in un componente è accettato da MVC (positivo, verificato su RC2)

**Comportamento.** Il token emesso da `<AntiforgeryToken />` dentro un componente Blazor viene accettato da un'action MVC con `[ValidateAntiForgeryToken]`. Vale anche quando il componente è ospitato in una view MVC con il Component Tag Helper.

**Impatto.** Durante la transizione si può spostare il markup di un form in un componente e lasciare il POST al controller.

**Dove.** `03-components`: `AgendaButton.razor` posta a `MyAgendaController.Add`.

## 12. `NavLink` dentro una view MVC evidenzia la voce attiva (positivo, verificato su RC2)

**Comportamento.** `NavBar.razor`, con dei `NavLink`, inserita in `_Layout.cshtml` con `<component type="typeof(NavBar)" render-mode="Static" />`, aggiunge la classe `active` alla voce giusta anche sulle pagine MVC.

**Impatto.** Una sola navbar per i due layout durante tutta la transizione.

**Dove.** `02-layout`.

---

## Documentato, ma facile da mancare in una migrazione fatta a mano

- **`BlazorDisableThrowNavigationException`.** Il template Blazor lo imposta a `true`. Un'app MVC migrata a mano non ce l'ha, e allora `NavigationManager.NavigateTo` in static SSR lancia `NavigationException` invece di fare un redirect. Lo abbiamo aggiunto al `.csproj` in `05-forms`.
- **`UseAntiforgery()`.** In .NET 11 è opzionale, ma senza la chiamata i form Blazor non emettono più il token. Nell'app ibrida va tenuto.
- **`Conference.Web.styles.css`.** Se l'app non ha CSS isolato il bundle non viene generato e il link risponde 404. Noi l'avevamo tolto in `02-layout` per questo motivo. QuickGrid porta il suo CSS isolato, quindi in `09-quickgrid` il link va rimesso, altrimenti la griglia esce senza stile.
- **CSS isolato del layout MVC.** `_Layout.cshtml.css` (il footer del template MVC) non si applica a `MainLayout.razor`. In `02-layout` la regola è passata in `site.css`.
- **`RazorComponentResult`.** Rende solo il componente, senza `App.razor` né layout, quindi senza CSS. Lo usiamo apposta come momento didattico nel commit intermedio di `01-hosting`.
- **Link MVC verso un'action cancellata.** `asp-action="Details"` genera un `href` vuoto senza errori, e `RedirectToAction(nameof(Details))` lancia un'eccezione a runtime. Il compilatore non si accorge di nessuno dei due. In `04-routing` diventano URL scritti a mano.
- **Nomi dei campi.** `EditForm` con `[SupplyParameterFromForm] Input` produce campi `Input.Rating`, `Input.Comment` e così via, gli stessi di `asp-for` con `[FromForm(Name = "Input")]`. Utile se qualcosa fuori dall'app posta sullo stesso form.

## Cosa resta da fare

- Preparare una riproduzione minima del punto 7 e aprire la issue su `dotnet/aspnetcore`.
- Verificare il punto 10 senza `Save()`.
- Ricontrollare tutti i punti sull'SDK GA prima del talk: alcuni potrebbero essere già corretti o documentati.

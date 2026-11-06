---
layout: section
---

# Chi di voi ha un'app MVC in produzione?

<!--
[Fabio] Alzata di mano. Chiedere anche: "e chi ha pensato di portarla su Blazor?". Da qui: quanto sono parenti davvero.
-->

---
---

# Ti serve interattività. E adesso?

<div class="compare">
<div v-click>

### Butti via tutto

Riscrivi l'app da zero, anche quello che già funziona.

</div>
<div v-click>

### Tiri dentro JavaScript

Un altro linguaggio e un altro stack da tenere in piedi accanto alle view.

</div>
</div>

<p class="punch big" v-click>Non serve, perché MVC e Blazor sono molto più vicini di quanto sembra.</p>

<!--
Il problema di chi ha un'app MVC: appena serve interattività, le strade sembrano solo queste due. Nessuna delle due è obbligatoria, e adesso vediamo perché: apriamo il cofano.
-->

---
---

# Sembra roba da MVC: le route

<div class="versus">
<div>

**MVC**

```csharp
[Route("talks/{id:int}")]
public IActionResult Details(int id)
{
    // ...
}
```

</div>
<div v-click>

**Blazor**

```razor
@page "/talks/{id:int}"

@code {
    [Parameter] public int Id { get; set; }
}
```

</div>
</div>

<p class="verdict" v-click>I vincoli nell'URL si scrivono uguali. L'attributo è un tipo diverso, ma alla fine l'endpoint è lo stesso <code>RouteEndpoint</code>.</p>

<!--
Si parte da una pagina MVC e la si smonta pezzo per pezzo. Domanda a ogni slide: quanto è davvero diverso?
@page viene compilato in un attributo [Route], ma è Components.RouteAttribute, non Mvc.RouteAttribute. Non dire "è lo stesso attributo". Il punto in comune è il RouteEndpoint.
Durante la convivenza: attribute route e @page sullo stesso URL danno un 500; con una route convenzionale vince la pagina, in silenzio.
-->

---
---

# Sembra roba da MVC: sicurezza e servizi

<div class="versus">
<div>

**MVC**

```csharp
[Authorize]
public class TalksController : Controller
```

```razor
@inject ITalkService Talks
```

</div>
<div v-click>

**Blazor**

```razor
@attribute [Authorize]

@inject ITalkService Talks
```

</div>
</div>

<p class="verdict" v-click><code>[Authorize]</code> è proprio la stessa classe e passa dallo stesso middleware. Anche il container di DI è lo stesso.</p>

<!--
Una pagina con [Authorize] senza login fa lo stesso redirect di MVC: provato su .NET 11 RC3. Non serve codice dedicato: gli attributi della pagina diventano metadata dell'endpoint e li legge l'AuthorizationMiddleware.
Anche HttpContext è lo stesso tipo: in MVC è una proprietà del controller, in Blazor un parametro a cascata.
@inject è la stessa direttiva, anche se il compilatore genera attributi diversi ([RazorInject] e [Inject]).
-->

---
---

# Sembra roba da MVC: Razor

<div class="versus">
<div>

**MVC** · `Index.cshtml`

```razor
@model TalkListViewModel

@foreach (var talk in Model.Talks)
{
    <li>@talk.Title</li>
}
```

</div>
<div v-click>

**Blazor** · `TalkList.razor`

```razor
@foreach (var talk in Talks)
{
    <li>@talk.Title</li>
}

@code {
    [Parameter]
    public List<Talk> Talks { get; set; } = [];
}
```

</div>
</div>

<p class="verdict" v-click>Il linguaggio è lo stesso e il compilatore pure. Cambia da dove arrivano i dati, e <code>_ViewImports.cshtml</code> diventa <code>_Imports.razor</code>.</p>

<!--
Il markup si copia quasi riga per riga. Entrambi i tipi di file passano dallo stesso compilatore Razor (RazorSourceGenerator), nella stessa DLL.
Attenzione: @Html e @Url in un .razor non compilano. Nei .cshtml sono @inject aggiunti in automatico dal compilatore, nei .razor no.
-->

---
---

# Sembra roba da MVC: la validazione

```csharp
public class FeedbackModel
{
    [Required]
    [StringLength(500, MinimumLength = 10)]
    [Display(Name = "Commento")]
    public string? Comment { get; set; }
}
```

<p class="verdict" v-click>Il ViewModel resta identico, attributi compresi. Cambia chi lo valida.</p>

<div class="compare tight" v-click>
<div>

In MVC c'è `ModelState`, e nel browser jQuery Unobtrusive Validation.

</div>
<div>

In Blazor c'è `EditContext`, e nel browser la validazione nativa di .NET 11.

</div>
</div>

<!--
Cambia il motore, non il modello. Anche il binding del form è separato: IModelBinder in MVC, FormDataMapper in Blazor, lo stesso delle Minimal API.
Nome dei campi: EditForm genera name="Model.Name", asp-for genera name="Name". Un client esterno che fa POST verso un URL migrato si rompe.
-->

---
---

# Sembra roba da MVC: le partial

<div class="versus">
<div>

**MVC**

```razor
<partial name="_SpeakerCard"
         model="talk.Speaker" />
```

```razor
@* _SpeakerCard.cshtml *@
@model Speaker

<h3>@Model.Name</h3>
```

</div>
<div v-click>

**Blazor**

```razor
<SpeakerCard Speaker="talk.Speaker" />
```

```razor
@* SpeakerCard.razor *@
<h3>@Speaker.Name</h3>

@code {
    [Parameter]
    public Speaker Speaker { get; set; }
}
```

</div>
</div>

<p class="verdict" v-click>L'idea è la stessa, con una cosa in più: a un componente puoi passare anche del contenuto.</p>

<!--
Il guadagno vero: con ChildContent la variante "compatta" che in MVC richiedeva una seconda view diventa un solo componente con uno slot.
-->

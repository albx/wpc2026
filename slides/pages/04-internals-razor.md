---
---

# Allora cosa cambia davvero?

<div class="morph">
<div>

**Un file solo**

```razor
@functions {
    string name = "WPC";
}

<h1 class="title">Ciao @name</h1>
<ul>
    <li>statico</li>
</ul>
@if (name.Length > 2)
{
    <p>lungo</p>
}
```

</div>
<div class="morph-side">
  <p><code>Hello.cshtml</code></p>
  <p class="eq">=</p>
  <p><code>Hello.razor</code></p>
  <p class="morph-question" v-click>Lo compiliamo due volte.<br>Che C# ne esce?</p>
</div>
</div>

<!--
Domanda: se è tutto così simile, cosa cambia davvero? Prendiamo un file e lo salviamo due volte, identico byte per byte: una come view e una come componente.

Come abbiamo ottenuto l'output, per chi vuole rifarlo:
1. dotnet new mvc -n Probe
2. Stesso contenuto in Views/Home/Hello.cshtml e Components/Hello.razor. Si usa @functions perché vale in entrambi, @code solo nei .razor.
3. dotnet build -p:EmitCompilerGeneratedFiles=true
4. find obj -name 'Hello_*.g.cs'
Escono Hello_cshtml.g.cs, Hello_razor.g.cs e, da .NET 11, Hello_razor.decl.g.cs con il contenuto di @functions.
-->

---
clicks: 4
---

# Stesso file, due C#

<div class="two-code">
<div>

**La view scrive testo**

```csharp {all|4-6|6|7-10|all}{at:0}
// Views_Home_Hello : RazorPage<dynamic>
public async override Task ExecuteAsync()
{
  WriteLiteral("\n<h1 class=\"title\">Ciao ");
  Write(name);
  WriteLiteral("</h1>\n<ul>\n    <li>statico</li>\n</ul>\n");
  if (name.Length > 2)
  {
    WriteLiteral("    <p>lungo</p>\n");
  }
}
```

<p class="verdict tree-remark" v-click="4">Una stringa puoi solo riscriverla. Un albero lo confronti con la versione precedente e aggiorni solo quello che è cambiato, ed è così che funziona l'interattività.</p>

</div>
<div>

**Il componente descrive un albero**

```csharp {all|5-9|10-11|12-15|all}{at:0}
// Hello : ComponentBase
protected override void BuildRenderTree(
    RenderTreeBuilder __builder)
{
  __builder.OpenElement(0, "h1");
  __builder.AddAttribute(1, "class", "title");
  __builder.AddContent(2, "Ciao ");
  __builder.AddContent(3, name);
  __builder.CloseElement();
  __builder.AddMarkupContent(4, "\n");
  __builder.AddMarkupContent(5, "<ul><li>statico</li></ul>");
  if (name.Length > 2)
  {
    __builder.AddMarkupContent(6, "<p>lungo</p>");
  }
}
```

</div>
</div>

<p class="source">Output reale di SDK 11.0.100-rc.3, ripulito da #line, #nullable, global:: e attributi generati.</p>

<!--
Ogni click evidenzia lo stesso pezzo di Razor nei due file.
Click 1, l'h1 con il valore: nella view è testo con un Write in mezzo, nel componente una sequenza di elementi, attributi e contenuti.
Click 2, il ul statico: nella view fa parte dello stesso testo, nel componente è una sola stringa e ha perso l'indentazione.
Click 3, l'if: identico in entrambi, è C#.
Click 4, torniamo alla vista d'insieme e compare il remark sul perché dell'albero: da qui [Fabio] entra nel dettaglio di come funziona.
La view non scrive direttamente sullo stream: Output è un ViewBufferTextWriter che scrive in un ViewBuffer.
-->

---
---

# Stessa strada, per ogni richiesta HTTP

<div class="pipeline">
  <div class="shared">
    <small>Fin qui i tipi sono gli stessi</small>
    <code>Kestrel</code><code>Middleware</code><code>EndpointRoutingMiddleware</code><code>RouteEndpoint</code><code>AuthorizationMiddleware</code><code>HttpContext</code><code>Scope DI</code>
  </div>
  <div class="fork" v-click>
    <small>Dopo <code>endpoint.RequestDelegate</code> le strade si dividono</small>
    <div class="lane"><b>MVC</b><code>ControllerActionInvoker</code><code>ViewResult</code><code>RazorView</code><code>ExecuteAsync()</code><code>ViewBuffer</code></div>
    <div class="lane"><b>Blazor SSR</b><code>RazorComponentEndpointInvoker</code><code>EndpointHtmlRenderer</code><code>BuildRenderTree()</code><code>albero di frame*</code></div>
  </div>
  <div class="shared" v-click>
    <small>E si ritrovano in uscita</small>
    <code>HttpResponseStreamWriter</code><code>buffer da 16 KB</code>
  </div>
</div>

<p class="source">* Vale anche per il prerender. Dopo, Blazor Server passa da un circuito SignalR (<code>RemoteRenderer</code>) e WebAssembly gira nel browser (<code>WebAssemblyRenderer</code>): niente pipeline HTTP.<br>Sorgente dotnet/aspnetcore, .NET 11 RC3.</p>

<!--
Commento nel sorgente Blazor sul buffer: "Matches MVC's MemoryPoolHttpResponseStreamWriterFactory.DefaultBufferSize".
@page diventa [Route], poi RoutePatternFactory.Parse, poi RouteEndpoint: gli stessi di MVC. Per questo [Authorize] funziona senza codice dedicato.
Se chiedono di Server e WASM: dopo il prerender Blazor Server usa RemoteRenderer su un circuito SignalR (/_blazor), manda diff e non HTML, scope DI per circuito, niente HttpContext affidabile; [Authorize] lo gestisce AuthorizeRouteView. WASM usa WebAssemblyRenderer nel browser: niente Kestrel, middleware né HttpContext. In comune resta BuildRenderTree() e l'albero di frame.
-->

---
---

# Blazor è già nella tua app MVC

<div class="big-code">

```csharp
// La riga che hai già nel tuo Program.cs...
builder.Services.AddControllersWithViews();

// ...dentro ASP.NET Core chiama anche:
services.AddRazorComponents();
```

</div>

<p class="source">MvcViewFeaturesMvcCoreBuilderExtensions.cs, .NET 11 RC3.</p>

<!--
Il senso: la migrazione non parte con "installiamo un altro framework". I servizi sono già registrati anche in un'app che non ha mai visto un componente.
Da dire a voce: nessun pacchetto da installare, il motore di Blazor fa già parte di ASP.NET Core. E un componente funziona già dentro una view, perché <component> e @page passano dallo stesso renderer.
Il renderer è EndpointHtmlRenderer: lo usano Html.RenderComponentAsync, il tag helper <component>, RazorComponentResult e le pagine @page.
Per avere pagine @page serve comunque MapRazorComponents<App>(). La riga AddRazorComponents() nel Program.cs conviene lasciarla: è da lì che si ottiene il builder per AddInteractiveServerComponents().
-->

---
hide: true
---

# Un solo compilatore Razor

<div class="flow">
  <div><code>.cshtml</code><code>.razor</code></div>
  <span>→</span>
  <code>RazorSourceGenerator</code>
  <span>→</span>
  <code>RazorProjectEngine</code>
  <span>→</span>
  <code>*.g.cs</code>
</div>

```csharp
// ComponentDocumentClassifierPass
public override int Order => -100;   // "before the MVC classifiers"
protected override bool IsMatch(...) => codeDocument.FileKind.IsComponent();

// MvcViewDocumentClassifierPass
protected override bool IsMatch(...) => true;
```

<p class="punch" v-click>Per il compilatore, una view MVC è ciò che non è un componente.</p>

<p class="source">dotnet/roslyn, src/Razor. Per vederlo: <code>dotnet build -p:EmitCompilerGeneratedFiles=true</code></p>

<!--
Stessa DLL: Microsoft.CodeAnalysis.Razor.Compiler.dll. Le fasi sono le stesse, le strade si dividono al classifier. In mezzo c'è il classifier delle Razor Pages, che riconosce @page.
-->

---
hide: true
---

# Tre numeri, cento elementi

```csharp
__builder.OpenElement(0, "ul");
foreach (var item in Enumerable.Range(1, 100))
{
    __builder.OpenElement(1, "li");    // sempre 1
    __builder.AddContent(2, item);     // sempre 2
    __builder.CloseElement();
}
```

<div v-click>

```csharp
// RenderTreeDiffBuilder
var oldLoopedBack = oldSeq <= prevOldSeq;   // il numero torna indietro: è un ciclo
var newLoopedBack = newSeq <= prevNewSeq;
```

</div>

<p class="punch" v-click>Sono costanti a compile time e indicano il punto del sorgente, per questo il diff è lineare.</p>

<p class="source">Baseline di dotnet/roslyn e RenderTreeDiffBuilder.cs, .NET 11 RC3; Microsoft Learn, Blazor advanced scenarios.</p>

<!--
Learn dice "sequence numbers are source code line numbers", ma non è così: vengono da un contatore del compilatore (_sourceSequence++). Nel nostro esempio il ul alla riga 2 ha sequenza 5.
Ecco perché scrivere seq++ a mano in un BuildRenderTree è una cattiva idea: un if che cambia produce due passi di edit invece di uno.
-->

---
hide: true
---

# Anche lo static SSR ha un render tree

<div class="items">
  <NumberedItem v-click n="01" title="Costruisce l'albero">
    <code>BuildRenderTree</code> produce i frame, come in un componente interattivo.
  </NumberedItem>
  <NumberedItem v-click n="02" title="Calcola il diff">
    <code>RenderTreeDiffBuilder.ComputeDiff</code> crea il batch.
  </NumberedItem>
  <NumberedItem v-click n="03" title="Lo butta via">
    <code>UpdateDisplayAsync</code> restituisce <code>CanceledRenderTask</code>: per questo <code>OnAfterRender</code> non gira.
  </NumberedItem>
  <NumberedItem v-click n="04" title="Scrive l'HTML dai frame">
    <code>StaticHtmlRenderer</code> li percorre, senza circuito e senza SignalR.
  </NumberedItem>
</div>

<p class="source">ComponentState.cs, StaticHtmlRenderer.cs, .NET 11 RC3. Nessuna connessione /_blazor osservata nel browser.</p>

<!--
Il modello mentale resta richiesta/risposta come in MVC, ma il motore è quello di Blazor. In streaming lo stesso batch fa da innesco per inviare gli aggiornamenti.
-->

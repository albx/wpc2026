---
layout: section
review: Alberto
---

# Atto 1: hosting

Un solo processo, due modelli di UI

<!--
[Fabio narra, Alberto alla tastiera – min 4-12] 3' di teoria + 5' di demo.
-->

---
review: Alberto
---

# Com'era, com'è

<div class="compare">
<div>

### Prima: .NET 6 e 7

- `_Host.cshtml`
- `AddServerSideBlazor()` e `MapBlazorHub()`
- Un circuito SignalR per ogni utente

<p class="takeaway">Da qui il mito "Blazor = WebSocket"</p>

</div>
<div v-click class="now">

### Oggi: dal .NET 8

- `AddRazorComponents()` e `MapRazorComponents<App>()`
- Static SSR di default: arriva una richiesta e torna HTML, senza circuito
- Interattività per componente, solo dove serve

<p class="takeaway">Si ragiona come in MVC</p>

</div>
</div>

<!--
Un componente Razor è un endpoint come un'action: stessa pipeline, stesso routing, stessi middleware. L'interattività (Server, WebAssembly, Auto) è un'aggiunta, non un prerequisito.
-->

---
review: Alberto
---

# Un solo `Program.cs`

<<< @/snippets/Program.cs csharp {all|3-5|12-16}{lines:true}

<!--
Prima tutto il file, poi i servizi, poi i due mondi affiancati negli endpoint. Sul deploy: con il solo static SSR è identico a MVC, nessun WebSocket e nessuna sticky session.
-->

---
review: Alberto
---

# Tre modi per far entrare un componente

<div class="items">
  <NumberedItem v-click n="01" title="Dentro una view esistente">
    <code>&lt;component type="typeof(TrackBadge)" render-mode="Static" /&gt;</code><br>
    La view resta MVC, quindi rischi poco
  </NumberedItem>
  <NumberedItem v-click n="02" title="Restituito da un controller">
    <code>return new RazorComponentResult&lt;TalkDetails&gt;(new { Id = id });</code><br>
    Il routing resta MVC. Funziona per le GET, ma i POST di <code>EditForm</code> e TempData non passano
  </NumberedItem>
  <NumberedItem v-click n="03" title="Come pagina routable">
    <code>@page "/talks/{id:int}"</code><br>
    Il controller si può cancellare
  </NumberedItem>
</div>

<!--
In ordine di "coraggio". L'action del punto 2 va dichiarata IResult. Poi si passa alla demo.
-->

---
layout: section
---

# DEMO

<!--
Tag di partenza: 00-mvc. Tag di arrivo: 01-hosting.
-->

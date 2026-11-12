
# Cosa resta tra MVC e Blazor

<div class="compare">
<div v-click>

### Le scuse che .NET 11 ha tolto

- TempData e Session nello static SSR
- Validazione nel browser, senza interattività
- Griglie paginate e ordinabili via URL
- I tag helper più usati diventano componenti

</div>
<div v-click class="now">

### Quello che resta da fare a mano

- Filtri MVC, che sulle pagine non girano
- Model binder e value provider custom
- Tag helper e view component scritti da te
- TempData e Session tra controller e pagine

</div>
</div>

<p class="punch" v-click>Nessuno di questi blocca una pagina sola. Diventano un problema se le sposti tutte insieme.</p>

<!--
BOZZA. Subito dopo la demo: abbiamo visto cosa si sposta senza fatica, qui c'è cosa resta. La frase in fondo prepara la slide successiva.
Confrontato con "What's new in ASP.NET Core 11" alla GA (10 novembre 2026).
Colonna sinistra, tutto nelle release notes: TempData ([SupplyParameterFromTempData], ITempData a cascata), Session ([SupplyParameterFromSession]), validazione client-side attiva di default con DataAnnotationsValidator, QuickGrid con page/sort/direction in query string, EnvironmentView (stessa semantica dell'EnvironmentTagHelper), CacheView, DisplayName. C'è anche la validazione asincrona.
Colonna destra: le release notes non parlano di filtri per i componenti né di binder custom, quindi restano come prima. I filtri li abbiamo provati su RC3: nessun errore, semplicemente non girano. Si portano in middleware, policy di autorizzazione o nel componente.
TempData e Session separati tra MVC e Blazor: provato su RC3, le note GA non dicono nulla. Ricontrollare sull'SDK GA prima del talk.
Da qui il "non migrate": ogni voce a destra si risolve bene su una pagina, male su cento.
-->

---
layout: section
---

# Non migrate.

Aggiungete Blazor accanto a MVC e spostate una pagina solo quando dovete metterci mano.

<!--
BOZZA. [Fabio + Alberto, min 40-46] Conseguenza della slide prima: se nessun blocco ferma una pagina sola, non serve spostarle tutte. Tesi volutamente provocatoria, dopo quaranta minuti passati a mostrare come si migra.
Il senso: "migrare" fa pensare a un progetto con un inizio e una fine. Dal .NET 8 non serve: MVC e Blazor stanno nello stesso Program.cs, sulla stessa pipeline, con lo stesso routing. L'app può restare a metà per anni e va bene così.
La domanda giusta non è "quando migro?" ma "questa pagina, oggi, la tocco?".
-->

---
---

# Dove sta la tua app?

<div class="matrix">
  <div class="y-axis">Quanta interattività ti serve</div>
  <div class="cells">
    <div v-click class="target"><b>Migra pagina per pagina</b>Parti da quelle interattive</div>
    <div v-click><b>Isole Blazor dentro le view</b>Il component tag helper, e MVC resta dov'è</div>
    <div v-click><b>Pagine nuove in static SSR</b>Le vecchie le sposti quando le tocchi</div>
    <div v-click><b>Non toccare niente</b>Davvero</div>
  </div>
  <div class="x-axis">Quanto codice MVC custom hai: filtri, model binder, convenzioni →</div>
</div>

<p class="punch" v-click>Su quattro casi, solo uno è «migra».</p>

<!--
BOZZA. Assi scelti apposta: non "quanto è vecchia l'app" ma quanto ti costa uscire da MVC (asse x) e quanto ci guadagni (asse y).
Alto a destra è il caso meno ovvio: tanta interattività ma tanto codice MVC custom. Non si migra la pagina, si mette un componente interattivo dentro la view con <component type="typeof(...)" render-mode="..." />.
Basso a destra: filtri e binder custom non hanno un equivalente pubblico in Blazor, e se non serve interattività non c'è niente da guadagnare.
Chiedere alla sala in quale quadrante si riconosce.
-->

---
---

# Da portare a casa

<div class="recap">
  <div v-click>
    <h3>Stesso Razor, stessa pipeline</h3>
    Una pagina Blazor è un endpoint come un'action. Routing, middleware, DI e autorizzazione sono gli stessi.
  </div>
  <div v-click>
    <h3>La distanza si accorcia a ogni release</h3>
    .NET 8 le ha messe nello stesso Program.cs, .NET&nbsp;10 ha portato <code>NotFound()</code>, .NET&nbsp;11 TempData, Session e validazione nel browser.
  </div>
  <div v-click>
    <h3>Le trappole non fanno rumore</h3>
    Filtri MVC, TempData e Session al confine: il compilatore tace, se ne accorge un test sulla pagina.
  </div>
  <div v-click>
    <h3>L'agent è bravo quanto il brief</h3>
    Se conosci partenza e destinazione, sai cosa chiedergli e sai controllare quello che ti restituisce.
  </div>
</div>

<!--
BOZZA. [Entrambi, min 46-48] Quattro frasi, una per blocco del talk: parenti stretti, hosting e .NET 11, trappole, agent.
Sul secondo blocco: ogni release ha tolto un pezzo della distanza. .NET 9 ha aggiunto il render mode per pagina, .NET 10 NavigationManager.NotFound() per le 404 in static SSR. Quello che resta è nella slide "Cosa resta tra MVC e Blazor".
L'ultima chiude il discorso dell'inizio (Toub, "per verificare devi sapere com'è fatta la cosa giusta").
Le novità .NET 11 sono da ricontrollare sulla GA.
-->

---
layout: terminal
clicks: 1
progress: false
prompt:
  - "migra la mia solution da mvc a blazor"
  - "...ma una pagina alla volta, il resto lascialo in MVC."
  - "e occhio a filtri, TempData e Session, che tanto lo so che te li perdi."
  - "ah, e prima scrivi i test. per favore."
---

<!--
BOZZA. Ritorno alla gag: stesso terminale, la prima riga è identica a quella dell'inizio.
Click: parte la digitazione. Lasciare che la sala legga, non spiegare.
Poi grazie e contatti. Domande probabili: SignalR sempre aperto? (no, static SSR è HTTP), SEO? (HTML completo lato server, come MVC), aspettare .NET 12? (la convivenza funziona dal .NET 8).
-->

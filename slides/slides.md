---
title: "Modernizzare un'app MVC con Blazor: cosa cambia in .NET 11"
info: WPC 2026 – Alberto Mori e Fabio Spaziani
layout: cover
theme: none
colorSchema: light
aspectRatio: 16/9
canvasWidth: 1280
fonts:
  provider: none
  sans: Carlito
  mono: JetBrains Mono
transition: fade
drawings:
  enabled: false
download: false
---

# Modernizzare un'app MVC con Blazor

cosa cambia in .NET 11

<!--
Presentazione rapida di Alberto e Fabio, poi subito alla domanda.
-->

---
layout: section
---

# Come facciamo a migrare una solution ASP.NET MVC a Blazor?

<!--
Domanda seria, lasciarla lì un attimo. Click: si passa al terminale.
-->

---
layout: terminal
clicks: 1
progress: false
---

<!--
GAG. Terminale vuoto, un attimo di silenzio. Click: parte la digitazione. Click successivo: "Grazie a tutti!" e subito i contatti.
Altro click dai contatti: si riparte con il talk vero.
-->

---
layout: section
progress: false
---

# GRAZIE A TUTTI!

<!--
Serissimi, come se il talk fosse finito.
-->

---
layout: contacts
progress: false
---

# Restiamo in contatto

<!--
Pausa per le risate. "Ok, adesso facciamolo davvero." Click: si riparte da "Allora perché siamo qui?".
-->

---
layout: section
---

# Allora perché siamo qui?

Perché, anche con gli agent, ci serve sapere quali strumenti abbiamo

<!--
Dirlo subito: Claude Code e simili li usiamo ogni giorno, non è un talk contro l'AI.
Ed è onesto dirlo prima che lo chieda il pubblico: nessuno studio dimostra direttamente che conoscere le API dia risultati migliori con un LLM. Quello che segue è un'inferenza da dati vicini.
-->

---
---

# La lezione di Stephen Toub

<div class="blogshot">
  <img class="head" src="/images/toub-header.png" alt="Ten Months with Copilot Coding Agent in dotnet/runtime, Stephen Toub, Distinguished Engineer">
  <img v-click src="/images/toub-quote.png" alt="If there's one lesson from this experience, it's this: preparation matters more than the model. Our success rate jumped from 38% before our instruction file to 69% after.">
</div>

<p class="source">Stephen Toub, .NET Blog, 23 marzo 2026. Screenshot dal post originale, evidenziazione nostra.</p>

<!--
Lui ha fatto 878 PR con il coding agent su dotnet/runtime. E la lezione non è "serve un modello migliore": sono le istruzioni, scritte da chi conosce quel codice.
Precisare: il 38% è prima delle prime modifiche di setup, il 69% dopo. È un confronto prima/dopo, non un esperimento controllato: il gruppo "prima" è piccolo (circa 21 PR, numero ricostruito) e le modifiche comprendono anche le regole firewall che permettevano all'agent di compilare. "Preparation" per lui comprende ambiente, istruzioni e skill, non solo la conoscenza del framework: il collegamento con la migrazione è nostro.
Stessa fonte: "The bottleneck has moved", la revisione è diventata il collo di bottiglia.
-->

---
---

# Ci fidiamo quando possiamo controllare

<div class="stats">
  <div v-click>
    <b>48,0%</b>
    <span>si fida dell'AI se può verificare facilmente il risultato</span>
  </div>
  <div v-click>
    <b>6,6%</b>
    <span>se ne fida anche per le decisioni importanti</span>
  </div>
  <div v-click>
    <b>9,6%</b>
    <span>usa la risposta così com'è, senza controlli</span>
  </div>
</div>

<p class="punch" v-click>Verificare non è gratis: serve sapere com'è fatta la cosa giusta.</p>

<p class="source">Stack Overflow Developer Survey 2026 (fiducia n=14.304; prima di usare una risposta n=13.162). Campione autoselezionato.</p>

<!--
La domanda 2026 è diversa da quella 2025: non confrontare con il vecchio "33% si fida".
Dato vicino a noi: Stephen Toub, 878 PR del coding agent su dotnet/runtime. "The bottleneck has moved": il collo di bottiglia è la revisione. Successo dal 38,1% al 69% dopo le istruzioni di setup.
NON dire "l'AI rallenta del 19%": METR stesso ha marcato quel dato come superato.
-->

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

Riscrivi l'app da zero, e quello che già funziona lo rifai.

</div>
<div v-click>

### Tiri dentro JavaScript

Un altro linguaggio e un altro stack, accanto alle tue view.

</div>
</div>

<p class="punch big" v-click>Non è necessario: MVC e Blazor sono molto più vicini di quanto sembra.</p>

<!--
Il problema di chi ha un'app MVC: appena serve interattività, le strade sembrano solo queste due. Nessuna delle due è obbligatoria, e adesso vediamo perché: apriamo il cofano.
-->

---
layout: section
---

# GRAZIE A TUTTI!

---
layout: contacts
---

# Restiamo in contatto

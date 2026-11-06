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

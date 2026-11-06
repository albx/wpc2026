# Modernizzare un'app MVC con Blazor: cosa cambia in .NET 11
MVC e Razor Pages hanno costruito buona parte delle applicazioni web .NET degli ultimi anni: solidi, maturi, ancora perfettamente validi. Ma quando si desidera l'interattività ricca e la componibilità di Blazor, la strada sembra una sola: riscrivere tutto da zero. Sorge quindi una domanda: è davvero necessario ripartire da un foglio bianco o i due framework sono più vicini di quanto pensiamo?

In questa sessione scopriremo quanto MVC e Blazor siano parenti stretti e come queste affinità rendano la migrazione un percorso graduale e a basso rischio, non un big bang.

Partiremo da un'app reale e la porteremo a Blazor, tappa per tappa: layout, view che diventano componenti, routing, form e validazione. Vedremo come .NET 11 chiuda gli ultimi gap portando il rendering statico server-side alla parità con MVC e capiremo perché conviene farlo davvero.

## Come usare il repository

Le slide del talk sono in `slides/` e usano [Slidev](https://sli.dev). `slides/slides.md` contiene la configurazione, la copertina e l'indice; le altre slide sono in `slides/pages/`, un file per ogni blocco del talk. Puoi lavorarci dentro il dev container, che non richiede Node sulla tua macchina, oppure direttamente in locale.

### Dentro il dev container

Requisiti: Docker e VS Code con l'estensione Dev Containers.

1. Apri il repository in VS Code.
2. Esegui il comando **Dev Containers: Reopen in Container**. La prima volta richiede alcuni minuti e installa .NET 11 RC3, Node 22 e le dipendenze delle slide.
3. Nel terminale di VS Code avvia le slide:

   ```sh
   cd slides
   npx slidev --port 3030 --bind 0.0.0.0
   ```

4. Apri <http://localhost:3030> nel browser: la porta viene inoltrata in automatico.

Le dipendenze restano in un volume Docker separato, perché i binari di `node_modules` cambiano tra Linux e macOS o Windows. Se modifichi `.devcontainer/devcontainer.json`, esegui **Dev Containers: Rebuild Container**.

### Fuori dal dev container

Requisiti: Node 22 con npm.

```sh
cd slides
npm ci
npm run dev
```

Il browser si apre su <http://localhost:3030>.

### Comandi utili

Da eseguire in `slides/`, in entrambi i casi:

| Comando | Cosa fa |
| --- | --- |
| `npm run build` | Genera il sito statico in `dist/` |
| `npm run export` | Genera il PDF in `dist/`. La build cancella `dist/`, quindi esegui l'export dopo la build |

Per l'export serve Chromium, da installare una sola volta:

- dentro il dev container: `npx playwright install --with-deps chromium`
- fuori dal dev container: `npx playwright install chromium`

Durante la presentazione, le note del relatore e il timer sono su <http://localhost:3030/presenter>.

namespace Conference.Web.Data;

// Dati fittizi: nessun riferimento a sessioni o persone reali.
public static class SeedData
{
    public static readonly Speaker[] Speakers =
    [
        new() { Id = 1, Name = "Giulia Ferraris", Company = "Contoso", Bio = "Lavora da dieci anni su applicazioni web .NET e oggi guida il team di piattaforma." },
        new() { Id = 2, Name = "Marco Bellandi", Company = "Fabrikam", Bio = "Architetto software, si occupa di modernizzazione di applicazioni legacy." },
        new() { Id = 3, Name = "Sara Colombo", Company = "Northwind Traders", Bio = "Data engineer con la passione per EF Core e le performance delle query." },
        new() { Id = 4, Name = "Luca Deiana", Company = "Adventure Works", Bio = "Cloud engineer, porta in produzione container e servizi su Azure." },
        new() { Id = 5, Name = "Elena Martinelli", Company = "Tailspin Toys", Bio = "Sviluppatrice full-stack, scrive di Blazor e di accessibilità." }
    ];

    public static readonly Talk[] Talks =
    [
        new() { Id = 1, Title = "Blazor per chi viene da MVC", Track = "Web", Level = TalkLevel.Beginner, SpeakerId = 5,
            Abstract = "Razor lo conosci già: vediamo cosa cambia davvero quando una view diventa un componente." },
        new() { Id = 2, Title = "Minimal API in produzione", Track = "Web", Level = TalkLevel.Intermediate, SpeakerId = 1,
            Abstract = "Validazione, OpenAPI, versioning e test: tutto quello che serve oltre al primo endpoint." },
        new() { Id = 3, Title = "EF Core senza segreti", Track = "Data", Level = TalkLevel.Intermediate, SpeakerId = 3,
            Abstract = "Tracking, query splitting e compiled query: come leggere il SQL generato e quando intervenire." },
        new() { Id = 4, Title = "Container .NET in 20 minuti", Track = "Cloud", Level = TalkLevel.Beginner, SpeakerId = 4,
            Abstract = "Dal dotnet publish all'immagine pronta per il cluster, senza scrivere un Dockerfile." },
        new() { Id = 5, Title = "Strangler fig per applicazioni web", Track = "Architettura", Level = TalkLevel.Advanced, SpeakerId = 2,
            Abstract = "Migrare un monolite una route alla volta, tenendo in piedi il vecchio finché serve." },
        new() { Id = 6, Title = "Osservabilità con OpenTelemetry", Track = "Cloud", Level = TalkLevel.Intermediate, SpeakerId = 4,
            Abstract = "Tracce, metriche e log correlati: strumentare un'app ASP.NET Core e leggere i dati." },
        new() { Id = 7, Title = "Form accessibili con Razor", Track = "Web", Level = TalkLevel.Beginner, SpeakerId = 5,
            Abstract = "Label, messaggi di errore e focus: le regole che i lettori di schermo si aspettano." },
        new() { Id = 8, Title = "Performance di ASP.NET Core sotto carico", Track = "Web", Level = TalkLevel.Advanced, SpeakerId = 1,
            Abstract = "Allocazioni, pooling e output caching: misurare prima di ottimizzare." },
        new() { Id = 9, Title = "SQLite non è solo per i test", Track = "Data", Level = TalkLevel.Beginner, SpeakerId = 3,
            Abstract = "Quando un database embedded è la scelta giusta anche in produzione, e quando no." },
        new() { Id = 10, Title = "Domain events senza framework", Track = "Architettura", Level = TalkLevel.Intermediate, SpeakerId = 2,
            Abstract = "Disaccoppiare i casi d'uso con pochi tipi e nessuna libreria esterna." },
        new() { Id = 11, Title = "Ricerca semantica con .NET", Track = "AI", Level = TalkLevel.Intermediate, SpeakerId = 3,
            Abstract = "Embedding, vector store e Microsoft.Extensions.AI per cercare per significato." },
        new() { Id = 12, Title = "Agenti AI in un'app esistente", Track = "AI", Level = TalkLevel.Advanced, SpeakerId = 1,
            Abstract = "Tool calling e guardrail: dare a un modello l'accesso alle API che hai già." }
    ];

    public static readonly Feedback[] Feedbacks =
    [
        new() { Id = 1, TalkId = 1, Rating = 5, Comment = "Finalmente un confronto pratico, con esempi che posso riusare domani.", AuthorName = "Andrea", CreatedAt = new DateTime(2026, 10, 15, 10, 30, 0) },
        new() { Id = 2, TalkId = 1, Rating = 4, Comment = "Molto chiaro, avrei voluto più tempo sulla parte dei form.", CreatedAt = new DateTime(2026, 10, 15, 10, 45, 0) },
        new() { Id = 3, TalkId = 3, Rating = 5, Comment = "La parte sul SQL generato mi ha aperto gli occhi.", AuthorName = "Chiara", CreatedAt = new DateTime(2026, 10, 15, 12, 10, 0) },
        new() { Id = 4, TalkId = 4, Rating = 3, Comment = "Buona introduzione, ma per me era troppo base.", AuthorName = "Paolo", CreatedAt = new DateTime(2026, 10, 15, 14, 5, 0) },
        new() { Id = 5, TalkId = 5, Rating = 5, Comment = "Esattamente il problema che abbiamo in azienda, ottimi consigli.", CreatedAt = new DateTime(2026, 10, 16, 9, 50, 0) }
    ];
}

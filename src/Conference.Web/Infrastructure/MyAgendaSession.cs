using System.Text.Json;

namespace Conference.Web.Infrastructure;

// La Session HTTP salva solo stringhe e byte: la lista di id va serializzata a mano.
// Dalla 07-session la pagina "La mia agenda" legge la stessa chiave con [SupplyParameterFromSession],
// che si aspetta una busta { "type": ..., "value": ... }. Se il formato non torna, Blazor non riesce
// a deserializzare, la proprietà resta null e a fine richiesta il null finisce in Session al posto
// dell'agenda. Finché i controller scrivono questa chiave, usano lo stesso formato di Blazor;
// questo file sparisce quando non resta nessun controller a leggerla.
public static class MyAgendaSession
{
    private const string Key = "my_agenda";

    private sealed record Envelope(string Type, List<int>? Value);

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
    private static readonly string TypeName = typeof(List<int>).ToString();

    public static List<int> GetMyAgenda(this ISession session)
    {
        var json = session.GetString(Key);
        return json is null ? [] : JsonSerializer.Deserialize<Envelope>(json, Options)?.Value ?? [];
    }

    public static void SetMyAgenda(this ISession session, List<int> talkIds) =>
        session.SetString(Key, JsonSerializer.Serialize(new Envelope(TypeName, talkIds), Options));
}

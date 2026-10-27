using System.Text.Json;

namespace Conference.Web.Infrastructure;

// La Session HTTP salva solo stringhe e byte: la lista di id va serializzata a mano.
public static class MyAgendaSession
{
    private const string Key = "my_agenda";

    public static List<int> GetMyAgenda(this ISession session)
    {
        var json = session.GetString(Key);
        return json is null ? [] : JsonSerializer.Deserialize<List<int>>(json) ?? [];
    }

    public static void SetMyAgenda(this ISession session, List<int> talkIds) =>
        session.SetString(Key, JsonSerializer.Serialize(talkIds));
}

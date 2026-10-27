using Conference.Web.Data;

namespace Conference.Web.ViewModels;

public class TalkListViewModel
{
    public required IReadOnlyList<Talk> Talks { get; init; }
    public required IReadOnlySet<int> MyAgenda { get; init; }
    public int Page { get; init; }
    public int TotalPages { get; init; }
    public string Sort { get; init; } = "title";
    public string Direction { get; init; } = "asc";

    // Direzione da usare nel link di un'intestazione: se è già la colonna ordinata, la inverte.
    public string NextDirection(string column) =>
        Sort == column && Direction == "asc" ? "desc" : "asc";

    public string SortIndicator(string column) =>
        Sort != column ? "" : Direction == "asc" ? " ▲" : " ▼";
}

public class TalkDetailsViewModel
{
    public required Talk Talk { get; init; }
    public bool InMyAgenda { get; init; }
}

public class FeedbackPageViewModel
{
    public required Talk Talk { get; init; }
    public FeedbackInputModel Input { get; init; } = new();
}

public class HomeViewModel
{
    public required IReadOnlyList<string> Tracks { get; init; }
    public required IReadOnlyList<Talk> FeaturedTalks { get; init; }
    public int TalkCount { get; init; }
    public int SpeakerCount { get; init; }
}

namespace Conference.Web.Data;

public enum TalkLevel
{
    Beginner = 100,
    Intermediate = 200,
    Advanced = 300
}

// "Talk" e non "Session", per non confonderlo con la Session HTTP.
public class Talk
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Abstract { get; set; }
    public TalkLevel Level { get; set; }
    public required string Track { get; set; }

    public int SpeakerId { get; set; }
    public Speaker Speaker { get; set; } = null!;

    public List<Feedback> Feedbacks { get; set; } = [];
}

public class Speaker
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Company { get; set; }
    public required string Bio { get; set; }

    public string Initials => string.Concat(Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(p => p[0]));
}

public class Feedback
{
    public int Id { get; set; }
    public int TalkId { get; set; }
    public int Rating { get; set; }
    public required string Comment { get; set; }
    public string? AuthorName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public static class TalkLevelExtensions
{
    public static string ToLabel(this TalkLevel level) => level switch
    {
        TalkLevel.Beginner => "100 – Base",
        TalkLevel.Intermediate => "200 – Intermedio",
        TalkLevel.Advanced => "300 – Avanzato",
        _ => level.ToString()
    };
}

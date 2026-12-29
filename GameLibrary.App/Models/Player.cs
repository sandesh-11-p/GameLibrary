using System.Text.Json.Serialization;
namespace GameLibrary.App.Models;
// These two attributes let JSON remember which kind of player each record is.
[JsonDerivedType(typeof(CasualPlayer), "Casual")]
[JsonDerivedType(typeof(CompetitivePlayer), "Competitive")]
public abstract class Player : IReportable
{
    // "private set" = encapsulation: only this class can change the values.
    public int Id { get; private set; }
    public string Username { get; private set; }
    public double HoursPlayed { get; private set; }
    public int HighScore { get; private set; }
    // The list is private, so other classes can read it but not change it.
    private readonly List<GameSession> _sessions;
    public IReadOnlyList<GameSession> Sessions => _sessions;
    protected Player(int id, string username, double hoursPlayed, int highScore,
        IReadOnlyList<GameSession>? sessions)
    {
        if (id <= 0)
            throw new ArgumentException("ID must be positive.");
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.");
        if (!double.IsFinite(hoursPlayed) || hoursPlayed < 0 || highScore < 0)
            throw new ArgumentException("Hours and score cannot be negative.");
        Id = id;
        Username = username.Trim();
        HoursPlayed = hoursPlayed;
        HighScore = highScore;
        _sessions = sessions?.ToList() ?? new List<GameSession>();
    }
    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Username cannot be empty.");
        Username = newName.Trim();
    }
    public void RecordSession(double hours, int score)
    {
        if (!double.IsFinite(hours) || hours < 0 || score < 0)
            throw new ArgumentException("Hours and score cannot be negative.");
        HoursPlayed += hours;
        HighScore = Math.Max(HighScore, score); // keep the best score only
        _sessions.Add(new GameSession(DateTime.Now, hours, score));
    }
    // Polymorphism: each child class gives its own answer.
    public abstract string GetRank();
    public string GetSummary() =>
        $"#{Id,-4} {Username,-15} {GetType().Name,-18} " +
        $"Hours: {HoursPlayed,7:F1}  Score: {HighScore,7}  Rank: {GetRank()}";

}

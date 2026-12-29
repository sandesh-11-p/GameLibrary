namespace GameLibrary.App.Models;
// Inheritance: CasualPlayer "is a" Player.
public class CasualPlayer : Player
{
    public CasualPlayer(int id, string username, double hoursPlayed = 0,
        int highScore = 0, IReadOnlyList<GameSession>? sessions = null)
        : base(id, username, hoursPlayed, highScore, sessions) { }
    // Casual players are ranked by time played.
    public override string GetRank() => HoursPlayed >= 50 ? "Veteran" : "Beginner";
}

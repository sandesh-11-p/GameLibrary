namespace GameLibrary.App.Models;

public class CompetitivePlayer : Player
{
    public CompetitivePlayer(int id, string username, double hoursPlayed = 0,
        int highScore = 0, IReadOnlyList<GameSession>? sessions = null)
        : base(id, username, hoursPlayed, highScore, sessions) { }
    // Competitive players are ranked by score.
    public override string GetRank() => HighScore >= 10000 ? "Pro" : "Challenger";
}

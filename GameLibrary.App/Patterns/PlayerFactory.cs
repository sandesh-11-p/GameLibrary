using GameLibrary.App.Models;
namespace GameLibrary.App.Patterns;
// FACTORY PATTERN: the only place that decides which Player class to create.
public static class PlayerFactory
{
    public static Player Create(string type, int id, string username) =>
        type.Trim().ToLower() switch
        {
            "1" or "casual" => new CasualPlayer(id, username),
            "2" or "competitive" => new CompetitivePlayer(id, username),
            _ => throw new ArgumentException("Unknown player type.")
        };
}

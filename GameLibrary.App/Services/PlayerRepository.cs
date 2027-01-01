using System.Text.Json;
using GameLibrary.App.Models;
namespace GameLibrary.App.Services;

public interface IPlayerRepository
{
    List<Player> Load();
    void Save(List<Player> players);
}
// Handles all JSON file work, so no other class needs to know about files.
public class JsonPlayerRepository : IPlayerRepository
{
    private readonly string _path;
    private readonly ILogger _logger;
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };
    public JsonPlayerRepository(string path, ILogger logger)
    {
        _path = path;
        _logger = logger;
    }
    public List<Player> Load()
    {
        if (!File.Exists(_path))
        {
            _logger.Log("No data file found. Starting with an empty library.");
            return new List<Player>();
        }
        try
        {

            string json = File.ReadAllText(_path);
            var players = JsonSerializer.Deserialize<List<Player>>(json, _options)
                          ?? new List<Player>();
            if (players.Any(p => p is null) ||
                players.Select(p => p.Id).Distinct().Count() != players.Count)
                throw new JsonException("Empty or duplicate records.");
            return players;
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or NotSupportedException)
        {


            // Keep a copy of the bad file so the data is not lost on next save.
            
            File.Copy(_path, _path + ".bad", overwrite: true);
            _logger.Log($"Malformed data file: {ex.Message}");
            return new List<Player>();
        }
    }
    public void Save(List<Player> players)
    {
        // Write to a temp file first, so a crash cannot half-write the real file.
        string temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(players, _options));
        File.Move(temp, _path, overwrite: true);
    }

}


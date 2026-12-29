namespace GameLibrary.App.Models;
// One play session.
public record GameSession(DateTime PlayedOn, double Hours, int Score);

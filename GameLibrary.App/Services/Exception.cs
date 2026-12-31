namespace GameLibrary.App.Services;
// Custom exceptions give clear, meaningful error messages.
public class PlayerNotFoundException : Exception
{
    public PlayerNotFoundException(int id) : base($"No player with ID {id}.") { }
}
public class DuplicateUsernameException : Exception
{
    public DuplicateUsernameException(string name)
        : base($"Username '{name}' is already taken.") { }
}
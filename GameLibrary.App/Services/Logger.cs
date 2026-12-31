namespace GameLibrary.App.Services;
// An interface lets the unit tests swap in a fake logger.
public interface ILogger
{
    void Log(string message);
}
// SINGLETON PATTERN: one shared logger for the whole program.
public sealed class FileLogger : ILogger
{
    public static FileLogger Instance { get; } = new FileLogger("log.txt");
    private readonly string _path;
    // Private constructor: nobody else can write "new FileLogger()".
    private FileLogger(string path) => _path = path;
    public void Log(string message)
    {
        try
        {

            File.AppendAllText(_path,
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A logging problem must never crash the program.
            Console.WriteLine($"Warning: could not write log. {ex.Message}");
        }
    }
}

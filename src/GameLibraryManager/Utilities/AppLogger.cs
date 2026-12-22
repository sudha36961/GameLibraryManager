namespace GameLibraryManager.Utilities;

public sealed class AppLogger
{
    private static readonly Lazy<AppLogger> _instance =
        new(() => new AppLogger());

    public static AppLogger Instance => _instance.Value;

    private readonly string _logFile =
        Path.Combine(AppContext.BaseDirectory, "app.log");

    private AppLogger() { }

    public void Log(string message)
    {
        var line = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] {message}";
        try { File.AppendAllText(_logFile, line + Environment.NewLine); }
        catch { /* logging must never crash the app */ }
    }
}

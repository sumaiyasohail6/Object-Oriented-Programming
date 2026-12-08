namespace FirstDesktopApp.Forms.Common;

internal static class Logger
{
    private static readonly string LogFile = Path.Combine(AppContext.BaseDirectory, "log.txt");

    public static void Log(string message)
    {
        try
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}";
            File.AppendAllText(LogFile, line);
        }
        catch
        {
            // Logging must not crash the application if the log file cannot be written.
        }
    }

    public static void Log(Exception exception) =>
        Log($"{exception.Message}{Environment.NewLine}{exception.StackTrace}");
}

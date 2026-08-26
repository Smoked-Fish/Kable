using BepInEx.Logging;

namespace Kable;

public static class Log
{
    private static ManualLogSource? _source;

    public static void Initialize(ManualLogSource source) => _source = source ?? throw new ArgumentNullException(nameof(source));

    public static void Info(string message) => _source?.LogInfo(message);
    public static void Warn(string message) => _source?.LogWarning(message);
    public static void Error(string message) => _source?.LogError(message);
    public static void Exception(string message, Exception ex) => _source?.LogError($"{message}: {ex}");
    public static void Debug(string message) => _source?.LogDebug(message);
}
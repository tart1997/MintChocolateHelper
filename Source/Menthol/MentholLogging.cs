namespace Celeste.Mod.MintChocolateHelper.Menthol;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
public static class MLogging
{
    internal static void Log(LogLevel logLevel, string message) => Logger.Log(logLevel, MintChocolateHelperModule.ModName, message);

    internal static void LogVerbose(string message) => Log(LogLevel.Verbose, message);
    internal static void LogDebug(string message) => Log(LogLevel.Debug, message);
    internal static void LogInfo(string message) => Log(LogLevel.Info, message);
    internal static void LogWarn(string message) => Log(LogLevel.Warn, message);
    internal static void LogError(string message) => Log(LogLevel.Error, message);
}
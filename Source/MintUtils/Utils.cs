namespace Celeste.Mod.MintChocolateHelper.MintUtils;

internal static class Utils
{
    [UsedImplicitly]
    private static void Log(LogLevel logLevel, string message) => Logger.Log(logLevel, MintChocolateHelperModule.ModName, message);

    [UsedImplicitly]
    internal static void LogVerbose(string message) => Log(LogLevel.Verbose, message);

    [UsedImplicitly]
    internal static void LogDebug(string message) => Log(LogLevel.Debug, message);

    [UsedImplicitly]
    internal static void LogInfo(string message) => Log(LogLevel.Info, message);

    [UsedImplicitly]
    internal static void LogWarn(string message) => Log(LogLevel.Warn, message);

    [UsedImplicitly]
    internal static void LogError(string message) => Log(LogLevel.Error, message);

    [UsedImplicitly]
    internal static bool LevelIsSafe() => Engine.Scene is Level;

    [UsedImplicitly]
    internal static bool LevelIsNotSafe() => Engine.Scene is not Level;

    [UsedImplicitly]
    internal static bool LevelIsSafe([NotNullWhen(true)] out Level level)
    {
        if (Engine.Scene is Level lvl)
        {
            level = lvl;
            return true;
        }

        level = null;
        return false;
    }

    [UsedImplicitly]
    internal static bool LevelIsNotSafe([NotNullWhen(false)] out Level level)
    {
        if (Engine.Scene is not Level lvl)
        {
            level = null;
            return true;
        }

        level = lvl;
        return false;
    }

    [UsedImplicitly]
    internal static bool SceneIsSafe(Scene scene) => scene is Level;

    [UsedImplicitly]
    internal static bool SceneIsNotSafe(Scene scene) => scene is not Level;

    [UsedImplicitly]
    internal static bool SceneIsSafe(Scene scene, [NotNullWhen(true)] out Level level)
    {
        if (scene is Level lvl)
        {
            level = lvl;
            return true;
        }

        level = null;
        return false;
    }

    [UsedImplicitly]
    internal static bool SceneIsNotSafe(Scene scene, [NotNullWhen(false)] out Level level)
    {
        if (scene is not Level lvl)
        {
            level = null;
            return true;
        }

        level = lvl;
        return false;
    }

    extension(Level level)
    {
        [UsedImplicitly]
        internal bool GetFlag(string flag) => level.Session.GetFlag(flag);

        [UsedImplicitly]
        internal void SetFlag(string flag, bool setTo = true) => level.Session.SetFlag(flag, setTo);
    }

    extension(Scene scene)
    {
        [CanBeNull]
        [UsedImplicitly]
        internal Level AsLevel() => scene as Level;

        [UsedImplicitly]
        internal bool GetFlag(string flag) => scene.AsLevel()?.Session.GetFlag(flag) ?? false;

        [UsedImplicitly]
        internal void SetFlag(string flag, bool setTo = true) => scene.AsLevel()?.Session.SetFlag(flag, setTo);
    }

    [CanBeNull]
    [UsedImplicitly]
    internal static Level GetLevel() => Engine.Scene as Level;

    [UsedImplicitly]
    internal static bool GetFlag(string flag) => GetLevel()?.Session.GetFlag(flag) ?? false;

    [UsedImplicitly]
    internal static void SetFlag(string flag, bool setTo = true) => GetLevel()?.Session.SetFlag(flag, setTo);

    [UsedImplicitly]
    internal static T LogValue<T>(this T val)
    {
        Log(LogLevel.Info, $"{typeof(T).Name}: {val}");
        return val;
    }

    [UsedImplicitly]
    internal static void DisablePlayer()
    {
        Player player = SearchUtils.GetPlayer();
        player?.Active = false;
        player?.Collidable = false;
        player?.Visible = false;
    }

    [UsedImplicitly]
    internal static float Distance(float a, float b) => Math.Abs(a - b);

    [UsedImplicitly]
    internal static void Invert(this ref bool b) => b = !b;
}
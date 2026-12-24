namespace Celeste.Mod.MintChocolateHelper.Menthol;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
internal static class MBasics
{
    [CanBeNull]
    internal static Level GetLevel() => Engine.Scene as Level;

    internal static bool GetFlag(string flag) => GetLevel()?.Session.GetFlag(flag) ?? false;

    internal static void SetFlag(string flag, bool setTo = true) => GetLevel()?.Session.SetFlag(flag, setTo);

    internal static bool LevelIsSafe() => Engine.Scene is Level;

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

    internal static bool LevelIsNotSafe() => Engine.Scene is not Level;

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

    extension(Level level)
    {
        internal List<Backdrop> AllBackdrops => [.. level.Background.Backdrops.Union(level.Foreground.Backdrops)];

        internal bool GetFlag(string flag) => level.Session.GetFlag(flag);

        internal void SetFlag(string flag, bool setTo = true) => level.Session.SetFlag(flag, setTo);

        internal bool IsSafe() => level is { };

        internal bool IsNotSafe() => level is null;
    }

    extension(Scene scene)
    {
        [CanBeNull]
        internal Level AsLevel() => scene as Level;

        internal bool GetFlag(string flag) => scene.AsLevel()?.Session.GetFlag(flag) ?? false;

        internal void SetFlag(string flag, bool setTo = true) => scene.AsLevel()?.Session.SetFlag(flag, setTo);

        internal bool IsSafe() => scene is Level;

        internal bool IsSafe([NotNullWhen(true)] out Level level)
        {
            if (scene is Level lvl)
            {
                level = lvl;
                return true;
            }

            level = null;
            return false;
        }

        internal bool IsNotSafe() => scene is not Level;

        internal bool IsNotSafe([NotNullWhen(false)] out Level level)
        {
            if (scene is not Level lvl)
            {
                level = null;
                return true;
            }

            level = lvl;
            return false;
        }
    }

    extension(Player player)
    {
        internal void DisablePlayer()
        {
            player.Active = false;
            player.Collidable = false;
            player.Visible = false;
        }

        internal void EnablePlayer()
        {
            player.Active = true;
            player.Collidable = true;
            player.Visible = true;
        }

        internal void TogglePlayer()
        {
            player.Active.Invert();
            player.Collidable.Invert();
            player.Visible.Invert();
        }
    }

    internal static void SummonCoroutine(IEnumerator coroutine)
        => Engine.Scene.HelperEntity.Add(new Coroutine(coroutine));
}
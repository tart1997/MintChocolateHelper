namespace Celeste.Mod.MintChocolateHelper.Menthol;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
internal static class MBasics
{
    extension(Level? level)
    {
        internal List<Backdrop> AllBackdrops => [.. level?.Background.Backdrops.Union(level.Foreground.Backdrops) ?? []];
    }

    extension(Scene? scene)
    {
        internal Level? AsLevel() => scene as Level;

        internal bool GetFlag(string flag) => scene.AsLevel()?.Session.GetFlag(flag) ?? false;

        internal void SetFlag(string flag, bool setTo = true) => scene.AsLevel()?.Session.SetFlag(flag, setTo);

        internal void PulseFlag(string flag, float duration = 0f, bool invert = false)
        {
            if (flag.IsNullOrWhiteSpace()) return;
            scene.AsLevel()?.SetFlag(flag, !invert);
            SetAlarm(duration, () => {
                scene.AsLevel()?.SetFlag(flag, invert);
            });
        }

        internal bool IsSafe() => scene is Level;

        internal bool IsSafe([NotNullWhen(true)] out Level? level)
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

        internal bool IsNotSafe([NotNullWhen(false)] out Level? level)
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

    internal static Level? GetLevel() => Engine.Scene as Level;

    internal static bool GetFlag(string flag) => GetLevel()?.Session.GetFlag(flag) ?? false;

    internal static void SetFlag(string flag, bool setTo = true) => GetLevel()?.Session.SetFlag(flag, setTo);

    internal static void PulseFlag(string flag, float duration = 0f, bool invert = false)
    {
        if (flag.IsNullOrWhiteSpace()) return;
        SetFlag(flag, !invert);
        SetAlarm(duration, () => {
            SetFlag(flag, invert);
        });
    }

    internal static bool LevelIsSafe() => Engine.Scene is Level;

    internal static bool LevelIsSafe([NotNullWhen(true)] out Level? level)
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

    internal static bool LevelIsNotSafe([NotNullWhen(false)] out Level? level)
    {
        if (Engine.Scene is not Level lvl)
        {
            level = null;
            return true;
        }

        level = lvl;
        return false;
    }

    extension(Player? player)
    {
        internal bool JumpRefillReady
            => player is { jumpGraceTimer: <= 0f, varJumpTimer: <= 0f }
               && !player.OnGround(player.Position, 4) && !player.onGround && !player.WallJumpCheck(3) && !player.WallJumpCheck(-3)
               && (player.StateMachine.state == Player.StNormal || player.StateMachine.State == Player.StDash);
        
        internal bool HasRefillEffect<T>() where T : RefillEffect => player?.Get<T>() is {ReadyCount: > 0};

        internal bool HasRefillEffect<T>([NotNullWhen(true)] out T? dashEffect) where T : RefillEffect
        {
            dashEffect = player?.Get<T>();
            return player?.Get<T>() is { ReadyCount: > 0 };
        }

        internal bool DashEffectActive<T>() where T : DashEffect => player?.Get<T>() is {CurrentlyDashing: true};
        
        internal void DisablePlayer()
        {
            player?.Active = false;
            player?.Collidable = false;
            player?.Visible = false;
        }

        internal void EnablePlayer()
        {
            player?.Active = true;
            player?.Collidable = true;
            player?.Visible = true;
        }
    }

    internal static void SummonCoroutine(IEnumerator coroutine) => Engine.Scene.HelperEntity.Add(new Coroutine(coroutine));

    internal static void SetAlarm(float duration, Action onComplete, Alarm.AlarmMode alarmMode = Alarm.AlarmMode.Oneshot)
        => Alarm.Set(Engine.Scene.HelperEntity, duration, onComplete, alarmMode);
}
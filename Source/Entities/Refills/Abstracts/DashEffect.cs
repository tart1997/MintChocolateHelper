namespace Celeste.Mod.MintChocolateHelper.Entities;

// Stolen By Permission From SunsetQuasar
[ConditionalObject(nameof(HeartBreakerRefill), nameof(JesusRefill))]
public class DashEffect : RefillEffect
{
    private static bool CanDashStorage;
    private static bool CanDashAtStartDash;
    internal bool CurrentlyDashing => UsingCount > 0;
    private bool StrictDashCheck;
    private readonly bool GiveBackUsed = false;

    internal DashEffect(int amount = 0) => ReadyCount = amount;


    [ConditionalOnLoad]
    public static void Load()
    {
        Everest.Events.Player.OnBeforeUpdate += PlayerOnOnBeforeUpdate;
        On.Celeste.Player.DashBegin += PlayerOnDashBegin;
        On.Celeste.Player.DashEnd += PlayerOnDashEnd;
        On.Celeste.Player.StartDash += PlayerOnStartDash;
    }

    [OnUnload]
    public static void Unload()
    {
        Everest.Events.Player.OnBeforeUpdate -= PlayerOnOnBeforeUpdate;
        On.Celeste.Player.DashBegin -= PlayerOnDashBegin;
        On.Celeste.Player.DashEnd -= PlayerOnDashEnd;
        On.Celeste.Player.StartDash -= PlayerOnStartDash;
    }

    private static void PlayerOnOnBeforeUpdate(Player self)
    {
        CanDashStorage = self.CanDash;
        CanDashAtStartDash = false;
    }

    private static void PlayerOnDashBegin(On.Celeste.Player.orig_DashBegin orig, Player self)
    {
        orig(self);

        foreach (DashEffect dashEffect in self.Components.GetAll<DashEffect>())
        {
            if (!dashEffect.ShouldUseEffect.Invoke()) continue;
            if ((dashEffect.StrictDashCheck && !((CanDashStorage || CanDashAtStartDash) && self.CurrentBooster == null))
                || dashEffect.ReadyCount <= 0)
            {
                continue;
            }

            dashEffect.OnDashBegin(self);
            dashEffect.ReadyCount--;
            dashEffect.UsingCount++;
        }
    }

    [TryDisableInlining(typeof(Player), nameof(Player.DashEnd), BindingFlags.NonPublic | BindingFlags.Instance)]
    private static void PlayerOnDashEnd(On.Celeste.Player.orig_DashEnd orig, Player self)
    {
        orig(self);

        foreach (DashEffect dashEffect in self.Components.GetAll<DashEffect>())
        {
            if (!dashEffect.ShouldUseEffect.Invoke()) continue;
            if (dashEffect.UsingCount <= 0) continue;

            dashEffect.OnDashEnd(self);
            if (dashEffect.GiveBackUsed) dashEffect.ReadyCount += dashEffect.UsingCount;
            dashEffect.UsingCount = 0;
        }
    }

    private static int PlayerOnStartDash(On.Celeste.Player.orig_StartDash orig, Player self)
    {
        CanDashAtStartDash = self.CanDash;
        return orig(self);
    }


    protected virtual void OnDashBegin(Player player) { }
    protected virtual void OnDashEnd(Player player) { }


    internal static bool ShouldUseRefill<T>(Player player, int amount = 1) where T : DashEffect
        => player.Get<T>() is not { } t || ((t.GiveBackUsed ? (t.ReadyCount + t.UsingCount) : t.ReadyCount) < amount);

    internal static T GiveToPlayer<T>(Player player, int amount = 1, bool strict = false) where T : DashEffect, new()
    {
        if (player.Get<T>() is { } t)
        {
            t.ReadyCount = Math.Max(t.ReadyCount, amount);
            t.StrictDashCheck = strict;
            t.GivenToPlayer(player, amount);

            return t;
        }

        T newT = new() {
            ReadyCount = amount,
            StrictDashCheck = strict
        };
        player.Add(newT);
        newT.GivenToPlayer(player, amount);

        return newT;
    }

    internal static T SetCharges<T>(Player player, int amount, bool strict = false) where T : DashEffect, new()
    {
        if (player.Get<T>() is { } t) t.ReadyCount = 0;
        return GiveToPlayer<T>(player, amount, strict);
    }
}
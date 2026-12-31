namespace Celeste.Mod.MintChocolateHelper.Entities;

// NOT Stolen From SunsetQuasar
[ConditionalObject(nameof(SpeedFlipRefill))]
public class JumpEffect : RefillEffect
{
    internal JumpEffect() { }

    [ConditionalOnLoad]
    public static void Load() => On.Celeste.Player.NormalUpdate += PlayerOnUpdate;

    [OnUnload]
    public static void Unload() => On.Celeste.Player.NormalUpdate -= PlayerOnUpdate;

    private static int PlayerOnUpdate(On.Celeste.Player.orig_NormalUpdate orig, Player self)
    {
        if (!Input.Jump.Pressed || !self.JumpRefillReady) return orig(self);

        foreach (JumpEffect jumpEffect in self.Components.GetAll<JumpEffect>())
        {
            if (!jumpEffect.ShouldUseEffect.Invoke()) continue;
            if (jumpEffect.ReadyCount <= 0) continue;

            jumpEffect.OnJump(self);
            jumpEffect.ReadyCount--;
        }

        return orig(self);
    }


    protected virtual void OnJump(Player player) { }


    internal static bool ShouldUseRefill<T>(Player player, int amount = 1) where T : JumpEffect
        => player.Get<T>() is not { } t || (t.ReadyCount < amount);

    internal static T GiveToPlayer<T>(Player player, int amount = 1) where T : JumpEffect, new()
    {
        if (player.Get<T>() is { } t)
        {
            t.ReadyCount = Math.Max(t.ReadyCount, amount);
            return t;
        }

        T newT = new() {
            ReadyCount = amount
        };
        player.Add(newT);
        newT.GivenToPlayer(player, amount);

        return newT;
    }

    internal static T SetCharges<T>(Player player, int amount) where T : JumpEffect, new()
    {
        if (player.Get<T>() is { } t) t.ReadyCount = 0;
        return GiveToPlayer<T>(player, amount);
    }

    internal static T IncrementCharges<T>(Player player, int amount = 1) where T : JumpEffect, new()
    {
        int newCharges = 0;
        if (player.Get<T>() is { } t)
        {
            newCharges = Math.Max(t.ReadyCount + amount, 0);
            t.ReadyCount = 0;
        }

        return GiveToPlayer<T>(player, newCharges);
    }
}
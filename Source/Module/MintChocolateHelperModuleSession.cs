namespace Celeste.Mod.MintChocolateHelper.Module;

[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
public class MintChocolateHelperModuleSession : EverestModuleSession
{
    // Pseudo Death
    internal static bool PlayerIsPseudoDead { get; set; }

    // Cancel Death Trigger
    internal static bool CancelDeathTriggerTeleportingPlayer { get; set; }

    // Refill Stacks
    internal static Stack<JesusRefill> JesusRefillStack { get;} = new();
    internal static Stack<SpeedFlipRefill> SpeedFlipRefillStack { get;} = new();
}
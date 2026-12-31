namespace Celeste.Mod.MintChocolateHelper.Triggers;

[Tracked]
[CustomEntity("MintChocolateHelper/CancelDeathTrigger")]
public class CancelDeathTrigger : Trigger
{
    internal readonly bool DisableQuickRespawn;
    internal readonly bool SkipEverestEventOnDie;
    internal readonly bool AffectRetries;
    internal readonly bool DontRegisterDeathInStats;
    internal readonly bool KeepFollowers;

    internal readonly string Flag;
    private readonly int Delay;

    public CancelDeathTrigger(EntityData data, Vector2 offset) : base(data, offset)
    {
        Delay = data.Int("delay");
        DisableQuickRespawn = data.Bool("disableQuickRespawn");
        SkipEverestEventOnDie = data.Bool("skipEverestEventOnDie");
        AffectRetries = data.Bool("affectRetries");
        DontRegisterDeathInStats = data.Bool("dontRegisterDeathInStats");
        KeepFollowers = data.Bool("keepFollowers");

        Flag = data.Attr("flag");
    }

    public override void OnEnter(Player player)
    {
        base.OnEnter(player);
        if (MintChocolateHelperModuleSession.PlayerIsPseudoDead) Add(new Coroutine(Unkill(Delay)));
    }

    private static IEnumerator Unkill(int delay)
    {
        yield return delay / 60f;
        if (!MintChocolateHelperModuleSession.PlayerIsPseudoDead) yield break;
        MintChocolateHelperModuleSession.CancelDeathTriggerTeleportingPlayer = true;
    }
}
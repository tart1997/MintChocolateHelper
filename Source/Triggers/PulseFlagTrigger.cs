namespace Celeste.Mod.MintChocolateHelper.Triggers;

[UsedImplicitly]
[CustomEntity("MintChocolateHelper/PulseFlagTrigger")]
public class PulseFlagTrigger : Trigger
{
    private readonly string Flag;
    private readonly float Frames;
    private readonly bool Invert;

    public PulseFlagTrigger(EntityData data, Vector2 offset) : base(data, offset)
    {
        Flag = data.Attr("flag");
        Frames = data.Int("frames", 1) / 60f;
        Invert = data.Bool("invert");
    }

    public override void OnEnter(Player player)
    {
        base.OnEnter(player);
        MBasics.PulseFlag(Flag, Frames, Invert);
    }
}
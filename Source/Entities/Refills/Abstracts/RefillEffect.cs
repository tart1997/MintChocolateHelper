namespace Celeste.Mod.MintChocolateHelper.Entities;

[Tracked(true)]
public abstract class RefillEffect : Component
{
    internal Func<bool> ShouldUseEffect;
    internal int ReadyCount;
    internal int UsingCount;

    internal RefillEffect() : base(true, false)
    {
        ShouldUseEffect = () => true;

        ReadyCount = 0;
        UsingCount = 0;
    }

    protected virtual void GivenToPlayer(Player player, int amount) { }
}
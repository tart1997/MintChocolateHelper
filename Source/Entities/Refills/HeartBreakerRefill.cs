namespace Celeste.Mod.MintChocolateHelper.Entities;

[CustomEntity("MintChocolateHelper/HeartBreakerRefill")]
public class HeartBreakerRefill : CustomRefill
{
    internal class HeartBreakerDash : DashEffect;

    public HeartBreakerRefill(EntityData data, Vector2 offset)
        : base(data.Position + offset, false, data.Bool("oneUse"), data.String("pulseFlag", ""))
    {
        RespawnTime = data.Float("respawnTime", 2.5f);


        SetCollectLogic(player => DashEffect.ShouldUseRefill<HeartBreakerDash>(player));
        SetOnCollect(player => {
            player.UseRefill(false);
            DashEffect.GiveToPlayer<HeartBreakerDash>(player, 1, data.Bool("strictDashCheck"));
        });

        SetTexture("objects/MintChocolateHelper/Refills/HeartBreakerRefill/");
        SetParticles(new ParticleType(P_Shatter) {
            Color = Color.Red,
            Color2 = Color.HotPink
        }, new ParticleType(P_Regen) {
            Color = Color.Red,
            Color2 = Color.MediumVioletRed
        }, new ParticleType(P_Glow) {
            Color = Color.IndianRed,
            Color2 = Color.Magenta
        });
    }
}
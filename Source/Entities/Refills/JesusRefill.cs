namespace Celeste.Mod.MintChocolateHelper.Entities;

[CustomEntity("MintChocolateHelper/JesusRefill")]
public class JesusRefill : CustomRefill
{
    internal class JesusDash : DashEffect
    {
        public JesusDash()
        {
            ShouldUseEffect = () => MintChocolateHelperModuleSession.PlayerIsPseudoDead;
        }
    }

    internal readonly bool DisableQuickRespawn;
    internal readonly bool SkipEverestEventOnDie;
    internal readonly bool AffectRetries;
    internal readonly bool DontRegisterDeathInStats;
    internal readonly bool KeepFollowers;
    internal readonly bool TeleportToRefill;
    internal readonly bool StoreSpeed;
    internal Vector2 StoredSpeed;
    internal readonly bool Redirectable;

    public JesusRefill(EntityData data, Vector2 offset)
        : base(data.Position + offset, false, data.Bool("oneUse"), data.String("pulseFlag", ""))
    {
        DisableQuickRespawn = data.Bool("disableQuickRespawn");
        SkipEverestEventOnDie = data.Bool("skipEverestEventOnDie");
        AffectRetries = data.Bool("affectRetries");
        DontRegisterDeathInStats = data.Bool("dontRegisterDeathInStats");
        KeepFollowers = data.Bool("keepFollowers");
        TeleportToRefill = data.Bool("teleportToRefill");
        StoreSpeed = data.Bool("storeSpeed");
        StoredSpeed = Vector2.Zero;
        Redirectable = data.Bool("redirectable");


        SetCollectLogic(player => DashEffect.ShouldUseRefill<JesusDash>(player));
        SetOnCollect(player => {
            MintChocolateHelperModuleSession.JesusRefillStack.Push(this);
            DashEffect.GiveToPlayer<JesusDash>(player);
        });

        SetOnDeath(() => {
            if (PseudoDeathLogic.PlayerCanPseudoDie) return;
            MintChocolateHelperModuleSession.JesusRefillStack.Clear();
            MintChocolateHelperModuleSession.PlayerIsPseudoDead = false;
        });

        SetTexture("objects/MintChocolateHelper/Refills/JesusRefill/");
        SetParticles(new ParticleType(P_Shatter) {
            Color = Color.DarkRed,
            Color2 = Color.White
        }, new ParticleType(P_Regen) {
            Color = Color.IndianRed,
            Color2 = Color.White
        }, new ParticleType(P_Glow) {
            Color = Color.SaddleBrown,
            Color2 = Color.SandyBrown
        });
    }
}
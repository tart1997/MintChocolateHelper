namespace Celeste.Mod.MintChocolateHelper.Entities;

[Tracked]
[ConditionalObject(nameof(SpeedFlipController))]
[CustomEntity("MintChocolateHelper/SpeedFlipRefill")]
public class SpeedFlipRefill : CustomRefill
{
    internal class SpeedFlipJump : JumpEffect
    {
        private class InvertJumpTrail : Component
        {
            private readonly Player Player;
            private readonly Vector2 Scale;
            private readonly Color Color;

            private float dashTrailTimer = 0.1f;

            public InvertJumpTrail(Player player, Vector2 scale, Color color) : base(true, true)
            {
                Player = player;
                Scale = GravityHelperImports.InvertIfPlayerInverted(scale);
                Color = color;
                TrailManager.Add(Player, Scale, Color);
            }

            public override void Update()
            {
                base.Update();

                if (dashTrailTimer > 0f && !Player.onGround && Player.StateMachine.state != Player.StClimb
                    && Player.StateMachine.state != Player.StDash)
                {
                    dashTrailTimer -= Engine.DeltaTime;

                    if (dashTrailTimer <= 0f)
                    {
                        TrailManager.Add(Player, Scale, Color);
                        dashTrailTimer = 0.1f;
                    }
                }
                else
                {
                    RemoveSelf();
                }
            }
        }

        private enum DirectionBeforeInvert
        {
            Up,
            Down,
            None
        }

        protected override void OnJump(Player player)
        {
            MintChocolateHelperModuleSession.SpeedFlipRefillStack.TryPop(out SpeedFlipRefill? lastSpeedFlipRefill);

            DirectionBeforeInvert directionBeforeInvert = player.Speed.Y switch {
                0 => DirectionBeforeInvert.None,
                > 0 => DirectionBeforeInvert.Down,
                < 0 => DirectionBeforeInvert.Up,
                _ => DirectionBeforeInvert.None
            };

            MSearch.IfAny(out SpeedFlipController? speedFlipController);
            player.Speed.Y = speedFlipController is { }
                ? -player.Speed.Y * speedFlipController.ExtraMultiplier
                : -player.Speed.Y * (lastSpeedFlipRefill?.ExtraMultiplier ?? 1.03f);
            Input.Jump.ConsumeBuffer();

            if (player.Get<InvertJumpTrail>() is { } invertJumpTrail) invertJumpTrail.RemoveSelf();
            Audio.Play("event:/MintChocolateHelper/InvertJump", player.Center);

            Vector2 scale = new(Math.Abs(player.Sprite.Scale.X) * (float)player.Facing, player.Sprite.Scale.Y);
            switch (directionBeforeInvert)
            {
                case DirectionBeforeInvert.Down:
                    player.Add(new InvertJumpTrail(player, scale, Color.Blue));
                    break;
                case DirectionBeforeInvert.Up:
                    player.Add(new InvertJumpTrail(player, scale, Color.Red));
                    break;
                case DirectionBeforeInvert.None:
                    break;
                default:
                    throw new ImpossibleEnumException();
            }
        }
    }

    internal readonly float ExtraMultiplier;

    public SpeedFlipRefill(EntityData data, Vector2 offset)
        : base(data.Position + offset, false, data.Bool("oneUse"), data.String("pulseFlag", ""))
    {
        ExtraMultiplier = data.Float("extraMultiplier", 1.03f);

        RespawnTime = data.Float("respawnTime", 2.5f);
        DisableAmbientEffects = data.Bool("disableAmbientEffects");
        DisableCollectEffects = data.Bool("disableCollectEffects");


        SetCollectLogic(player => JumpEffect.ShouldUseRefill<SpeedFlipJump>(player) || MSearch.IfAny<SpeedFlipController>());
        SetOnCollect(player => {
            player.UseRefill(false);
            MintChocolateHelperModuleSession.SpeedFlipRefillStack.Push(this);
            if (player.HasRefillEffect<SpeedFlipJump>() && MSearch.IfAny<SpeedFlipController>())
            {
                JumpEffect.IncrementCharges<SpeedFlipJump>(player);
            }
            else
            {
                JumpEffect.GiveToPlayer<SpeedFlipJump>(player);
            }
        });

        SetOnDeath(() => MintChocolateHelperModuleSession.SpeedFlipRefillStack.Clear());

        SetTexture("objects/MintChocolateHelper/Refills/SpeedFlipRefill/");
        SetParticles(new ParticleType(P_Shatter) {
            Color = Color.Red,
            Color2 = Color.Blue
        }, new ParticleType(P_Regen) {
            Color = Color.MediumVioletRed,
            Color2 = Color.MediumBlue
        }, new ParticleType(P_Glow) {
            Color = Color.IndianRed,
            Color2 = Color.DodgerBlue
        });
    }


    internal static Hook? DisableDash_CanDash;

    [ConditionalOnLoad]
    internal static void Load()
    {
        Everest.Events.Player.OnAfterUpdate += GroundCheck;
        DisableDash_CanDash ??= new Hook(typeof(Player).GetProperty("CanDash", BindingFlags.Public | BindingFlags.Instance)!.GetMethod!, DisableDash);
    }

    [OnUnload]
    internal static void Unload()
    {
        Everest.Events.Player.OnAfterUpdate -= GroundCheck;
        DisableDash_CanDash?.Dispose();
        DisableDash_CanDash = null;
    }

    private static void GroundCheck(Player player)
    {
        if (MSearch.IfNone<SpeedFlipController>()) return;
        SpeedFlipJump? speedFlipEffect = player.Get<SpeedFlipJump>();
        if (speedFlipEffect is not { }) return;

        if (player.onGround) speedFlipEffect.ReadyCount = Math.Max(1, speedFlipEffect.ReadyCount);
        player.Dashes = speedFlipEffect.ReadyCount;
    }

    private static bool DisableDash(Func<Player, bool> orig, Player self) => (self.Dead || MSearch.IfNone<SpeedFlipController>()) && orig(self);
}
namespace Celeste.Mod.MintChocolateHelper.Entities;

[CustomEntity("MintChocolateHelper/FusionHeart")]
public class FusionHeart : FusionHeartAbstract
{
    public FusionHeart(EntityData data, Vector2 offset) : base(data, offset, "ff4fed", "FusionHeart") { }

    public FusionHeart(Vector2 position, Color color, float bloomStr, bool hasLight, Vector2 bonusSpeed)
        : base(position, color, bloomStr, hasLight, "FusionHeart") =>
        heartBreakerBonusSpeed = bonusSpeed;

    public override void Awake(Scene scene)
    {
        sprite.Play("spin");
        sprite.OnLoop = anim => {
            if (Visible && anim == "spin")
            {
                Audio.Play("event:/game/general/crystalheart_pulse", Position);
                ScaleWiggler.Start();
                scene.AsLevel()?.Displacement.AddBurst(Position, 0.35f, 8f, 48f, 0.25f);
            }
        };
    }

    protected override void OnPlayer(Player player)
    {
        Level level = SceneAs<Level>();
        if (level.Frozen) return;
        base.OnPlayer(player);

        if (player.DashEffectActive<HeartBreakerRefill.HeartBreakerDash>())
        {
            P_Regen.Color = Color;
            P_Regen.Color2 = Color.White;

            player.ExplodeLaunch(Center, false, true);
            Add(new Coroutine(TempDisableCollider()));

            Audio.Play("event:/MintChocolateHelper/heart_break", Center);
            Audio.Play("event:/new_content/game/10_farewell/puffer_splode", Center);

            level.Shake();
            level.Displacement.AddBurst(Center, 0.4f, 12f, 36f, 0.5f);
            level.Displacement.AddBurst(Center, 0.4f, 24f, 48f, 0.5f);
            level.Displacement.AddBurst(Center, 0.4f, 36f, 60f, 0.5f);
            for (float num = 0f; num < MathF.PI * 2f; num += 0.17453292f)
            {
                Vector2 position = Center + Calc.AngleToVector(num + Calc.Random.Range(-MathF.PI / 90f, MathF.PI / 90f), Calc.Random.Range(12, 18));
                level.Particles.Emit(P_Regen, position, num);
            }

            RemoveSelf();
            player.dashAttackTimer = 0;

            FusionHeartHalf leftHalf = new(Center - Vector2.UnitX * Width / 4, Calc.HexToColor("9a9ddb"), 0.75f, true, Vector2.One, Vector2.One,
                false, -(Vector2.UnitX * 2) - Vector2.UnitX * (heartBreakerBonusSpeed.Length() / 2));
            FusionHeartHalf rightHalf = new(Center + Vector2.UnitX * Width / 4, Calc.HexToColor("9a9ddb"), 0.75f, true, Vector2.One, Vector2.One,
                true, Vector2.UnitX * 2 + Vector2.UnitX * (heartBreakerBonusSpeed.Length() / 2));


            Scene.Add(leftHalf);
            Scene.Add(rightHalf);

            leftHalf.Add(new Coroutine(leftHalf.TempDisableCollider()));
            rightHalf.Add(new Coroutine(rightHalf.TempDisableCollider()));

            return;
        }

        player.PointBounce(Center);
        player.Dashes = Math.Max(player.Dashes, 2);
        player.StateMachine.state = 0;
    }
}
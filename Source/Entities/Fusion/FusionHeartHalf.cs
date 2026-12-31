namespace Celeste.Mod.MintChocolateHelper.Entities;

[Tracked]
[CustomEntity("MintChocolateHelper/FusionHeartHalf")]
public class FusionHeartHalf : FusionHeartAbstract
{
    private readonly Vector2 CollisionSpeed;
    private readonly Vector2 Friction;
    private readonly bool IsRightHalf;

    private Vector2 Speed;

    public FusionHeartHalf(EntityData data, Vector2 offset) : base(data, offset, "9a9ddb",
        data.Bool("rightHalf") ? "FusionHeartRight" : "FusionHeartLeft")
    {
        CollisionSpeed = new Vector2(data.Float("collisionSpeedX", 1f), data.Float("collisionSpeedY", 1f));
        Friction = new Vector2(data.Float("frictionX", 1f), data.Float("frictionY", 1f));
        IsRightHalf = data.Bool("rightHalf");
        Speed = Vector2.Zero;
    }

    public FusionHeartHalf(Vector2 position, Color color, float bloomStr, bool hasLight, Vector2 collisionSpeed, Vector2 friction, bool isRightHalf,
        Vector2 speed) : base(position, color, bloomStr, hasLight, isRightHalf ? "FusionHeartRight" : "FusionHeartLeft")
    {
        CollisionSpeed = collisionSpeed;
        Friction = friction;
        IsRightHalf = isRightHalf;
        Speed = speed;
    }

    public override void Awake(Scene scene) => sprite.Play("idle");

    public override void Update()
    {
        base.Update();

        Position += Speed;
        Speed.X = Calc.Approach(Speed.X, 0, 2.65f * Friction.X * Engine.DeltaTime);
        Speed.Y = Calc.Approach(Speed.Y, 0, 2.65f * Friction.Y * Engine.DeltaTime);
        if (Speed is { X: 0f, Y: 0f }) Position = Position.Round();

        foreach (Spring spring in Scene.Entities.FindAll<Spring>()
            .Where(spring =>
                spring.CollideRect(new Rectangle((int)(Position.X - Width / 2), (int)(Position.Y - Height / 2), (int)Width, (int)Height))))
        {
            spring.BounceAnimate();

            if (FrostHelperImports.SafeIsCeilingSpring(spring))
            {
                Speed.Y = 2f;
            }
            else
            {
                switch (spring.Orientation)
                {
                    case Spring.Orientations.Floor:
                        Speed.Y = -2f;
                        break;
                    case Spring.Orientations.WallLeft:
                        Speed.X = 2.5f;
                        break;
                    case Spring.Orientations.WallRight:
                        Speed.X = -2.5f;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            Speed *= FrostHelperImports.SafeGetSpringSpeedMultiplier(spring);
        }
    }

    protected override void OnPlayer(Player player)
    {
        Level level = SceneAs<Level>();
        Vector2 playerOffset = Center - player.Center;
        if (level.Frozen) return;
        base.OnPlayer(player);


        if (!player.DashAttacking)
        {
            if (player.Speed.Y < 0)
            {
                player.PointBounce(!IsRightHalf ? CenterRight : CenterLeft);
            }
            else
            {
                player.PointBounce(Center);
            }
            player.StateMachine.state = 0;
        }
        else
        {
            heartBreakerBonusSpeed = player.DashEffectActive<HeartBreakerRefill.HeartBreakerDash>()
                ? Math.Abs(player.Speed.Length()) >= 250f ? player.Speed * 0.005f : Vector2.One * 0.5f
                : Vector2.Zero;

            foreach (FusionHeartHalf half in Scene.GetEntities<FusionHeartHalf>())
            {
                if (!half.IsRightHalf)
                {
                    if (half.CollidePoint(Position + Vector2.UnitX * -14) && IsRightHalf)
                    {
                        Explode();
                        player.dashAttackTimer = 0;
                        return;
                    }
                }
                else
                {
                    if (half.CollidePoint(Position + Vector2.UnitX * 14) && !IsRightHalf)
                    {
                        Explode();
                        player.dashAttackTimer = 0;
                        return;
                    }
                }

                continue;

                void Explode()
                {
                    bool nearTarget = false;
                    Vector2 targetCenter = 0.5f * (Center + half.Center);

                    half.RemoveSelf();
                    RemoveSelf();

                    FusionHeart fusionHeart = new(targetCenter, Calc.HexToColor("ff4fed"), 0.75f, true, heartBreakerBonusSpeed);

                    foreach (FusionTarget target in Scene.GetEntities<FusionTarget>()
                        .Where(target => (0.5f * (Center + half.Center) - target.Center).Length() <= 8))
                    {
                        nearTarget = true;
                        targetCenter = target.Center;
                        fusionHeart.Position = targetCenter;
                        target.RemoveSelf();
                    }

                    Scene.Add(fusionHeart);

                    P_Regen.Color = fusionHeart.Color;
                    P_Regen.Color2 = Color.White;

                    player.ExplodeLaunch(!nearTarget ? fusionHeart.Center : targetCenter, false, true);

                    fusionHeart.Add(new Coroutine(fusionHeart.TempDisableCollider()));

                    Audio.Play("event:/MintChocolateHelper/heart_fuse", !nearTarget ? fusionHeart.Center : targetCenter);
                    Audio.Play("event:/new_content/game/10_farewell/puffer_splode", !nearTarget ? fusionHeart.Center : targetCenter);

                    level.Shake();

                    if (!nearTarget)
                    {
                        level.Displacement.AddBurst(fusionHeart.Center, 0.4f, 12f, 36f, 0.5f);
                        level.Displacement.AddBurst(fusionHeart.Center, 0.4f, 24f, 48f, 0.5f);
                        level.Displacement.AddBurst(fusionHeart.Center, 0.4f, 36f, 60f, 0.5f);
                    }
                    else
                    {
                        level.Displacement.AddBurst(targetCenter, 0.4f, 12f, 36f, 0.5f);
                        level.Displacement.AddBurst(targetCenter, 0.4f, 24f, 48f, 0.5f);
                        level.Displacement.AddBurst(targetCenter, 0.4f, 36f, 60f, 0.5f);
                    }

                    if (!nearTarget)
                    {
                        for (float num = 0f; num < MathF.PI * 2f; num += 0.17453292f)
                        {
                            Vector2 position = fusionHeart.Center + Calc.AngleToVector(num + Calc.Random.Range(-MathF.PI / 90f, MathF.PI / 90f),
                                Calc.Random.Range(12, 18));
                            level.Particles.Emit(P_Regen, position, num);
                        }
                    }
                    else
                    {
                        for (float num = 0f; num < MathF.PI * 2f; num += 0.17453292f)
                        {
                            Vector2 position = targetCenter + Calc.AngleToVector(num + Calc.Random.Range(-MathF.PI / 90f, MathF.PI / 90f),
                                Calc.Random.Range(12, 18));
                            level.Particles.Emit(P_Regen, position, num);
                        }
                    }
                }
            }

            if (Math.Abs(playerOffset.Y) > Math.Abs(playerOffset.X))
            {
                if (playerOffset.Y < Collider.Height / 2 - 1f)
                {
                    player.Rebound(-Math.Sign(player.Speed.X));

                    Speed.Y = -2f * CollisionSpeed.Y - heartBreakerBonusSpeed.Y;
                    return;
                }

                if (playerOffset.Y > Collider.Height / 2 - 1f)
                {
                    player.Rebound(-Math.Sign(player.Speed.X));

                    Add(new Coroutine(TempDisableCollider()));

                    Speed.Y = 2f * CollisionSpeed.Y + heartBreakerBonusSpeed.Y;
                    return;
                }
            }
            else
            {
                if (playerOffset.X < Collider.Width / 2 - 1f)
                {
                    player.Rebound(-Math.Sign(player.Speed.X));

                    if (!(player.Speed.Y < 0))
                    {
                        Add(new Coroutine(TempDisableCollider()));
                    }
                    else if (player.Speed.Y < 0 && Speed.Y < 0)
                    {
                        Speed.Y -= 0.7f * CollisionSpeed.Y - heartBreakerBonusSpeed.Y;
                    }

                    Speed.X = -2f * CollisionSpeed.X - heartBreakerBonusSpeed.X;

                    return;
                }

                if (playerOffset.X > Collider.Width / 2 - 1f)
                {
                    player.Rebound(-Math.Sign(player.Speed.X));

                    if (!(player.Speed.Y < 0))
                    {
                        Add(new Coroutine(TempDisableCollider()));
                    }
                    else if (player.Speed.Y < 0 && Speed.Y < 0)
                    {
                        Speed.Y -= 0.7f * CollisionSpeed.Y - heartBreakerBonusSpeed.Y;
                    }

                    Speed.X = 2f * CollisionSpeed.X + heartBreakerBonusSpeed.X;

                    return;
                }
            }
        }

        player.Dashes = Math.Max(player.Dashes, 1);
    }
}
namespace Celeste.Mod.MintChocolateHelper.Entities;

public abstract class FusionHeartAbstract : Entity
{
    internal readonly Sprite sprite;
    private readonly Sprite outline;
    internal readonly Wiggler ScaleWiggler;
    private readonly Wiggler moveWiggler;
    internal static readonly ParticleType P_Regen = new(Seeker.P_Regen);
    private readonly ParticleType shineParticle;

    internal readonly Color Color;

    private float timeActive;
    private float bounceSfxDelay;
    private Vector2 moveWiggleDir;
    internal Vector2 heartBreakerBonusSpeed = Vector2.Zero;

    internal FusionHeartAbstract(EntityData data, Vector2 offset, string deafultColor, string spriteName) : base(data.Position + offset)
    {
        Color = Calc.HexToColor(data.Attr("color", deafultColor));
        float bloomStr = data.Float("bloom", 0.75f);
        bool hasLight = data.Bool("light", true);


        Add(new MirrorReflection());
        Collider = new Hitbox(16f, 16f, -8f, -8f);
        Add(new PlayerCollider(OnPlayer));

        Add(sprite = GFX.SpriteBank.Create($"{spriteName}"));
        Add(outline = GFX.SpriteBank.Create($"{spriteName}Outline"));
        sprite.SetColor(Color);

        Add(ScaleWiggler = Wiggler.Create(0.5f, 4f, f => {
            sprite.Scale = Vector2.One * (1f + f * 0.25f);
        }));

        Add(new BloomPoint(bloomStr, 16f));

        shineParticle = new ParticleType(HeartGem.P_BlueShine) {
            Color = Color
        };

        Color halfColor = Color.Lerp(Color, Color.White, 0.5f);
        Add(new VertexLight(halfColor, hasLight ? 1f : 0f, 32, 64));
        moveWiggler = Wiggler.Create(0.8f, 2f);
        moveWiggler.StartZero = true;
        Add(moveWiggler);
    }

    internal FusionHeartAbstract(Vector2 position, Color color, float bloomStr, bool hasLight, string spriteName) : base(position)
    {
        Color = color;

        Add(new MirrorReflection());
        Collider = new Hitbox(16f, 16f, -8f, -8f);
        Add(new PlayerCollider(OnPlayer));

        Add(sprite = GFX.SpriteBank.Create($"{spriteName}"));
        Add(outline = GFX.SpriteBank.Create($"{spriteName}Outline"));
        sprite.SetColor(Color);

        Add(ScaleWiggler = Wiggler.Create(0.5f, 4f, f => {
            sprite.Scale = Vector2.One * (1f + f * 0.25f);
        }));

        Add(new BloomPoint(bloomStr, 16f));

        shineParticle = new ParticleType(HeartGem.P_BlueShine) {
            Color = Color
        };

        Color halfColor = Color.Lerp(Color, Color.White, 0.5f);
        Add(new VertexLight(halfColor, hasLight ? 1f : 0f, 32, 64));
        moveWiggler = Wiggler.Create(0.8f, 2f);
        moveWiggler.StartZero = true;
        Add(moveWiggler);
    }

    public override void Update()
    {
        bounceSfxDelay -= Engine.DeltaTime;
        timeActive += Engine.DeltaTime;

        base.Update();

        sprite.Position = Vector2.UnitY * (float)Math.Sin(timeActive * 2f) * 2f + moveWiggleDir * moveWiggler.Value * -8f;

        foreach (Sprite other in (Sprite[])[outline])
        {
            other.Position = sprite.Position;
            other.Scale = sprite.Scale;
            if (other.CurrentAnimationID != sprite.CurrentAnimationID)
            {
                other.Play(sprite.CurrentAnimationID);
            }
            other.SetAnimationFrame(sprite.CurrentAnimationFrame);
        }

        if (Visible && Scene.OnInterval(0.1f))
        {
            SceneAs<Level>().Particles.Emit(shineParticle, 1, Center, Vector2.One * 8f);
        }
    }

    protected virtual void OnPlayer(Player player)
    {
        if (bounceSfxDelay <= 0f)
        {
            Audio.Play("event:/game/general/crystalheart_bounce", Position);
            bounceSfxDelay = 0.1f;
        }

        moveWiggler.Start();
        ScaleWiggler.Start();
        moveWiggleDir = (Center - player.Center).SafeNormalize(Vector2.UnitY);
        Input.Rumble(RumbleStrength.Medium, RumbleLength.Medium);
    }

    internal IEnumerator TempDisableCollider()
    {
        Collidable = false;
        yield return 5 / 60f;
        Collidable = true;
    }
}
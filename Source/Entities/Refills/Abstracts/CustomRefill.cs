namespace Celeste.Mod.MintChocolateHelper.Entities;

// Stolen By Permission From SunsetQuasar
[TrackedAs(typeof(Refill), true)]
[ConditionalObject(nameof(HeartBreakerRefill), nameof(JesusRefill), nameof(SpeedFlipRefill))]
public abstract class CustomRefill : Refill
{
    private const string AudioPath = "event:/game/general/";
    private const string TwoDashAudioPath = "event:/new_content/game/10_farewell/";

    internal PlayerCollider? playerCollider;
    private Func<Player, IEnumerator>? enumeratorGetter;
    private Func<Player, bool>? collectLogic;
    private Action? onRespawn;
    private Action? onRender;
    private Action<Player>? onCollect;
    private Action? onDeath;

    private readonly bool RefillDash;
    private readonly bool RefillStamina;
    internal bool DisableAmbientEffects;
    internal bool DisableCollectEffects;
    private readonly bool AlwaysUse;
    private readonly bool DontRemove = false;

    internal float RespawnTime;
    private readonly int DashCount;
    private readonly string PulseFlag;

    protected CustomRefill(Vector2 position, bool fixedDashes, bool oneUse, string pulseFlag)
        : base(position, fixedDashes, oneUse)
    {
        Get<PlayerCollider>()?.RemoveSelf();
        Add(playerCollider = new PlayerCollider(ReplacedOnPlayer));
        collectLogic = DefaultCollectLogic;

        DashCount = fixedDashes ? 2 : 1;
        RefillDash = true;
        RefillStamina = true;
        DisableAmbientEffects = false;
        DisableCollectEffects = false;
        RespawnTime = 2.5f;
        AlwaysUse = false;
        PulseFlag = pulseFlag;
    }


    [OnInitialize]
    public static void Initialize() => Tracker.AddTypeToTracker(typeof(Refill));

    [ConditionalOnLoad]
    public static void BaseLoad()
    {
        Everest.Events.Player.OnDie += PlayerOnOnDie;
        IL.Celeste.Refill.Respawn += RefillOnRespawn;
    }

    [OnUnload]
    public static void BaseUnload()
    {
        Everest.Events.Player.OnDie -= PlayerOnOnDie;
        IL.Celeste.Refill.Respawn -= RefillOnRespawn;
    }


    private static void PlayerOnOnDie(Player obj) => ResetAllRefills();

    internal static void ResetAllRefills()
    {
        foreach (Refill refill in MSearch.GetEntities<Refill>())
        {
            if (refill is CustomRefill cr) cr.onDeath?.Invoke();
        }
    }

    private static void RefillOnRespawn(ILContext il)
    {
        ILCursor cursor = new(il);

        cursor.EmitLdarg0();
        cursor.EmitDelegate(RefillRespawnWasNeverAnOnHook);

        while (cursor.TryGotoNextBestFit(MoveTypes.AfterMatch, static instr => instr.MatchLdstr(out _)))
        {
            cursor.EmitLdarg0();
            cursor.EmitDelegate(ReplaceRespawnAudio);
        }
    }

    private static void RefillRespawnWasNeverAnOnHook(Refill refill)
    {
        if (refill is CustomRefill cr) cr.onRespawn?.Invoke();
    }

    private static string ReplaceRespawnAudio(string orig, Refill refill)
    {
        if (refill is CustomRefill)
        {
            if (orig.EndsWith("diamond_return")) return $"{AudioPath}diamond_return";
            if (orig.EndsWith("pinkdiamond_return")) return $"{TwoDashAudioPath}diamond_return";
        }

        return orig;
    }

    public override void Update()
    {
        base.Update();
        if (respawnTimer > 0f)
        {
            respawnTimer -= Engine.DeltaTime;
            if (respawnTimer <= 0f) Respawn();
        }
        else if (Scene.OnInterval(0.1f) && !DisableAmbientEffects)
        {
            level.ParticlesFG.Emit(p_glow, 1, Position, Vector2.One * 5f);
        }

        UpdateY();
        light.Alpha = DisableAmbientEffects ? 0f : Calc.Approach(light.Alpha, sprite.Visible ? 1f : 0f, 4f * Engine.DeltaTime);
        bloom.Alpha = DisableAmbientEffects ? 0f : light.Alpha * 0.8f;

        if (Scene.OnInterval(2f) && sprite.Visible)
        {
            flash.Play("flash", true);
            flash.Visible = true;
        }
    }

    public override void Render()
    {
        onRender?.Invoke();
        base.Render();
    }

    private void ReplacedOnPlayer(Player player)
    {
        if (collectLogic is null || !collectLogic(player)) return;

        MBasics.PulseFlag(PulseFlag);
        onCollect?.Invoke(player);

        if (!DisableCollectEffects)
        {
            Audio.Play(twoDashes ? $"{TwoDashAudioPath}pinkdiamond_touch" : $"{AudioPath}diamond_touch", Position);
            Input.Rumble(RumbleStrength.Medium, RumbleLength.Medium);
        }

        Collidable = false;
        Add(new Coroutine(ReplacedRefillRoutine(player)));
        respawnTimer = RespawnTime;
    }

    private IEnumerator ReplacedRefillRoutine(Player player)
    {
        Celeste.Freeze(0.05f);
        yield return null;

        level.Shake();
        sprite.Visible = false;
        flash.Visible = false;
        if (!oneUse) outline.Visible = true;
        Depth = 8999;
        if (enumeratorGetter is { }) yield return new SwapImmediately(enumeratorGetter.Invoke(player));
        yield return 0.05f;

        if (!DisableCollectEffects)
        {
            float num = player.Speed.Angle();
            level.ParticlesFG.Emit(p_shatter, 5, Position, Vector2.One * 4f, num - MathF.PI / 2f);
            level.ParticlesFG.Emit(p_shatter, 5, Position, Vector2.One * 4f, num + MathF.PI / 2f);
            SlashFx.Burst(Position, num);
        }

        if (oneUse && !DontRemove) RemoveSelf();
    }

    private bool DefaultCollectLogic(Player player) => AlwaysUse | ReplacedUseRefill(player, twoDashes);

    private bool ReplacedUseRefill(Player player, bool fixedDashes)
    {
        bool flag = false;
        int maxDashes = player.MaxDashes;
        if (fixedDashes) maxDashes = DashCount;

        if (player.Dashes < maxDashes || player.Stamina < 20f)
        {
            if (RefillDash) player.Dashes = maxDashes;
            if (RefillStamina) player.RefillStamina();
            flag = true;
        }

        return flag || AlwaysUse;
    }

    protected void SetPlayerCollider(Action<Player> replaceWith)
    {
        playerCollider = new PlayerCollider(replaceWith);
    }

    protected void SetEnumerator(Func<Player, IEnumerator> replaceWith)
    {
        enumeratorGetter = replaceWith;
    }

    protected void SetCollectLogic(Func<Player, bool> replaceWith)
    {
        collectLogic = replaceWith;
    }

    protected void SetParticles(ParticleType shatter, ParticleType regen, ParticleType glow)
    {
        p_shatter = shatter;
        p_regen = regen;
        p_glow = glow;
    }

    protected void SetOnRespawn(Action replaceWith)
    {
        onRespawn = replaceWith;
    }

    protected void SetOnRender(Action replaceWith)
    {
        onRender = replaceWith;
    }

    protected void SetOnCollect(Action<Player> replaceWith)
    {
        onCollect = replaceWith;
    }

    protected void SetOnDeath(Action replaceWith)
    {
        onDeath = replaceWith;
    }

    protected void SetTexture(string texture)
    {
        Remove(outline);
        Remove(sprite);
        Remove(flash);

        Add(outline = new Image(GFX.Game[$"{texture}outline"]));
        outline.CenterOrigin();
        outline.Visible = false;

        Add(sprite = new Sprite(GFX.Game, $"{texture}idle"));
        sprite.AddLoop("idle", "", 0.1f);
        sprite.Play("idle");
        sprite.CenterOrigin();

        Add(flash = new Sprite(GFX.Game, $"{texture}flash"));
        flash.Add("flash", "", 0.05f);
        flash.OnFinish = _ => {
            flash.Visible = false;
        };
        flash.CenterOrigin();
    }
}
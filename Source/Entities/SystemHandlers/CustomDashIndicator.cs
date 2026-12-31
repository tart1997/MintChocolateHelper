namespace Celeste.Mod.MintChocolateHelper.Entities;

//ALL CREDITS FOR THIS GO TO SNOWY
[ConditionalObject(nameof(HeartBreakerRefill), nameof(SpeedFlipRefill), nameof(JesusRefill))]
public class CustomDashIndicator : Entity
{
    private struct Indicator
    {
        public MTexture Texture;
        public Func<Player, bool> Condition;
    }

    private bool Enabled;
    private static bool GrabbyEnabled => Settings.Instance.GrabMode == GrabModes.Toggle && Input.GrabCheck;
    private static float RenderPos => GrabbyEnabled ? 29f : 21f;

    private readonly Wiggler Wiggler;
    private readonly List<Indicator> Indicators = [];

    public CustomDashIndicator()
    {
        Depth = -1000001;

        AddTag(Tags.Global);
        AddTag(Tags.PauseUpdate);
        AddTag(Tags.TransitionUpdate);

        Add(Wiggler = Wiggler.Create(0.1f, 0.3f));

        CreateIndicators();
    }

    private void CreateIndicators()
    {
        Indicators.Add(new Indicator {
            Texture = GFX.Game["Indicators/MintChocolateHelper/brokenHeart"],
            Condition = player => player.HasRefillEffect<HeartBreakerRefill.HeartBreakerDash>()
        });

        Indicators.Add(new Indicator {
            Texture = GFX.Game["Indicators/MintChocolateHelper/doubleArrows"],
            Condition = player => player.HasRefillEffect<SpeedFlipRefill.SpeedFlipJump>()
                                  && MintChocolateHelperModuleSession.SpeedFlipRefillStack.TryPeek(out SpeedFlipRefill? result)
                                  && !result.DisableCollectEffects
        });

        Indicators.Add(new Indicator {
            Texture = GFX.Game["Indicators/MintChocolateHelper/cross"],
            Condition = player => player.HasRefillEffect<JesusRefill.JesusDash>()
        });
    }

    public override void Update()
    {
        base.Update();

        bool isVisible = false;
        if (!SceneAs<Level>().InCutscene)
        {
            Player? entity = Scene.GetPlayer();
            if (entity is { Dead: false } && MintChocolateHelperModule.Settings.ShowCustomDashIndicators) isVisible = true;
        }

        if (isVisible != Enabled)
        {
            Enabled = isVisible;
            Wiggler.Start();
        }
    }

    public override void Render()
    {
        base.Render();

        Player? player = Scene.GetPlayer();
        if (!Enabled || player == null) return;

        Indicator[] activeIndicators = [.. Indicators.Where(i => i.Condition(player))];
        if (activeIndicators.Length == 0) return;

        Vector2 scale = Vector2.One * (1f + Wiggler.Value * 0.2f);

        const float width = 8f;
        const float spacing = 2f;
        const float step = width + spacing;

        int indicatorsCount = activeIndicators.Length;

        float totalWidth = indicatorsCount * width + (indicatorsCount - 1) * spacing;
        Vector2 basePos = new(player.X, player.Y - RenderPos);

        float startX = basePos.X - totalWidth / 2f + width / 2f;

        for (int i = 0; i < indicatorsCount; i++)
        {
            float x = startX + i * step;
            activeIndicators[i].Texture.DrawJustified(new Vector2(x, basePos.Y), new Vector2(0.5f, 1f), Color.White, scale);
        }
    }

    [ConditionalOnLoad]
    internal static void Load() => Everest.Events.Level.OnLoadLevel += LevelOnOnLoadLevel;

    [OnUnload]
    internal static void Unload() => Everest.Events.Level.OnLoadLevel -= LevelOnOnLoadLevel;

    private static void LevelOnOnLoadLevel(Level level, Player.IntroTypes playerIntro, bool isFromLoader) => level.Add(new CustomDashIndicator());
}
namespace Celeste.Mod.MintChocolateHelper.Entities;

[Tracked]
[ConditionalObject]
[CustomEntity("MintChocolateHelper/StylegroundsWhilePaused", "MintChocolateHelper/StylegroundsWhilePausedController")]
public class StylegroundsWhilePausedController : Entity
{
    private readonly string updateTag;
    public StylegroundsWhilePausedController(EntityData data, Vector2 offset) : base(data.Position + offset) => updateTag = data.Attr("updateTag");

    public override void Awake(Scene scene) => AddTag(Tags.PauseUpdate);

    public override void Update()
    {
        foreach (Backdrop backdrop in SceneAs<Level>().AllBackdrops.Where(backdrop => Scene.Paused && backdrop.Tags.Contains(updateTag)))
        {
            backdrop.Update(Scene);
        }
    }

    [ConditionalOnLoad]
    internal static void Load() => IL.Celeste.Level.Update += LevelOnUpdate;

    [OnUnload]
    internal static void Unload() => IL.Celeste.Level.Update -= LevelOnUpdate;

    private static void LevelOnUpdate(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_002f: call float32 Monocle.Engine::get_RawDeltaTime()
        IL_0034: sub
        IL_0035: stfld float32 Celeste.Level::unpauseTimer
        */

        cursor.TryGotoNextBestFit(MoveTypes.AfterMatch,
            static instr => instr.MatchCall<Engine>("get_RawDeltaTime"),
            static instr => instr.MatchSub(),
            static instr => instr.MatchStfld<Level>("unpauseTimer")
        ).ThrowOnFailure(il);

        cursor.EmitDelegate(UpdateBackdrops);
    }

    private static void UpdateBackdrops()
    {
        if (MSearch.IfNone(out StylegroundsWhilePausedController? SWPController)) return;
        Level level = SWPController.SceneAs<Level>();

        foreach (Backdrop backdrop in level.AllBackdrops.Where(backdrop => backdrop.Tags.Contains(SWPController.updateTag)))
        {
            backdrop.Update(level);
        }
    }
}
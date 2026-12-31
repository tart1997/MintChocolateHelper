using Celeste.Mod.MintChocolateHelper.Triggers;

namespace Celeste.Mod.MintChocolateHelper.Entities;

[Tracked]
[ConditionalObject(nameof(JesusRefill), nameof(CancelDeathTrigger))]
[CustomEntity("MintChocolateHelper/DisableQuickRespawn", "MintChocolateHelper/DisableQuickRespawnController")]
public class DisableQuickRespawnController : Entity
{
    private readonly string DisableFlag;
    public DisableQuickRespawnController(EntityData data, Vector2 offset) : base(data.Position + offset) => DisableFlag = data.Attr("disableFlag");


    [ConditionalOnLoad]
    internal static void Load() => IL.Celeste.PlayerDeadBody.Update += PlayerDeadBodyOnUpdate;

    [OnUnload]
    internal static void Unload() => IL.Celeste.PlayerDeadBody.Update -= PlayerDeadBodyOnUpdate;

    private static void PlayerDeadBodyOnUpdate(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_0006: ldsfld class Monocle.VirtualButton Celeste.Input::MenuConfirm
        IL_000b: callvirt instance bool Monocle.VirtualButton::get_Pressed()
        IL_0010: brfalse.s IL_0020
        */

        ILLabel? anythingYouWant = null;

        cursor.TryGotoNextBestFit(MoveTypes.AfterMatch,
            static instr => instr.MatchLdsfld(typeof(Input), "MenuConfirm"),
            static instr => instr.MatchCallvirt<VirtualButton>("get_Pressed"),
            instr => instr.MatchBrfalse(out anythingYouWant)
        ).ThrowOnFailure(il);

        cursor.EmitDelegate(DeadBodyCheck);
        cursor.EmitBrtrue(anythingYouWant!);
    }

    private static bool DeadBodyCheck()
        => PseudoDeathLogic.PseudoDeadDisableQuickRespawn
           || MSearch.GetEntities<DisableQuickRespawnController>().Any(t => t.DisableFlag.EvaluateAsFlagOrExpression(true));
}
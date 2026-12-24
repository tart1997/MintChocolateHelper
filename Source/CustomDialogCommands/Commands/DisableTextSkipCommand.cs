namespace Celeste.Mod.MintChocolateHelper.CustomDialogCommands.Commands;

public class DisableTextSkipCommand : CustomCommand
{
    private static bool DisableTextSkip;

    protected override Dictionary<string, CustomCommandTrigger> GetCommandStrings() => new() {
        [">/>"] = new DisableTextSkipTrigger(),
        [">>>"] = new DisableTextSkipTrigger(false)
    };

    private class DisableTextSkipTrigger : CustomCommandTrigger
    {
        private readonly bool Active;
        internal DisableTextSkipTrigger(bool active = true) => Active = active;

        public override CCTAction GetReadAction(NodeTypes node) => node switch {
            NodeTypes.Self => () => DisableTextSkip = Active,
            _ => DoNothing
        };

        public override void ResetCommand() => DisableTextSkip = false;
    }


    private static ILHook DisableSkip_SkipDialog;

    [ConditionalOnLoad]
    internal static void Load()
        => DisableSkip_SkipDialog ??= new ILHook(typeof(Textbox)
            .GetMethod(nameof(Textbox.SkipDialog), BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetStateMachineTarget()!, DisableSkipDialog);

    [OnUnload]
    internal static void Unload()
    {
        DisableSkip_SkipDialog?.Dispose();
        DisableSkip_SkipDialog = null;
    }


    private static void DisableSkipDialog(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_002c: ldloc.1
        IL_002d: ldfld bool Celeste.Textbox::canSkip
        IL_0032: brfalse IL_009e
        */

        ILLabel label = null;

        while (cursor.TryGotoNextBestFit(MoveType.After,
            static instr => instr.MatchLdloc1(),
            static instr => instr.MatchLdfld<Textbox>("canSkip"),
            instr => instr.MatchBrfalse(out label)))
        {
            cursor.EmitDelegate(DisableSkip);
            cursor.EmitBrtrue(label);
        }
    }

    private static bool DisableSkip() => DisableTextSkip;
}
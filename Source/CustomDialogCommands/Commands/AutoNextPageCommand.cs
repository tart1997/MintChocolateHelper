namespace Celeste.Mod.MintChocolateHelper.CustomDialogCommands.Commands;

public class AutoNextPageCommand : CustomCommand
{
    private static bool AutoNextPage;

    protected override Dictionary<string, CustomCommandTrigger> GetCommandStrings() => new() {
        ["==>"] = new AutoNextPageTrigger(),
        ["-->"] = new AutoNextPageTrigger(false)
    };

    private class AutoNextPageTrigger : CustomCommandTrigger
    {
        private readonly bool Active;
        internal AutoNextPageTrigger(bool active = true) => Active = active;

        public override CCTAction GetReadAction(NodeTypes node) => node switch {
            NodeTypes.Self => () => AutoNextPage = Active,
            _ => DoNothing
        };

        public override void ResetCommand() => AutoNextPage = false;
    }


    [ConditionalOnLoad]
    internal static void Load() => IL.Celeste.Textbox.ContinuePressed += TextboxOnContinuePressed;

    [OnUnload]
    internal static void Unload() => IL.Celeste.Textbox.ContinuePressed -= TextboxOnContinuePressed;


    private static void TextboxOnContinuePressed(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_0000: ldarg.0
        IL_0001: ldfld bool Celeste.Textbox::autoPressContinue
        IL_0006: brtrue.s IL_002c
        */

        ILLabel label = null;

        cursor.TryGotoNextBestFit(MoveType.After,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<Textbox>("autoPressContinue"),
            instr => instr.MatchBrtrue(out label)
        ).ThrowOnFailure(il);

        cursor.EmitLdarg0();
        cursor.EmitDelegate(AutoNext);
        cursor.EmitBrtrue(label);
    }

    private static bool AutoNext(Textbox textbox) => AutoNextPage && textbox.waitingForInput;
}
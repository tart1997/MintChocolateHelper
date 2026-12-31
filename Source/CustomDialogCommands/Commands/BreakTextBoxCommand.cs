namespace Celeste.Mod.MintChocolateHelper.CustomDialogCommands;

public class BreakTextBoxCommand : CustomCommand
{
    private static bool DisableLineLimit;
    private static bool JustifyTextDownwards;
    private static bool DisableTextShrink;

    protected override Dictionary<string, CustomCommandTrigger> GetCommandStrings() => new() {
        ["vvv"] = new BreakTextBoxTrigger(),
        ["VVV"] = new BreakTextBoxTrigger(true)
    };

    private class BreakTextBoxTrigger : CustomCommandTrigger
    {
        private readonly bool ShouldDisableTextShrink;

        internal BreakTextBoxTrigger(bool disableTextShrink = false) => ShouldDisableTextShrink = disableTextShrink;


        public override CCTAction GetParseAction(NodeTypes node) => node switch {
            NodeTypes.Self => () => DisableLineLimit = true,
            NodeTypes.NewPage => () => DisableLineLimit = false,
            _ => DoNothing
        };

        public override CCTAction GetWhileOnPageAction(NodeTypes node) => node switch {
            NodeTypes.Self => () => {
                JustifyTextDownwards = true;
                DisableTextShrink = ShouldDisableTextShrink;
            },
            _ => DoNothing
        };

        public override void ResetCommand()
        {
            DisableLineLimit = false;
            JustifyTextDownwards = false;
            DisableTextShrink = false;
        }
    }


    [ConditionalOnLoad]
    internal static void Load()
    {
        IL.Celeste.FancyText.AddNewLine += SkipAddNewPage;
        IL.Celeste.Textbox.Render += JustifyTextDownHook;
    }

    [OnUnload]
    internal static void Unload()
    {
        IL.Celeste.FancyText.AddNewLine -= SkipAddNewPage;
        IL.Celeste.Textbox.Render -= JustifyTextDownHook;
    }

    private static void SkipAddNewPage(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_0032: ldarg.0
        IL_0033: ldfld int32 Celeste.FancyText::currentLine
        IL_0038: ldarg.0
        IL_0039: ldfld int32 Celeste.FancyText::linesPerPage
        IL_003e: ble.s IL_007e
        */

        ILLabel? jumpToNewline = null;

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<FancyText>("currentLine"),
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<FancyText>("linesPerPage"),
            instr => instr.MatchBle(out jumpToNewline)
        ).ThrowOnFailure(il);

        cursor.EmitLdsfld(typeof(BreakTextBoxCommand).GetField(nameof(DisableLineLimit), BindingFlags.NonPublic | BindingFlags.Static)!);
        cursor.EmitBrtrue(jumpToNewline!);
    }

    private static void JustifyTextDownHook(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_04f0: ldarg.0
        IL_04f1: ldfld class Celeste.FancyText/Text Celeste.Textbox::text
        IL_04f6: ldloc.3
        IL_04f7: ldloc.s 8
        IL_04f9: call valuetype [FNA]Microsoft.Xna.Framework.Vector2 [FNA]Microsoft.Xna.Framework.Vector2::op_Addition(valuetype [FNA]Microsoft.Xna.Framework.Vector2, valuetype [FNA]Microsoft.Xna.Framework.Vector2)
        */

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<Textbox>("text"),
            static instr => instr.MatchLdloc3(),
            static instr => instr.MatchLdloc(8),
            static instr => instr.MatchCall<Vector2>("op_Addition")
        ).ThrowOnFailure(il);

        ILLabel IfBranchEnd = cursor.DefineLabel();

        cursor.EmitLdsfld(typeof(BreakTextBoxCommand).GetField(nameof(JustifyTextDownwards), BindingFlags.NonPublic | BindingFlags.Static)!);
        cursor.EmitBrtrue(IfBranchEnd);


        /*
        IL_0526: ldloc.1
        IL_0527: ldarg.0
        IL_0528: callvirt instance int32 Celeste.Textbox::get_Start()
        IL_052d: ldc.i4 2147483647
        IL_0532: callvirt instance void Celeste.FancyText/Text::Draw(valuetype [FNA]Microsoft.Xna.Framework.Vector2, valuetype [FNA]Microsoft.Xna.Framework.Vector2, valuetype [FNA]Microsoft.Xna.Framework.Vector2, float32, int32, int32)
        */

        cursor.TryGotoNextBestFit(MoveTypes.AfterMatch,
            instr => instr.MatchLdloc1(),
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchCallvirt<Textbox>("get_Start"),
            static instr => instr.MatchLdcI4(int.MaxValue),
            static instr => instr.MatchCallvirt<FancyText.Text>("Draw")
        ).ThrowOnFailure(il);

        cursor.MarkLabel(IfBranchEnd);
        cursor.EmitLdloc(1);
        cursor.EmitLdloc(10);
        cursor.EmitLdloc(3);
        cursor.EmitLdloc(8);
        cursor.EmitLdloc(9);
        cursor.EmitDelegate(JustifyTextDown);
    }

    private static void JustifyTextDown(float num, float num6, Vector2 vector, Vector2 vector2, Vector2 vector3)
    {
        if (!JustifyTextDownwards) return;
        Textbox? textbox = MSearch.GetEntity<Textbox>(true);
        if (textbox == null) return;

        Vector2 vec9000 = vector + vector2
                                 + vector3 - new Vector2(0, textbox.linesPerPage * textbox.lineHeight / 2)
                                           - Vector2.UnitY * 1.5f;

        if (DisableTextShrink)
        {
            textbox.text.Draw(vec9000, new Vector2(0.5f, 0f), new Vector2(1f, num), num, textbox.Start);
        }
        else
        {
            textbox.text.Draw(vec9000, new Vector2(0.5f, 0f), new Vector2(1f, num) * num6, num, textbox.Start);
        }
    }
}
using static Celeste.Mod.MintChocolateHelper.CustomDialogCommands.CustomCommandTrigger;

namespace Celeste.Mod.MintChocolateHelper.CustomDialogCommands;

public static class CustomDialogCommandHooks
{
    private static readonly Dictionary<string, CustomCommandTrigger> Triggers = MReflection.McCustomCommandTypes
        .Select(CustomCommand.GetCommandStringsFromType)
        .Aggregate((current, next) => current.Concat(next))
        .ToDictionary();


    private static ILHook ParseNodes_origAddWord;
    private static ILHook ReadNodes_RunRoutine;

    [ConditionalOnLoad]
    internal static void Load()
    {
        IL.Celeste.FancyText.Parse += FancyTextOnParse;
        IL.Celeste.FancyText.AddNewLine += FancyTextOnAddNewLine;
        ParseNodes_origAddWord ??=
            new ILHook(typeof(FancyText)
                .GetMethod("orig_AddWord", BindingFlags.NonPublic | BindingFlags.Instance)!, ParseNodesInAddWord);

        On.Celeste.Textbox.RunRoutine += TextboxOnRunRoutine;
        On.Celeste.Textbox.Render += TextboxOnRender;
        ReadNodes_RunRoutine ??=
            new ILHook(typeof(Textbox)
                .GetMethod(nameof(Textbox.RunRoutine), BindingFlags.NonPublic | BindingFlags.Instance)!
                .GetStateMachineTarget()!, ReadNodesInRunRoutine);
    }

    [OnUnload]
    internal static void Unload()
    {
        IL.Celeste.FancyText.Parse -= FancyTextOnParse;
        IL.Celeste.FancyText.AddNewLine -= FancyTextOnAddNewLine;
        ParseNodes_origAddWord?.Dispose();
        ParseNodes_origAddWord = null;

        On.Celeste.Textbox.RunRoutine -= TextboxOnRunRoutine;
        On.Celeste.Textbox.Render -= TextboxOnRender;
        ReadNodes_RunRoutine?.Dispose();
        ReadNodes_RunRoutine = null;
    }

    private static void FancyTextOnParse(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_02bc: ldstr "/>>"
        IL_02c1: callvirt instance bool [mscorlib]System.String::Equals(string)
        */

        cursor.TryGotoNextBestFit(MoveType.Before,
            static instr => instr.MatchLdstr("/>>"),
            static instr => instr.MatchCallvirt<string>("Equals")
        ).ThrowOnFailure(il);

        cursor.EmitLdarg0();
        cursor.EmitLdloc(il.Method.Body.Variables[7]);
        cursor.EmitLdloc(il.Method.Body.Variables[8]);
        cursor.EmitDelegate(AddTriggers);
        cursor.Index = 0;


        /*
        IL_0376: newobj instance void Celeste.FancyText/Portrait::.ctor()
        IL_037b: stloc.s 13
        */

        while (cursor.TryGotoNextBestFit(MoveType.Before,
            static instr => instr.MatchNewobj<FancyText.Portrait>(".ctor"),
            static instr => instr.MatchStloc(13)))
        {
            cursor.EmitLdarg0();
            cursor.EmitLdcI4((int)NodeTypes.Portrait);
            cursor.EmitDelegate(ParseNode);
            cursor.Index += 2;
        }
        cursor.Index = 0;


        /*
        IL_00dc: ldarg.0
        IL_00dd: ldfld class Celeste.FancyText/Text Celeste.FancyText::group
        IL_00e2: ldfld class [mscorlib]System.Collections.Generic.List`1<class Celeste.FancyText/Node> Celeste.FancyText/Text::Nodes
        IL_00e7: newobj instance void Celeste.FancyText/Wait::.ctor()
        */

        cursor.TryGotoNextBestFit(MoveType.Before,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<FancyText>("group"),
            static instr => instr.MatchLdfld<FancyText.Text>("Nodes"),
            static instr => instr.MatchNewobj<FancyText.Wait>(".ctor")
        ).ThrowOnFailure(il);

        cursor.EmitLdarg0();
        cursor.EmitLdcI4((int)NodeTypes.Wait);
        cursor.EmitDelegate(ParseNode);
        cursor.Index = 0;


        /*
        IL_0676: ldarg.0
        IL_0677: ldfld class Celeste.FancyText/Text Celeste.FancyText::group
        IL_067c: ldfld class [mscorlib]System.Collections.Generic.List`1<class Celeste.FancyText/Node> Celeste.FancyText/Text::Nodes
        IL_0681: newobj instance void Celeste.FancyText/Trigger::.ctor()
        */

        cursor.TryGotoNextBestFit(MoveType.Before,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<FancyText>("group"),
            static instr => instr.MatchLdfld<FancyText.Text>("Nodes"),
            static instr => instr.MatchNewobj<FancyText.Trigger>(".ctor")
        ).ThrowOnFailure(il);

        cursor.EmitLdarg0();
        cursor.EmitLdcI4((int)NodeTypes.Trigger);
        cursor.EmitDelegate(ParseNode);
        cursor.Index = 0;


        /*
        IL_0231: ldarg.0
        IL_0232: ldfld class Celeste.FancyText/Text Celeste.FancyText::group
        IL_0237: ldfld class [mscorlib]System.Collections.Generic.List`1<class Celeste.FancyText/Node> Celeste.FancyText/Text::Nodes
        IL_023c: newobj instance void Celeste.FancyText/NewPage::.ctor()
        */

        cursor.TryGotoNextBestFit(MoveType.Before,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<FancyText>("group"),
            static instr => instr.MatchLdfld<FancyText.Text>("Nodes"),
            static instr => instr.MatchNewobj<FancyText.NewPage>(".ctor")
        ).ThrowOnFailure(il);

        cursor.EmitLdarg0();
        cursor.EmitLdcI4((int)NodeTypes.NewPage);
        cursor.EmitDelegate(ParseNode);
        cursor.Index = 0;


        /*
        IL_02fb: ldarg.0
        IL_02fc: ldfld class Celeste.FancyText/Text Celeste.FancyText::group
        IL_0301: ldfld class [mscorlib]System.Collections.Generic.List`1<class Celeste.FancyText/Node> Celeste.FancyText/Text::Nodes
        IL_0306: newobj instance void Celeste.FancyText/Anchor::.ctor()
        */

        cursor.TryGotoNextBestFit(MoveType.Before,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<FancyText>("group"),
            static instr => instr.MatchLdfld<FancyText.Text>("Nodes"),
            static instr => instr.MatchNewobj<FancyText.Anchor>(".ctor")
        ).ThrowOnFailure(il);

        cursor.EmitLdarg0();
        cursor.EmitLdcI4((int)NodeTypes.Anchor);
        cursor.EmitDelegate(ParseNode);
    }

    private static void FancyTextOnAddNewLine(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_0068: ldarg.0
        IL_0069: ldfld class Celeste.FancyText/Text Celeste.FancyText::group
        IL_006e: ldfld class [mscorlib]System.Collections.Generic.List`1<class Celeste.FancyText/Node> Celeste.FancyText/Text::Nodes
        IL_0073: newobj instance void Celeste.FancyText/NewPage::.ctor()
        */

        cursor.TryGotoNextBestFit(MoveType.Before,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<FancyText>("group"),
            static instr => instr.MatchLdfld<FancyText.Text>("Nodes"),
            static instr => instr.MatchNewobj<FancyText.NewPage>(".ctor")
        ).ThrowOnFailure(il);

        cursor.EmitLdarg0();
        cursor.EmitLdcI4((int)NodeTypes.NewPage);
        cursor.EmitDelegate(ParseNode);


        /*
        IL_007e: ldarg.0
        IL_007f: ldfld class Celeste.FancyText/Text Celeste.FancyText::group
        IL_0084: ldfld class [mscorlib]System.Collections.Generic.List`1<class Celeste.FancyText/Node> Celeste.FancyText/Text::Nodes
        IL_0089: newobj instance void Celeste.FancyText/NewLine::.ctor()
        */

        cursor.TryGotoNextBestFit(MoveType.Before,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<FancyText>("group"),
            static instr => instr.MatchLdfld<FancyText.Text>("Nodes"),
            static instr => instr.MatchNewobj<FancyText.NewLine>(".ctor")
        ).ThrowOnFailure(il);

        cursor.EmitLdarg0();
        cursor.EmitLdcI4((int)NodeTypes.NewLine);
        cursor.EmitDelegate(ParseNode);
    }

    private static void ParseNodesInAddWord(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_00fb: ldarg.0
        IL_00fc: ldfld class Celeste.FancyText/Text Celeste.FancyText::group
        IL_0101: ldfld class [mscorlib]System.Collections.Generic.List`1<class Celeste.FancyText/Node> Celeste.FancyText/Text::Nodes
        IL_0106: newobj instance void Celeste.FancyText/Char::.ctor()
        */

        cursor.TryGotoNextBestFit(MoveType.Before,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<FancyText>("group"),
            static instr => instr.MatchLdfld<FancyText.Text>("Nodes"),
            static instr => instr.MatchNewobj<FancyText.Char>(".ctor")
        ).ThrowOnFailure(il);

        cursor.EmitLdarg0();
        cursor.EmitLdcI4((int)NodeTypes.Char);
        cursor.EmitDelegate(ParseNode);
    }

    private static void ParseNode(FancyText text, NodeTypes nodeType)
    {
        foreach (CustomCommandTrigger trigger in Triggers.Values)
        {
            trigger.GetParseAction(nodeType).Invoke();
        }
    }

    private static void AddTriggers(FancyText text, string commandString, List<string> parameters)
    {
        DynamicData textData = DynamicData.For(text);
        FancyText.Text? group = textData.Get<FancyText.Text?>("group");
        if (group is null) return;

        foreach (CustomCommandTrigger trigger in Triggers.Keys
            .Where(registeredCommandString => registeredCommandString == commandString)
            .Select(registeredCommandString => Triggers[registeredCommandString]))
        {
            trigger.Params = [.. parameters];
            group.Nodes.Add(trigger);
            trigger.GetParseAction(NodeTypes.Self).Invoke();
        }
    }


    private static IEnumerator TextboxOnRunRoutine(On.Celeste.Textbox.orig_RunRoutine orig, Textbox self)
    {
        foreach (CustomCommandTrigger trigger in Triggers.Values)
        {
            trigger.ResetCommand();
        }

        yield return new SwapImmediately(orig(self));
    }

    private static void TextboxOnRender(On.Celeste.Textbox.orig_Render orig, Textbox self)
    {
        FancyText.Text text = self.text;
        HashSet<FancyText.Node> uniqueNodesOnCurrentPage = new(new TypeComparer<FancyText.Node>());

        for (int i = self.Start; i < text.Nodes.Count && text.Nodes[i] is not FancyText.NewPage; i++)
        {
            uniqueNodesOnCurrentPage.Add(text.Nodes[i]);
        }

        foreach (FancyText.Node node in uniqueNodesOnCurrentPage)
        {
            foreach (CustomCommandTrigger trigger in Triggers.Values)
            {
                if (node == trigger)
                {
                    trigger.GetWhileOnPageAction(NodeTypes.Self).Invoke();
                    continue;
                }

                foreach (NodeTypes nodeType in Enum.GetValues<NodeTypes>())
                {
                    if (node == TypeToNode[nodeType])
                    {
                        trigger.GetWhileOnPageAction(nodeType).Invoke();
                    }
                }
            }
        }

        orig(self);
    }

    private static void ReadNodesInRunRoutine(ILContext il)
    {
        ILCursor cursor = new(il);


        /*
        IL_0074: ldarg.0
        IL_0075: ldloc.1
        IL_0076: callvirt instance class [mscorlib]System.Collections.Generic.List`1<class Celeste.FancyText/Node> Celeste.Textbox::get_Nodes()
        IL_007b: ldloc.1
        IL_007c: ldfld int32 Celeste.Textbox::index
        IL_0081: callvirt instance !0 class [mscorlib]System.Collections.Generic.List`1<class Celeste.FancyText/Node>::get_Item(int32)
        IL_0086: stfld class Celeste.FancyText/Node Celeste.Textbox/'<RunRoutine>d__67'::'<current>5__4'
        */

        cursor.TryGotoNextBestFit(MoveType.After,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdloc1(),
            static instr => instr.MatchCallvirt<Textbox>("get_Nodes"),
            static instr => instr.MatchLdloc1(),
            static instr => instr.MatchLdfld<Textbox>("index"),
            static instr => instr.MatchCallvirt<List<FancyText.Node>>("get_Item"),
            static instr => instr.MatchStfld(out _)
        ).ThrowOnFailure(il);

        cursor.EmitLdloc1();
        cursor.EmitDelegate(CheckForOnReadAction);
    }

    private static void CheckForOnReadAction(Textbox self)
    {
        FancyText.Node currentNode = self.Nodes[self.index];

        foreach (CustomCommandTrigger trigger in Triggers.Values)
        {
            if (currentNode == trigger)
            {
                trigger.GetReadAction(NodeTypes.Self).Invoke();
                return;
            }

            foreach (NodeTypes nodeType in Enum.GetValues<NodeTypes>())
            {
                if (currentNode == TypeToNode[nodeType])
                {
                    trigger.GetReadAction(nodeType).Invoke();
                    return;
                }
            }
        }
    }
}
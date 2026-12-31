using static Celeste.Mod.MintChocolateHelper.CustomDialogCommands.CustomCommandTrigger;

namespace Celeste.Mod.MintChocolateHelper.CustomDialogCommands;

public static class CustomDialogCommandHooks
{
    private static readonly Dictionary<string, CustomCommandTrigger> Triggers = MReflection.McCustomCommandTypes
        .Select(CustomCommand.GetCommandStringsFromType)
        .Aggregate((current, next) => current.Concat(next))
        .ToDictionary();


    private static ILHook? ParseNodes_origAddWord;
    private static ILHook? ReadNodes_RunRoutine;

    [ConditionalOnLoad]
    internal static void Load()
    {
        IL.Celeste.FancyText.Parse += FancyTextOnParse;
        IL.Celeste.FancyText.AddNewLine += FindNodesInAddNewLine;
        ParseNodes_origAddWord ??=
            new ILHook(typeof(FancyText)
                .GetMethod("orig_AddWord", BindingFlags.NonPublic | BindingFlags.Instance)!, FindNodesInAddWord);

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
        IL.Celeste.FancyText.AddNewLine -= FindNodesInAddNewLine;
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

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdstr("/>>"),
            static instr => instr.MatchCallvirt<string>("Equals")
        ).ThrowOnFailure(il);

        cursor.EmitLdarg0();
        cursor.EmitLdloc(il.Method.Body.Variables[7]);
        cursor.EmitLdloc(il.Method.Body.Variables[8]);
        cursor.EmitDelegate(AddTriggers);
        cursor.ResetCursor();

        cursor.FindNode<FancyText.Portrait>(NodeTypes.Portrait);
        cursor.FindNode<FancyText.Wait>(NodeTypes.Wait);
        cursor.FindNode<FancyText.Trigger>(NodeTypes.Trigger);
        cursor.FindNode<FancyText.NewPage>(NodeTypes.NewPage);
        cursor.FindNode<FancyText.Anchor>(NodeTypes.Anchor);
    }

    private static void FindNodesInAddNewLine(ILContext il)
    {
        ILCursor cursor = new(il);

        cursor.FindNode<FancyText.NewPage>(NodeTypes.NewPage);
        cursor.FindNode<FancyText.NewLine>(NodeTypes.NewLine);
    }

    private static void FindNodesInAddWord(ILContext il)
    {
        new ILCursor(il).FindNode<FancyText.Char>(NodeTypes.Char);
    }


    /*
    Finds Every Declaration of a new FancyText.Node and add code that runs every associated ParseAction
    */

    private static void FindNode<T>(this ILCursor cursor, NodeTypes nodeType) where T : FancyText.Node
    {
        if (nodeType is NodeTypes.Portrait)
        {
            while (cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
                static instr => instr.MatchNewobj<FancyText.Portrait>(".ctor"),
                static instr => instr.MatchStloc(13)))
            {
                cursor.EmitLdarg0();
                cursor.EmitLdcI4((int)nodeType);
                cursor.EmitDelegate(ParseNode);
                cursor.Index += 2;
            }

            cursor.ResetCursor();
            return;
        }

        cursor.TryGotoNextBestFit(MoveTypes.BeforeMatchAfterLabel,
            static instr => instr.MatchLdarg0(),
            static instr => instr.MatchLdfld<FancyText>("group"),
            static instr => instr.MatchLdfld<FancyText.Text>("Nodes"),
            static instr => instr.MatchNewobj<T>(".ctor")
        ).ThrowOnFailure(cursor.Context);

        cursor.EmitLdarg0();
        cursor.EmitLdcI4((int)nodeType);
        cursor.EmitDelegate(ParseNode);
        cursor.ResetCursor();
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

        cursor.TryGotoNextBestFit(MoveTypes.AfterMatch,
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
namespace Celeste.Mod.MintChocolateHelper.CustomDialogCommands;

[CustomCommand]
public abstract class CustomCommand
{
    [UsedImplicitly]
    protected abstract Dictionary<string, CustomCommandTrigger> GetCommandStrings();

    internal static IEnumerable<KeyValuePair<string, CustomCommandTrigger>> GetCommandStringsFromType(Type type) =>
        type.GetMethod("GetCommandStrings", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SimpleInvoke<IEnumerable<KeyValuePair<string, CustomCommandTrigger>>>
                (type.GetConstructors().First().Invoke([]));
}

public abstract class CustomCommandTrigger : FancyText.Trigger
{
    public enum NodeTypes
    {
        Self,
        Char,
        Portrait,
        Wait,
        Trigger,
        NewLine,
        NewPage,
        Anchor
    }

    public static readonly Dictionary<NodeTypes, FancyText.Node> TypeToNode = new() {
        [NodeTypes.Self] = null,
        [NodeTypes.Char] = new FancyText.Char(),
        [NodeTypes.Portrait] = new FancyText.Portrait(),
        [NodeTypes.Wait] = new FancyText.Wait(),
        [NodeTypes.Trigger] = new FancyText.Trigger(),
        [NodeTypes.NewLine] = new FancyText.NewLine(),
        [NodeTypes.NewPage] = new FancyText.NewPage(),
        [NodeTypes.Anchor] = new FancyText.Anchor()
    };


    public delegate void CCTAction();

    protected static readonly CCTAction DoNothing = () => { };

    public virtual CCTAction GetParseAction(NodeTypes node) => DoNothing;
    public virtual CCTAction GetReadAction(NodeTypes node) => DoNothing;
    public virtual CCTAction GetWhileOnPageAction(NodeTypes node) => DoNothing;
    public virtual void ResetCommand() { }


    public string[] Params = [];
    protected CustomCommandTrigger(bool silent = true) => Silent = silent;
}
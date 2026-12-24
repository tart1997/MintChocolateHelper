using System.Globalization;

namespace Celeste.Mod.MintChocolateHelper.CustomDialogCommands.Commands;

public class BetterAnchorCommand : CustomCommand
{
    protected override Dictionary<string, CustomCommandTrigger> GetCommandStrings() => new() {
        ["BetterAnchor"] = new BetterAnchorTrigger(),
        ["BetterAnchorSilent"] = new BetterAnchorTrigger(true)
    };

    private class BetterAnchorTrigger : CustomCommandTrigger
    {
        internal BetterAnchorTrigger(bool silent = false) : base(silent) { }

        public override CCTAction GetReadAction(NodeTypes node) => node switch {
            NodeTypes.Self => () => MBasics.SummonCoroutine(MoveTextbox()),
            _ => DoNothing
        };

        private IEnumerator MoveTextbox()
        {
            if (Params.Length != 2) yield return null;

            Textbox textbox = MSearch.GetEntity<Textbox>(true);
            while (!Silent && textbox?.ease != 0f)
            {
                yield return null;
            }

            float.TryParse(Params[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float X);
            float.TryParse(Params[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float Y);
            textbox?.RenderOffset = new Vector2(X, Y);
        }
    }
}
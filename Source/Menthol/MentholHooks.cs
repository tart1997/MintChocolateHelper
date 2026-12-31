using Mono.Cecil;
using Mono.Cecil.Cil;
using MethodBody = Mono.Cecil.Cil.MethodBody;

namespace Celeste.Mod.MintChocolateHelper.Menthol;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
internal static class MHooks
{
    internal static VariableDefinition AddVariable(this MethodBody self, TypeReference type)
    {
        VariableDefinition variable = new(type);
        self.Variables.Add(variable);
        return variable;
    }

    internal static void ResetCursor(this ILCursor cursor) => cursor.Index = 0;

    extension(bool attemptedHook)
    {
        internal void ThrowOnFailure(ILContext il)
        {
            if (attemptedHook) return;
            throw new HookException(il);
        }

        internal void ThrowOnFailure(ILContext il, string message)
        {
            if (attemptedHook) return;
            throw new HookException(il, message);
        }
    }
}

internal static class MoveTypes
{
    internal const MoveType BeforeMatch = MoveType.Before;
    internal const MoveType BeforeMatchAfterLabel = MoveType.AfterLabel;
    internal const MoveType AfterMatch = MoveType.After;
}
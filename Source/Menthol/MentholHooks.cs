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

    extension(bool attemptedHook)
    {
        internal void ThrowOnFailure(ILContext il)
        {
            if (!attemptedHook) throw new HookException(il);
        }

        internal void ThrowOnFailure(ILContext il, string message)
        {
            if (!attemptedHook) throw new HookException(il, message);
        }
    }
}
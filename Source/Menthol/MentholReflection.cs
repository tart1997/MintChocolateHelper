using Celeste.Mod.MintChocolateHelper.CustomDialogCommands;
using Celeste.Mod.MintChocolateHelper.Misc;
using ModInteropImportGenerator;

namespace Celeste.Mod.MintChocolateHelper.Menthol;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
internal static class MReflection
{
    internal const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

    #region Mint Chocolate Helper Reflection Hell <3
    internal static readonly Type[] AllMcTypes = typeof(MintChocolateHelperModule).Assembly.GetTypes();
    internal static readonly Type[] McModInteropTypes = [.. AllMcTypes.Where(type => type.Namespace == "Celeste.Mod.MintChocolateHelper.ModInterop").WithAttribute<GenerateImportsAttribute>()];
    internal static readonly Type[] McCustomCommandTypes = [.. AllMcTypes.Where(type => type.Namespace == "Celeste.Mod.MintChocolateHelper.CustomDialogCommands.Commands").WithAttribute<CustomCommandAttribute>()];
    internal static readonly Type[] McConditionalObjectTypes = [.. AllMcTypes.WithAttribute<ConditionalObjectAttribute>()];

    internal static readonly MethodInfo[] McMethodsToUnInline = [.. AllMcTypes.SelectMany(type => type.GetAllCustomAttributes<TryDisableInliningAttribute>().Select(attribute => attribute.Method))];
    internal static readonly MethodInfo[] McModInteropMethods = [.. McModInteropTypes.Select(type => type.GetMethod("Load", BindingFlags.Static | BindingFlags.NonPublic))];
    internal static readonly MethodInfo[] McAllConditionalLoadMethods = [.. AllMcTypes.SelectMany(type => type.GetMethodsWithAttribute<ConditionalOnLoadAttribute>())];
    internal static readonly MethodInfo[] McCustomCommandUnloadMethods = [.. McCustomCommandTypes.Select(type => type.GetMethodWithAttribute<OnUnloadAttribute>())];

    internal static readonly Dictionary<MethodInfo, string[]> AllLoadableCustomCommands = McCustomCommandTypes.Select(type => (
        type.GetMethodWithAttribute<ConditionalOnLoadAttribute>(),
        CustomCommand.GetCommandStringsFromType(type).Select(dict => dict.Key).Select(x => $"{{{x}}}").ToArray()
    )).Where(KvPair => KvPair.Item1 is { }).ToDictionary();
    
    internal static readonly Dictionary<MethodInfo, string[]> AllConditionalObjects = McConditionalObjectTypes.Select(type => (
        type.GetMethodWithAttribute<ConditionalOnLoadAttribute>() ?? throw new InvalidOperationException("Conditional Object Missing Conditional OnLoad Method!"),
        type.GetCustomAttribute<ConditionalObjectAttribute>()!.Dependencies.Select(x => $"MintChocolateHelper/{x}").Union(type.GetCustomAttribute<CustomEntityAttribute>()?.IDs ?? []).ToArray()
    )).ToDictionary();
    #endregion


    extension(IEnumerable<Type> types)
    {
        internal IEnumerable<Type> WithAttribute<T>() where T : Attribute => [.. types.Where(type => type.HasAttribute<T>())];
    }

    extension(Type type)
    {
        internal bool HasAttribute<T>() where T : Attribute => type.GetCustomAttributes<T>().Any();

        internal bool HasAttribute<T>([NotNullWhen(true)] out T attribute) where T : Attribute
        {
            attribute = type.GetCustomAttributes<T>().FirstOrDefault();
            return attribute is { };
        }

        internal bool ContainsAttribute<T>() where T : Attribute => type.GetMethodsWithAttribute<T>().Any(method => method.HasAttribute<T>());

        internal IEnumerable<T> GetAllCustomAttributes<T>(BindingFlags flags = All) where T : Attribute => [.. type.GetMethods(flags).WithAttribute<T>().SelectMany(method => method.GetCustomAttributes<T>())];

        internal IEnumerable<MethodInfo> GetMethodsWithAttribute<T>(BindingFlags flags = All) where T : Attribute => [.. type.GetMethods(flags).WithAttribute<T>()];

        [CanBeNull]
        internal MethodInfo GetMethodWithAttribute<T>(BindingFlags flags = All) where T : Attribute => type.GetMethodsWithAttribute<T>(flags).FirstOrDefault();
    }


    extension(IEnumerable<MethodInfo> methods)
    {
        internal IEnumerable<MethodInfo> WithAttribute<T>() where T : Attribute => [.. methods.Where(method => method.HasAttribute<T>())];

        internal void SimpleInvokeAll()
        {
            foreach (MethodInfo method in methods)
            {
                method.SimpleInvoke();
            }
        }
    }

    extension(MethodInfo method)
    {
        internal bool HasAttribute<T>() where T : Attribute => method.GetCustomAttributes<T>().Any();

        internal bool HasAttribute<T>([NotNullWhen(true)] out T attribute) where T : Attribute
        {
            attribute = method.GetCustomAttributes<T>().FirstOrDefault();
            return attribute is { };
        }

        internal void SimpleInvoke([CanBeNull] object obj = null, [CanBeNull] [ItemCanBeNull] object[] args = null)
        {
            method?.Invoke(obj, args);
        }

        internal T SimpleInvoke<T>([CanBeNull] object obj = null, [CanBeNull] [ItemCanBeNull] object[] args = null) => (T)method?.Invoke(obj, args);
    }
}
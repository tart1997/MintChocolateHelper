namespace Celeste.Mod.MintChocolateHelper.Misc;

[MeansImplicitUse]
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
internal class ConditionalObjectAttribute : Attribute
{
    internal readonly string[] Dependents;

    internal ConditionalObjectAttribute(params string[] dependents) => Dependents = dependents;
}

[MeansImplicitUse]
[AttributeUsage(AttributeTargets.Class)]
internal class CustomCommandAttribute : Attribute;

[MeansImplicitUse]
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
internal class ConditionalOnLoadAttribute : Attribute;

[MeansImplicitUse]
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
internal class TryDisableInliningAttribute : Attribute
{
    internal readonly MethodInfo Method;

    internal TryDisableInliningAttribute(Type methodType, string methodName, BindingFlags flags)
        => Method = methodType.GetMethod(methodName, flags) ?? throw new Exception("Missing or Invalid MethodInfo");
}
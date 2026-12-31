using ModInteropImportGenerator;

namespace Celeste.Mod.MintChocolateHelper.ModInterop;

[GenerateImports("FrostHelper")]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
public static partial class FrostHelperImports
{
    public static partial bool IsCeilingSpring(Spring spring);
    public static partial Vector2 GetSpringSpeedMultiplier(Spring spring);

    internal static bool SafeIsCeilingSpring(Spring spring) => IsImported && IsCeilingSpring(spring);
    internal static Vector2 SafeGetSpringSpeedMultiplier(Spring spring) => IsImported ? GetSpringSpeedMultiplier(spring) : Vector2.One;


    public static partial bool TryCreateSessionExpression(string str, out object expression);
    public static partial bool GetBoolSessionExpressionValue(object expression, Session session);
    
    internal static bool EvaluateAsFlagOrExpression(this string str, bool defaultValue = false)
    {
        if (str.IsNullOrWhiteSpace()) return defaultValue;
        
        Session? session = MBasics.GetLevel()?.Session;
        if (!IsImported || session is null) return MBasics.GetFlag(str);

        return TryCreateSessionExpression(str, out object expression) ? GetBoolSessionExpressionValue(expression, session) : MBasics.GetFlag(str);
    }
}
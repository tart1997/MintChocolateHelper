namespace Celeste.Mod.MintChocolateHelper.Menthol;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
public static class MMath
{
    public enum EasingFunctions
    {
        Linear,
        SineIn,
        SineOut,
        SineInOut,
        QuadIn,
        QuadOut,
        QuadInOut,
        CubeIn,
        CubeOut,
        CubeInOut,
        QuintIn,
        QuintOut,
        QuintInOut,
        ExpoIn,
        ExpoOut,
        ExpoInOut,
        BackIn,
        BackOut,
        BackInOut,
        BigBackIn,
        BigBackOut,
        BigBackInOut,
        ElasticIn,
        ElasticOut,
        ElasticInOut,
        BounceIn,
        BounceOut,
        BounceInOut
    }

    internal static Ease.Easer GlobalEasingFunction(EasingFunctions easingFunction)
    {
        return easingFunction switch {
            EasingFunctions.Linear => Ease.Linear,
            EasingFunctions.SineIn => Ease.SineIn,
            EasingFunctions.SineOut => Ease.SineOut,
            EasingFunctions.SineInOut => Ease.SineInOut,
            EasingFunctions.QuadIn => Ease.QuadIn,
            EasingFunctions.QuadOut => Ease.QuadOut,
            EasingFunctions.QuadInOut => Ease.QuadInOut,
            EasingFunctions.CubeIn => Ease.CubeIn,
            EasingFunctions.CubeOut => Ease.CubeOut,
            EasingFunctions.CubeInOut => Ease.CubeInOut,
            EasingFunctions.QuintIn => Ease.QuintIn,
            EasingFunctions.QuintOut => Ease.QuintOut,
            EasingFunctions.QuintInOut => Ease.QuintInOut,
            EasingFunctions.ExpoIn => Ease.ExpoIn,
            EasingFunctions.ExpoOut => Ease.ExpoOut,
            EasingFunctions.ExpoInOut => Ease.ExpoInOut,
            EasingFunctions.BackIn => Ease.BackIn,
            EasingFunctions.BackOut => Ease.BackOut,
            EasingFunctions.BackInOut => Ease.BackInOut,
            EasingFunctions.BigBackIn => Ease.BigBackIn,
            EasingFunctions.BigBackOut => Ease.BigBackOut,
            EasingFunctions.BigBackInOut => Ease.BigBackInOut,
            EasingFunctions.ElasticIn => Ease.ElasticIn,
            EasingFunctions.ElasticOut => Ease.ElasticOut,
            EasingFunctions.ElasticInOut => Ease.ElasticInOut,
            EasingFunctions.BounceIn => Ease.BounceIn,
            EasingFunctions.BounceOut => Ease.BounceOut,
            EasingFunctions.BounceInOut => Ease.BounceInOut,
            _ => Ease.Linear
        };
    }

    internal static float Average(params float[] values) => values.Average();
}
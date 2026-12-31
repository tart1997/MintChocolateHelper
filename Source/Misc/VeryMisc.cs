namespace Celeste.Mod.MintChocolateHelper.Misc;

public class TypeComparer<T> : IEqualityComparer<T>
{
    public bool Equals(T? x, T? y) => x?.GetType() == y?.GetType();

    public int GetHashCode(T obj) => obj?.GetType().GetHashCode() ?? 0;
}
namespace Celeste.Mod.MintChocolateHelper.Menthol;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
internal static class MDynData
{
    extension(DynamicData data)
    {
        internal void SetTrue(string name) => data.Set(name, true);
        internal void SetFalse(string name) => data.Set(name, false);

        internal bool TryGetTrue(string name) => data.TryGet(name, out bool? boolean) && boolean == true;
        internal bool TryGetFalse(string name) => data.TryGet(name, out bool? boolean) && boolean == false;
    }
}
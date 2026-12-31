using Celeste.Mod.Registry.DecalRegistryHandlers;
using System.Xml;

namespace Celeste.Mod.MintChocolateHelper.Registry;

internal class ClockHandDecalRegistryHandler : DecalRegistryHandler
{
    public override string Name => "mint.clockHand";

    private bool AlwaysUpdate;
    private bool RandomStart;
    private bool Backwards;

    private int StopNumber;
    private float TickSpeed;
    private float TickDelay;
    private string AllowTickFlag = null!;

    private MMath.EasingFunctions easingFunction;

    [OnLoad]
    internal static void Load()
    {
        MLogging.LogVerbose($"Adding Decal Registry Handler: {nameof(ClockHandDecalRegistryHandler)}...");
        DecalRegistry.AddPropertyHandler<ClockHandDecalRegistryHandler>();
    }

    public override void Parse(XmlAttributeCollection xml)
    {
        AlwaysUpdate = GetBool(xml, "alwaysUpdate", false);
        RandomStart = GetBool(xml, "randomStart", false);
        Backwards = GetBool(xml, "backwards", false);

        StopNumber = Get(xml, "stopNumber", 12);
        TickSpeed = Get(xml, "tickSpeed", 1f);
        TickDelay = Get(xml, "delay", 0.1f);
        AllowTickFlag = GetString(xml, "allowTickFlag", "");

        easingFunction = xml.GetEnum("easingFunction", MMath.EasingFunctions.Linear);
    }

    public override void ApplyTo(Decal decal) => decal.Add(new ClockHand(AlwaysUpdate, RandomStart, Backwards, StopNumber, TickSpeed, TickDelay, AllowTickFlag, easingFunction));
}
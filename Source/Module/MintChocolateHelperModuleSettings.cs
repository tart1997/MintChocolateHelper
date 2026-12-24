namespace Celeste.Mod.MintChocolateHelper.Module;

public class MintChocolateHelperModuleSettings : EverestModuleSettings
{
    [SettingNeedsRelaunch]
    [SettingSubText("MintChocolateHelper_SettingDescription_HookLazyLoading")]
    public bool HookLazyLoading { get; set; } = true;

    [SettingNeedsRelaunch]
    [SettingSubText("MintChocolateHelper_SettingDescription_ForceUniversalAnimatedTiles")]
    public bool ForceUniversalAnimatedTiles { get; set; } = false;

    [SettingSubText("MintChocolateHelper_SettingDescription_ShowCustomDashIndicators")]
    public bool ShowCustomDashIndicators { get; set; } = true;
}
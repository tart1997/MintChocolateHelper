namespace Celeste.Mod.MintChocolateHelper.Module;

public class MintChocolateHelperModule : EverestModule
{
    internal static string ModName => "Mint Chocolate Helper";

    [UsedImplicitly]
    public static MintChocolateHelperModule Instance { get; private set; }

    private static readonly EverestModuleMetadata[] OptionalDependencies = [
        new() {
            Name = "FemtoHelper",
            Version = new Version(1, 15, 9)
        },
        new() {
            Name = "FlaglinesAndSuch",
            Version = new Version(1, 6, 65)
        },
        new() {
            Name = "VivHelper",
            Version = new Version(1, 14, 10)
        }
    ];

    [UsedImplicitly]
    internal static readonly HashSet<string> LoadedOptionalDependencies = [];

    public override Type SettingsType => typeof(MintChocolateHelperModuleSettings);
    public static MintChocolateHelperModuleSettings Settings => (MintChocolateHelperModuleSettings)Instance._Settings;

    public override Type SessionType => typeof(MintChocolateHelperModuleSession);
    public static MintChocolateHelperModuleSession Session => (MintChocolateHelperModuleSession)Instance._Session;

    public override Type SaveDataType => typeof(MintChocolateHelperModuleSaveData);
    public static MintChocolateHelperModuleSaveData SaveData => (MintChocolateHelperModuleSaveData)Instance._SaveData;

    public MintChocolateHelperModule()
    {
        Instance = this;
        #if DEBUG
            // debug builds use verbose logging
            Logger.SetLogLevel(ModName, LogLevel.Verbose);
        #else
            // release builds use info logging to reduce spam in log files
            Logger.SetLogLevel(nameof(MintChocolateHelperModule), LogLevel.Info);
        #endif
    }

    public override void Load()
    {
        McHelperMasterLoader.TryDisableInlining();
        McHelperMasterLoader.LoadOptionalDependencies(OptionalDependencies);
        McHelperMasterLoader.LoadModInterop();

        if (Everest.Flags.IsHeadless)
        {
            Utils.LogWarn("Celeste Is Headless! Loading All Hooks Unconditionally...");
            McHelperMasterLoader.InitializeHookLoader();
            McHelperMasterLoader.LoadAllHooks();
            return;
        }

        McHelperMasterLoader.FindAllConditionalObjects();
        McHelperMasterLoader.InitializeHookLoader();
    }

    public override void Unload()
    {
        Utils.LogDebug("Unloading MintChocolateHelper...");
        LoadedOptionalDependencies.Clear();
        LifecycleMethods.OnUnload();
        McHelperMasterLoader.Unload();
    }
}
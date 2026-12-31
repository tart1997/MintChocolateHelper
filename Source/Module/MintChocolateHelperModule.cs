namespace Celeste.Mod.MintChocolateHelper.Module;

public class MintChocolateHelperModule : EverestModule
{
    internal static readonly string ModName = nameof(MintChocolateHelper).SpacedPascalCase();

    public static MintChocolateHelperModule Instance { get; private set; } = null!;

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
        Logger.SetLogLevel(ModName, LogLevel.Verbose);
        #else
        Logger.SetLogLevel(ModName, LogLevel.Info);
        #endif
    }

    internal static readonly HashSet<string> LoadedOptionalDependencies = [];

    public override void Initialize() => LifecycleMethods.OnInitialize();

    public override void Load()
    {
        McHelperMasterLoader.TryDisableInlining();
        McHelperMasterLoader.CheckOptionalDependencies();
        McHelperMasterLoader.LoadModInterop();

        if (Everest.Flags.IsHeadless)
        {
            MLogging.LogWarn("Celeste Is Headless! Loading All Hooks Unconditionally...");
            McHelperMasterLoader.InitializeHookLoader();
            McHelperMasterLoader.LoadAllHooks();
            return;
        }

        if (!Settings.HookLazyLoading)
        {
            MLogging.LogWarn("Hook Lazy Loading is off! Loading All Hooks Unconditionally...");
            McHelperMasterLoader.LoadAllHooks();
            return;
        }

        McHelperMasterLoader.InitializeHookLoader();
    }

    public override void Unload()
    {
        MLogging.LogDebug("Unloading MintChocolateHelper...");
        LoadedOptionalDependencies.Clear();
        LifecycleMethods.OnUnload();
        McHelperMasterLoader.Unload();
    }
}
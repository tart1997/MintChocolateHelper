using Celeste.Mod.MintChocolateHelper.CustomDialogCommands;

namespace Celeste.Mod.MintChocolateHelper.Module;

public static class McHelperMasterLoader
{
    internal static void TryDisableInlining()
    {
        MLogging.LogDebug("Running TryDisableInlining...");

        foreach (MethodInfo method in MReflection.McMethodsToUnInline)
        {
            MLogging.LogVerbose($"UnInlining {method.DeclaringType?.FullName}.{method.Name}...");
            HookUtils.TryDisableInlining(method);
        }
    }


    internal static void CheckOptionalDependencies()
    {
        MLogging.LogDebug("Checking Optional Dependencies...");

        foreach (EverestModuleMetadata mod in MintChocolateHelperModule.Instance.Metadata.OptionalDependencies.Where(Everest.Loader.DependenciesLoaded))
        {
            MLogging.LogVerbose($"{mod.Name} is loaded...");
            MintChocolateHelperModule.LoadedOptionalDependencies.Add(mod.Name);
        }
    }

    internal static bool ModLoaded(string modName) => MintChocolateHelperModule.LoadedOptionalDependencies.Contains(modName);


    internal static void LoadModInterop()
    {
        MLogging.LogDebug("Loading ModInterop...");

        foreach (MethodInfo method in MReflection.McModInteropMethods)
        {
            MLogging.LogVerbose($"Loading {method.DeclaringType?.Name}...");
            method.SimpleInvoke();
        }
    }


    internal static void LoadAllHooks()
    {
        MLogging.LogDebug("Loading Basics...");
        LifecycleMethods.OnLoad();

        MLogging.LogDebug("Loading All Hooks...");
        foreach (MethodInfo method in MReflection.McAllConditionalLoadMethods)
        {
            MLogging.LogVerbose($"Loading {method.DeclaringType?.Name} Hooks...");
            method.SimpleInvoke();
        }
    }


    internal static void InitializeHookLoader()
    {
        MLogging.LogDebug("Loading HookLoaders...");

        MLogging.LogVerbose("Hooking LevelLoader.ctor");
        On.Celeste.LevelLoader.ctor += LevelLoader_ctor;

        MLogging.LogVerbose("Hooking Dialog.RefreshLanguages");
        On.Celeste.Dialog.RefreshLanguages += DialogOnRefreshLanguages;
    }


    public static void Unload()
    {
        MLogging.LogDebug("Unloading HookLoaders...");

        On.Celeste.LevelLoader.ctor -= LevelLoader_ctor;
        On.Celeste.Dialog.RefreshLanguages -= DialogOnRefreshLanguages;
    }


    private static void LevelLoader_ctor(On.Celeste.LevelLoader.orig_ctor orig, LevelLoader self, Session session, Vector2? startposition)
    {
        orig(self, session, startposition);

        MLogging.LogDebug("Unloading Hooks...");
        LifecycleMethods.OnUnload();

        MLogging.LogDebug("Loading Basics...");
        LifecycleMethods.OnLoad();

        MLogging.LogDebug("Loading Custom Command Hooks...");
        LoadCommandHooks();

        MLogging.LogDebug("Loading Entity Hooks...");
        LoadEntityHooks(session);
    }


    private static void DialogOnRefreshLanguages(On.Celeste.Dialog.orig_RefreshLanguages orig)
    {
        orig();

        MLogging.LogVerbose("Reloading Custom Commands...");
        CustomDialogCommandHooks.Unload();
        MReflection.McCustomCommandUnloadMethods.SimpleInvokeAll();

        LoadCommandHooks();
    }


    private static void LoadCommandHooks()
    {
        HashSet<MethodInfo> commandsToLoad = [];

        foreach (string dialog in Dialog.Language.Dialog.Values)
        {
            foreach ((MethodInfo loadMethod, string[] commandStrings) in MReflection.AllLoadableCustomCommands)
            {
                if (commandsToLoad.Contains(loadMethod)) continue;

                if (commandStrings.Any(commandString => dialog.Contains(commandString)))
                {
                    commandsToLoad.Add(loadMethod);
                }
            }
        }

        if (commandsToLoad.Count == 0) return;

        CustomDialogCommandHooks.Load();
        foreach (MethodInfo loadMethod in commandsToLoad)
        {
            MLogging.LogVerbose($"Loading {loadMethod.DeclaringType?.Name} Hooks...");
            loadMethod.SimpleInvoke();
        }
    }


    private static void LoadEntityHooks(Session session)
    {
        HashSet<MethodInfo> objectsToLoad = [];

        foreach (EntityData _object in session.MapData.Levels.SelectMany(level => level.AllUniqueObjects))
        {
            foreach ((MethodInfo loadMethod, string[] dependecyList) in MReflection.AllConditionalObjects)
            {
                if (objectsToLoad.Contains(loadMethod)) continue;

                if (dependecyList.Any(dependecy => dependecy == _object.Name))
                {
                    objectsToLoad.Add(loadMethod);
                }
            }
        }

        if (MintChocolateHelperModule.Settings.ForceUniversalAnimatedTiles)
        {
            objectsToLoad.Add(typeof(UniversalAnimatedTilesController).GetMethod(nameof(UniversalAnimatedTilesController.Load), BindingFlags.NonPublic | BindingFlags.Static)!);
        }

        if (objectsToLoad.Count == 0) return;

        foreach (MethodInfo loadMethod in objectsToLoad)
        {
            MLogging.LogVerbose($"Loading {loadMethod.DeclaringType?.Name} Hooks...");
            loadMethod.SimpleInvoke();
        }
    }
}
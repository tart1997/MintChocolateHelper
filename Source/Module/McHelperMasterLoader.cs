using ModInteropImportGenerator;

namespace Celeste.Mod.MintChocolateHelper.Module;

public static class McHelperMasterLoader
{
    internal static void TryDisableInlining()
    {
        Utils.LogDebug("Running TryDisableInlining...");

        Dictionary<Type, (string Name, BindingFlags Flags)> MethodsToUnInline = new() {
            [typeof(Platform)] = (nameof(Platform.OnShake), BindingFlags.Public | BindingFlags.Instance),
            [typeof(Player)] = (nameof(Player.DashEnd), BindingFlags.NonPublic | BindingFlags.Instance)
        };

        foreach ((Type Type, (string MethodName, BindingFlags flags)) in MethodsToUnInline)
        {
            Utils.LogVerbose($"TryDisableInlining {Type.FullName}.{MethodName}...");
            HookUtils.TryDisableInlining(Type.GetMethod(MethodName, flags));
        }
    }

    internal static void LoadOptionalDependencies(EverestModuleMetadata[] optionalDependencies)
    {
        Utils.LogDebug("Loading Optional Dependencies...");

        foreach (EverestModuleMetadata mod in optionalDependencies.Where(Everest.Loader.DependenciesLoaded))
        {
            Utils.LogVerbose($"Loading {mod.Name}...");
            MintChocolateHelperModule.LoadedOptionalDependencies.Add(mod.Name);
        }
    }

    internal static bool ModLoaded(string modName) => MintChocolateHelperModule.LoadedOptionalDependencies.Contains(modName);

    internal static void LoadModInterop()
    {
        Utils.LogDebug("Loading ModInterop...");

        foreach (Type type in ReflectionUtils.MintChocolateHelperTypes.Where(type => type.HasAttribute<GenerateImportsAttribute>()))
        {
            Utils.LogVerbose($"Loading {type.Name}...");
            type.GetMethod("Load", BindingFlags.Static | BindingFlags.NonPublic)?.SimpleInvoke();
        }
    }

    internal static void LoadAllHooks()
    {
        Utils.LogVerbose("Loading Basics...");
        LifecycleMethods.OnLoad();

        Utils.LogVerbose("Loading All Hooks...");
        foreach (Type type in ReflectionUtils.MintChocolateHelperTypes)
        {
            foreach (MethodInfo loadMethod in type.GetMethods(ReflectionUtils.All))
            {
                loadMethod.SimpleInvokeIf(loadMethod.HasAttribute<ConditionalOnLoadAttribute>());
            }
        }
    }

    private static readonly Dictionary<(Type Type, MethodInfo Load, MethodInfo UnLoad), string[]> AllCustomCommands = [];
    private static readonly Dictionary<MethodInfo, string[]> AllConditionalObjects = [];

    internal static void FindAllConditionalObjects()
    {
        Utils.LogDebug("Finding Conditional Objects...");

        AllCustomCommands.Clear();
        AllConditionalObjects.Clear();

        foreach (Type type in ReflectionUtils.MintChocolateHelperTypes)
        {
            if (type.HasAttribute<CustomCommandAttribute>())
            {
                if (type.GetField("CommandStrings", BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) is not ValueTuple<string, McTrigger>[] commandStrings) continue;

                List<string> finalCommandStrings = [];
                foreach ((string commandString, McTrigger _) in commandStrings)
                {
                    finalCommandStrings.Add(commandString);
                }

                AllCustomCommands.Add((type, type.GetMethodWithAttribute<ConditionalOnLoadAttribute>(), type.GetMethodWithAttribute<OnUnloadAttribute>()), [.. finalCommandStrings.Select(x => $"{{{x}}}")]);
            }
            else if (type.HasAttribute(out ConditionalEntityAttribute loadAttribute))
            {
                List<string> dependencies = [.. loadAttribute.Dependencies.Select(x => $"MintChocolateHelper/{x}")];

                if (type.HasAttribute(out CustomEntityAttribute entityAttribute))
                {
                    dependencies.AddRange(entityAttribute.IDs);
                }

                AllConditionalObjects.Add(type.GetMethodWithAttribute<ConditionalOnLoadAttribute>() ?? throw new InvalidOperationException("Conditional Object Missing Conditional OnLoad Method!"), [.. dependencies]);
            }
        }
    }

    internal static void InitializeHookLoader()
    {
        Utils.LogDebug("Loading HookLoaders...");

        Utils.LogVerbose("Hooking LevelLoader.ctor");
        On.Celeste.LevelLoader.ctor += LevelLoader_ctor;

        Utils.LogVerbose("Hooking Dialog.RefreshLanguages");
        On.Celeste.Dialog.RefreshLanguages += DialogOnRefreshLanguages;
    }

    public static void Unload()
    {
        On.Celeste.LevelLoader.ctor -= LevelLoader_ctor;
        On.Celeste.Dialog.RefreshLanguages -= DialogOnRefreshLanguages;
    }

    private static void LevelLoader_ctor(On.Celeste.LevelLoader.orig_ctor orig, LevelLoader self, Session session, Vector2? startposition)
    {
        orig(self, session, startposition);
        Utils.LogVerbose("Unloading Hooks...");
        LifecycleMethods.OnUnload();

        Utils.LogVerbose("Loading Basics...");
        LifecycleMethods.OnLoad();

        Utils.LogVerbose("Loading Custom Command Hooks...");
        LoadCommandHooks();

        Utils.LogVerbose("Loading Entity Hooks...");
        LoadEntityHooks(session);
    }

    private static void DialogOnRefreshLanguages(On.Celeste.Dialog.orig_RefreshLanguages orig)
    {
        orig();
        Utils.LogVerbose("Reloading Custom Commands...");

        CustomDialogCommands.Unload();
        foreach ((Type _, MethodInfo _, MethodInfo unloadMethod) in AllCustomCommands.Keys.Distinct())
        {
            unloadMethod?.SimpleInvoke();
        }

        LoadCommandHooks();
    }

    private static void LoadCommandHooks()
    {
        List<(Type, MethodInfo)> commandsToLoad = [];
        foreach (string dialog in Dialog.Language.Dialog.Values)
        {
            foreach (((Type type, MethodInfo loadMethod, MethodInfo _), string[] commandStrings) in AllCustomCommands)
            {
                if (!commandsToLoad.Contains((type, loadMethod)) && commandStrings.Any(commandString => dialog.Contains(commandString)))
                {
                    commandsToLoad.Add((type, loadMethod));
                }
            }
        }

        if (commandsToLoad.Count != 0) CustomDialogCommands.Load();
        foreach ((Type _, MethodInfo loadMethod) in commandsToLoad.Distinct())
        {
            loadMethod?.SimpleInvoke();
        }
    }

    private static void LoadEntityHooks(Session session)
    {
        List<MethodInfo> objectsToLoad = [];
        foreach (LevelData level in session.MapData.Levels)
        {
            foreach (EntityData entity in level.Entities.Distinct())
            {
                foreach ((MethodInfo loadMethod, string[] dependecyList) in AllConditionalObjects)
                {
                    if (!objectsToLoad.Contains(loadMethod) && dependecyList.Any(dependecy => dependecy == entity.Name))
                    {
                        objectsToLoad.Add(loadMethod);
                    }
                }
            }

            foreach (EntityData trigger in level.Triggers.Distinct())
            {
                foreach ((MethodInfo loadMethod, string[] dependecyList) in AllConditionalObjects)
                {
                    if (!objectsToLoad.Contains(loadMethod) && dependecyList.Any(dependecy => dependecy == trigger.Name))
                    {
                        objectsToLoad.Add(loadMethod);
                    }
                }
            }
        }

        if (MintChocolateHelperModule.Settings.ForceUniversalAnimatedTiles)
        {
            objectsToLoad.Add(typeof(UniversalAnimatedTilesController).GetMethod(nameof(UniversalAnimatedTilesController.Load), BindingFlags.NonPublic | BindingFlags.Static));
        }

        foreach (MethodInfo loadMethod in objectsToLoad.Distinct())
        {
            loadMethod?.SimpleInvoke();
        }
    }
}
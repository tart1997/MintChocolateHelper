namespace Celeste.Mod.MintChocolateHelper.Menthol;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
[SuppressMessage("Usage", "CL0015:Tracker used on untracked type")]
internal static class MSearch
{
    extension(LevelData level)
    {
        internal List<EntityData> AllObjects => [.. level.Entities.Union(level.Triggers)];

        internal List<EntityData> AllUniqueObjects => [.. level.Entities.Union(level.Triggers).DistinctBy(obj => obj.Name)];
    }

    extension(Level level)
    {
        [CanBeNull]
        internal Player GetPlayer() => level.Tracker.GetEntity<Player>();

        internal IEnumerable<T> GetEntities<T>(bool TrackIfNeeded = false) where T : Entity => (TrackIfNeeded ? level.Tracker.GetEntitiesTrackIfNeeded<T>() : level.Tracker.GetEntities<T>()).Cast<T>();

        [CanBeNull]
        internal T GetEntity<T>(bool TrackIfNeeded = false) where T : Entity => level.GetEntities<T>(TrackIfNeeded).FirstOrDefault();

        internal bool IfAny<T>(bool TrackIfNeeded = false) where T : Entity => level.GetEntities<T>(TrackIfNeeded).Any();

        internal bool IfAny<T>(out IEnumerable<T> output, bool TrackIfNeeded = false) where T : Entity
        {
            output = level.GetEntities<T>(TrackIfNeeded);
            return output.Any();
        }

        internal bool IfAny<T>([NotNullWhen(true)] out T output, bool TrackIfNeeded = false) where T : Entity
        {
            output = level.GetEntities<T>(TrackIfNeeded)?.FirstOrDefault();
            return output != null;
        }

        internal bool IfNone<T>(bool TrackIfNeeded = false) where T : Entity => !level.GetEntities<T>(TrackIfNeeded).Any();

        internal bool IfNone<T>(out IEnumerable<T> output, bool TrackIfNeeded = false) where T : Entity
        {
            output = level.GetEntities<T>(TrackIfNeeded);
            return !output.Any();
        }

        internal bool IfNone<T>([NotNullWhen(false)] out T output, bool TrackIfNeeded = false) where T : Entity
        {
            output = level.GetEntities<T>(TrackIfNeeded)?.FirstOrDefault();
            return output == null;
        }
    }

    extension(Scene scene)
    {
        [CanBeNull]
        internal Player GetPlayer() => scene.Tracker.GetEntity<Player>();

        internal IEnumerable<T> GetEntities<T>(bool TrackIfNeeded = false) where T : Entity => (TrackIfNeeded ? scene.Tracker.GetEntitiesTrackIfNeeded<T>() : scene.Tracker.GetEntities<T>()).Cast<T>();

        [CanBeNull]
        internal T GetEntity<T>(bool TrackIfNeeded = false) where T : Entity => scene.GetEntities<T>(TrackIfNeeded).FirstOrDefault();

        internal bool IfAny<T>(bool TrackIfNeeded = false) where T : Entity => scene.GetEntities<T>(TrackIfNeeded).Any();

        internal bool IfAny<T>(out IEnumerable<T> output, bool TrackIfNeeded = false) where T : Entity
        {
            output = scene.GetEntities<T>(TrackIfNeeded);
            return output.Any();
        }

        internal bool IfAny<T>([NotNullWhen(true)] out T output, bool TrackIfNeeded = false) where T : Entity
        {
            output = scene.GetEntities<T>(TrackIfNeeded)?.FirstOrDefault();
            return output != null;
        }

        internal bool IfNone<T>(bool TrackIfNeeded = false) where T : Entity => !scene.GetEntities<T>(TrackIfNeeded).Any();

        internal bool IfNone<T>(out IEnumerable<T> output, bool TrackIfNeeded = false) where T : Entity
        {
            output = scene.GetEntities<T>(TrackIfNeeded);
            return !output.Any();
        }

        internal bool IfNone<T>([NotNullWhen(false)] out T output, bool TrackIfNeeded = false) where T : Entity
        {
            output = scene.GetEntities<T>(TrackIfNeeded)?.FirstOrDefault();
            return output == null;
        }
    }

    [CanBeNull]
    internal static Player GetPlayer() => MBasics.GetLevel()?.GetPlayer();

    internal static IEnumerable<T> GetEntities<T>(bool TrackIfNeeded = false) where T : Entity => MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded);

    [CanBeNull]
    internal static T GetEntity<T>(bool TrackIfNeeded = false) where T : Entity => MBasics.GetLevel()?.GetEntity<T>(TrackIfNeeded);

    internal static bool IfAny<T>(bool TrackIfNeeded = false) where T : Entity => MBasics.GetLevel()?.IfAny<T>(TrackIfNeeded) ?? false;

    internal static bool IfAny<T>(out IEnumerable<T> output, bool TrackIfNeeded = false) where T : Entity
    {
        output = MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded);
        return output?.Any() ?? false;
    }

    internal static bool IfAny<T>([NotNullWhen(true)] out T output, bool TrackIfNeeded = false) where T : Entity
    {
        output = MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded)?.FirstOrDefault();
        return output != null;
    }

    internal static bool IfNone<T>(bool TrackIfNeeded = false) where T : Entity => MBasics.GetLevel()?.IfNone<T>(TrackIfNeeded) ?? true;

    internal static bool IfNone<T>(out IEnumerable<T> output, bool TrackIfNeeded = false) where T : Entity
    {
        output = MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded);
        return !output?.Any() ?? true;
    }

    internal static bool IfNone<T>([NotNullWhen(false)] out T output, bool TrackIfNeeded = false) where T : Entity
    {
        output = MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded)?.FirstOrDefault();
        return output == null;
    }
}
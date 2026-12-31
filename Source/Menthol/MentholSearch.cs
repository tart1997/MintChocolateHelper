namespace Celeste.Mod.MintChocolateHelper.Menthol;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
[SuppressMessage("Usage", "CL0015:Tracker used on untracked type")]
internal static class MSearch
{
    extension(LevelData? level)
    {
        internal List<EntityData> AllObjects => [.. level?.Entities.Union(level.Triggers) ?? []];

        internal List<EntityData> AllUniqueObjects => [.. level?.Entities.Union(level.Triggers).DistinctBy(obj => obj.Name) ?? []];
    }

    extension(Scene? level)
    {
        internal Player? GetPlayer() => level?.Tracker.GetEntity<Player>();

        internal IEnumerable<T> GetEntities<T>(bool TrackIfNeeded = false) where T : Entity
            => [.. ((TrackIfNeeded ? level?.Tracker.GetEntitiesTrackIfNeeded<T>() : level?.Tracker.GetEntities<T>()) ?? []).Cast<T>()];

        internal T? GetEntity<T>(bool TrackIfNeeded = false) where T : Entity => level?.GetEntities<T>(TrackIfNeeded).FirstOrDefault();

        internal bool IfAny<T>(bool TrackIfNeeded = false) where T : Entity => level?.GetEntities<T>(TrackIfNeeded).Any() ?? false;

        internal bool IfAny<T>(out IEnumerable<T> output, bool TrackIfNeeded = false) where T : Entity
        {
            output = level?.GetEntities<T>(TrackIfNeeded) ?? [];
            return output.Any();
        }

        internal bool IfAny<T>([NotNullWhen(true)] out T? output, bool TrackIfNeeded = false) where T : Entity
        {
            output = level?.GetEntities<T>(TrackIfNeeded).FirstOrDefault();
            return output != null;
        }

        internal bool IfNone<T>(bool TrackIfNeeded = false) where T : Entity => !level?.GetEntities<T>(TrackIfNeeded).Any() ?? true;

        internal bool IfNone<T>(out IEnumerable<T> output, bool TrackIfNeeded = false) where T : Entity
        {
            output = level?.GetEntities<T>(TrackIfNeeded) ?? [];
            return !output.Any();
        }

        internal bool IfNone<T>([NotNullWhen(false)] out T? output, bool TrackIfNeeded = false) where T : Entity
        {
            output = level?.GetEntities<T>(TrackIfNeeded).FirstOrDefault();
            return output == null;
        }
    }

    internal static Player? GetPlayer() => MBasics.GetLevel()?.Tracker.GetEntity<Player>();

    internal static IEnumerable<T> GetEntities<T>(bool TrackIfNeeded = false) where T : Entity => [..
        ((TrackIfNeeded ? MBasics.GetLevel()?.Tracker.GetEntitiesTrackIfNeeded<T>() : MBasics.GetLevel()?.Tracker.GetEntities<T>()) ?? []).Cast<T>()];

    internal static T? GetEntity<T>(bool TrackIfNeeded = false) where T : Entity
        => MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded).FirstOrDefault();

    internal static bool IfAny<T>(bool TrackIfNeeded = false) where T : Entity => MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded).Any() ?? false;

    internal static bool IfAny<T>(out IEnumerable<T> output, bool TrackIfNeeded = false) where T : Entity
    {
        output = MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded) ?? [];
        return output.Any();
    }

    internal static bool IfAny<T>([NotNullWhen(true)] out T? output, bool TrackIfNeeded = false) where T : Entity
    {
        output = MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded).FirstOrDefault();
        return output != null;
    }

    internal static bool IfNone<T>(bool TrackIfNeeded = false) where T : Entity => !MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded).Any() ?? true;

    internal static bool IfNone<T>(out IEnumerable<T> output, bool TrackIfNeeded = false) where T : Entity
    {
        output = MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded) ?? [];
        return !output.Any();
    }

    internal static bool IfNone<T>([NotNullWhen(false)] out T? output, bool TrackIfNeeded = false) where T : Entity
    {
        output = MBasics.GetLevel()?.GetEntities<T>(TrackIfNeeded).FirstOrDefault();
        return output == null;
    }
}
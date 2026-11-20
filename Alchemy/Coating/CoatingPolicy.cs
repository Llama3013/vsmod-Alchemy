using System;
using System.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Alchemy
#pragma warning restore IDE0130 // Namespace does not match folder structure
{
    public static class CoatingPolicy
    {
        private static ICoreAPI api;
        private static TagSet? coatableWeaponTagSet;
        private static TagSet? coatableProjectileTagSet;

        // Also runs per world, so a new world never reuses the last one's tag ids.
        public static void Init(ICoreAPI coreApi)
        {
            api = coreApi;
            InvalidateCaches();
        }

        public static void InvalidateCaches()
        {
            coatableWeaponTagSet = null;
            coatableProjectileTagSet = null;
        }

        // Both are matched by vanilla item/block tags: weapons default to "weapon-melee" and
        // projectiles to "arrow" (vanilla arrows are tagged since VS 1.23). An empty list matches nothing.
        public static bool IsCoatableWeapon(CollectibleObject col) =>
            HasAnyTag(col, ref coatableWeaponTagSet, AlchemyConfig.Loaded.CoatableWeaponTags);

        public static bool IsCoatableProjectile(CollectibleObject col) =>
            HasAnyTag(col, ref coatableProjectileTagSet, AlchemyConfig.Loaded.CoatableProjectileTags);

        private static bool HasAnyTag(CollectibleObject col, ref TagSet? cached, string tagList)
        {
            if (col?.Tags == null || api == null)
                return false;

            if (cached == null)
            {
                api.CollectibleTagRegistry.TryCreateTagSetAndLogIssues(
                    out TagSet built,
                    (ReadOnlySpan<string>)SplitList(tagList)
                );
                cached = built;
            }

            return col.Tags.Overlaps(cached.Value);
        }

        private static string[] SplitList(string list) =>
            [.. (list ?? "").Split(',').Select(entry => entry.Trim()).Where(entry => entry.Length > 0)];
    }
}

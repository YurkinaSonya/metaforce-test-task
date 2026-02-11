#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using VRArena.ArenaAuthoring;

namespace VRArena.Tools.Authoring
{
    internal static class ArenaAuthoringEditorUtil
    {
        private static ArenaSceneBindings[] bindingsCache = new ArenaSceneBindings[0];
        private static bool cacheDirty = true;

        static ArenaAuthoringEditorUtil()
        {
            EditorApplication.hierarchyChanged += () => cacheDirty = true;
        }

        public static ArenaSceneBindings[] GetBindings()
        {
            if (cacheDirty)
            {
                bindingsCache = Object.FindObjectsByType<ArenaSceneBindings>(FindObjectsSortMode.None);
                cacheDirty = false;
            }

            return bindingsCache;
        }

        public static bool TryGetBindingsFor(Component marker, out ArenaSceneBindings bindings)
        {
            bindings = null;
            if (marker == null)
            {
                return false;
            }

            ArenaSceneBindings[] all = GetBindings();
            for (int i = 0; i < all.Length; i++)
            {
                ArenaSceneBindings b = all[i];
                if (b == null)
                {
                    continue;
                }

                if (marker is ArenaCornerMarker corner)
                {
                    if (b.CornerA == corner || b.CornerB == corner)
                    {
                        bindings = b;
                        return true;
                    }
                }
                else if (marker is ArenaSpawnBaseMarker spawn)
                {
                    if (b.SpawnBases != null && b.SpawnBases.Contains(spawn))
                    {
                        bindings = b;
                        return true;
                    }
                }
                else if (marker is ArenaTrackingColumnMarker column)
                {
                    if (b.Columns != null && b.Columns.Contains(column))
                    {
                        bindings = b;
                        return true;
                    }
                }
            }

            return false;
        }

        public static bool TryGetBindingsForBlockout(Transform candidate, out ArenaSceneBindings bindings, out ArenaBlockoutRoot blockoutRoot)
        {
            bindings = null;
            blockoutRoot = null;
            if (candidate == null)
            {
                return false;
            }

            blockoutRoot = candidate.GetComponentInParent<ArenaBlockoutRoot>();
            if (blockoutRoot == null)
            {
                return false;
            }

            ArenaSceneBindings[] all = GetBindings();
            for (int i = 0; i < all.Length; i++)
            {
                ArenaSceneBindings b = all[i];
                if (b == null)
                {
                    continue;
                }

                if (b.BlockoutRoot == blockoutRoot)
                {
                    bindings = b;
                    return true;
                }
            }

            return false;
        }
    }
}
#endif

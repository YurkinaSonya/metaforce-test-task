#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using VRArena.ArenaAuthoring;
using VRArena.RuntimeData;

namespace VRArena.Tools.Authoring
{
    public static class ArenaBaker
    {
        public static bool BakePrefab(ArenaSceneBindings bindings)
        {
            if (bindings == null)
            {
                EditorUtility.DisplayDialog("Arena Baker", "ArenaSceneBindings is not assigned.", "OK");
                return false;
            }

            if (bindings.Profile == null)
            {
                EditorUtility.DisplayDialog("Arena Baker", "ArenaProfile is not assigned on bindings.", "OK");
                return false;
            }

            ValidationReport report = ArenaValidation.Validate(bindings.Profile, bindings, true);
            if (report.HasErrors)
            {
                EditorUtility.DisplayDialog("Arena Baker", "Validation failed. Fix errors before baking.", "OK");
                return false;
            }

            string path = EditorUtility.SaveFilePanelInProject(
                "Bake Arena Prefab",
                "ArenaRuntime",
                "prefab",
                "Choose where to save the runtime prefab."
            );

            if (string.IsNullOrEmpty(path))
            {
                return false;
            }

            GameObject root = new GameObject("ArenaRuntimeRoot");
            try
            {
                BuildRuntimeData(root, bindings);
                CopyBlockout(root, bindings.BlockoutRoot);

                PrefabUtility.SaveAsPrefabAsset(root, path);
                EditorUtility.DisplayDialog("Arena Baker", "Arena prefab baked successfully.", "OK");
                return true;
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static void BuildRuntimeData(GameObject root, ArenaSceneBindings bindings)
        {
            ArenaProfile profile = bindings.Profile;
            Rect rawBounds = bindings.GetRawBoundsRectXZ();

            List<SpawnBaseRuntimeInfo> spawnInfos = new List<SpawnBaseRuntimeInfo>();
            if (bindings.SpawnBases != null)
            {
                for (int i = 0; i < bindings.SpawnBases.Count; i++)
                {
                    ArenaSpawnBaseMarker marker = bindings.SpawnBases[i];
                    if (marker == null)
                    {
                        continue;
                    }

                    SpawnBaseRuntimeInfo info = new SpawnBaseRuntimeInfo
                    {
                        Position = marker.transform.position,
                        Size = marker.GetSize(profile),
                        CornerId = marker.CornerId,
                        Slot = marker.Slot
                    };
                    spawnInfos.Add(info);
                }
            }

            List<ColumnRuntimeInfo> columnInfos = new List<ColumnRuntimeInfo>();
            ArenaValidationContext ctx = new ArenaValidationContext(profile, bindings, false, false);
            for (int i = 0; i < ctx.Columns.Count; i++)
            {
                ColumnInstance col = ctx.Columns[i];
                ColumnRuntimeInfo info = new ColumnRuntimeInfo
                {
                    Position = col.Position,
                    SideLength = col.SideLength
                };
                columnInfos.Add(info);
            }

            ArenaRuntimeData data = root.AddComponent<ArenaRuntimeData>();
            data.SetData(rawBounds, profile.SafetyInset, spawnInfos, columnInfos);
        }

        private static void CopyBlockout(GameObject root, ArenaBlockoutRoot blockoutRoot)
        {
            if (blockoutRoot == null)
            {
                return;
            }

            GameObject blockoutCopy = Object.Instantiate(blockoutRoot.gameObject, root.transform);
            blockoutCopy.name = blockoutRoot.name;
            StripAuthoringComponents(blockoutCopy);
        }

        private static void StripAuthoringComponents(GameObject root)
        {
            ArenaSceneBindings[] bindings = root.GetComponentsInChildren<ArenaSceneBindings>(true);
            for (int i = 0; i < bindings.Length; i++)
            {
                Object.DestroyImmediate(bindings[i]);
            }

            ArenaGizmoDrawer[] gizmos = root.GetComponentsInChildren<ArenaGizmoDrawer>(true);
            for (int i = 0; i < gizmos.Length; i++)
            {
                Object.DestroyImmediate(gizmos[i]);
            }

            ArenaCornerMarker[] corners = root.GetComponentsInChildren<ArenaCornerMarker>(true);
            for (int i = 0; i < corners.Length; i++)
            {
                Object.DestroyImmediate(corners[i]);
            }

            ArenaSpawnBaseMarker[] bases = root.GetComponentsInChildren<ArenaSpawnBaseMarker>(true);
            for (int i = 0; i < bases.Length; i++)
            {
                Object.DestroyImmediate(bases[i]);
            }

            ArenaTrackingColumnMarker[] columns = root.GetComponentsInChildren<ArenaTrackingColumnMarker>(true);
            for (int i = 0; i < columns.Length; i++)
            {
                Object.DestroyImmediate(columns[i]);
            }

            ArenaBlockoutRoot[] blockoutRoots = root.GetComponentsInChildren<ArenaBlockoutRoot>(true);
            for (int i = 0; i < blockoutRoots.Length; i++)
            {
                Object.DestroyImmediate(blockoutRoots[i]);
            }
        }
    }
}
#endif

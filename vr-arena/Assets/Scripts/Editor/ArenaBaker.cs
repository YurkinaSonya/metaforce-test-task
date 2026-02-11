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
                BuildFloorAndWalls(root, bindings, 3f);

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

        private static void BuildFloorAndWalls(GameObject root, ArenaSceneBindings bindings, float wallHeight)
        {
            if (root == null || bindings == null || !bindings.IsConfigured())
            {
                return;
            }

            Rect rawBounds = bindings.GetRawBoundsRectXZ();
            if (rawBounds.width <= 0f || rawBounds.height <= 0f)
            {
                return;
            }

            float y = bindings.GetReferenceY();
            Material floorMat = bindings.FloorMaterial;
            Material wallMat = bindings.WallMaterial;
            Vector3 center = new Vector3(rawBounds.center.x, y + wallHeight * 0.5f, rawBounds.center.y);

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "ArenaFloor";
            floor.transform.SetParent(root.transform, false);
            floor.transform.position = new Vector3(rawBounds.center.x, y, rawBounds.center.y);
            floor.transform.rotation = Quaternion.identity;
            floor.transform.localScale = new Vector3(rawBounds.width / 10f, 1f, rawBounds.height / 10f);
            RemoveColliderIfAny(floor);
            ApplyMaterial(floor, floorMat);

            GameObject wallsRoot = new GameObject("ArenaWalls");
            wallsRoot.transform.SetParent(root.transform, false);

            CreateWall(wallsRoot.transform, "Wall_North", rawBounds.width, wallHeight,
                new Vector3(rawBounds.center.x, y + wallHeight * 0.5f, rawBounds.yMax),
                center, wallMat);

            CreateWall(wallsRoot.transform, "Wall_South", rawBounds.width, wallHeight,
                new Vector3(rawBounds.center.x, y + wallHeight * 0.5f, rawBounds.yMin),
                center, wallMat);

            CreateWall(wallsRoot.transform, "Wall_East", rawBounds.height, wallHeight,
                new Vector3(rawBounds.xMax, y + wallHeight * 0.5f, rawBounds.center.y),
                center, wallMat);

            CreateWall(wallsRoot.transform, "Wall_West", rawBounds.height, wallHeight,
                new Vector3(rawBounds.xMin, y + wallHeight * 0.5f, rawBounds.center.y),
                center, wallMat);
        }

        private static void CreateWall(Transform parent, string name, float width, float height, Vector3 position, Vector3 lookAt, Material mat)
        {
            if (width <= 0f || height <= 0f)
            {
                return;
            }

            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Quad);
            wall.name = name;
            wall.transform.SetParent(parent, false);
            wall.transform.position = position;
            Vector3 dir = (lookAt - position);
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f)
            {
                dir = Vector3.forward;
            }
            wall.transform.rotation = Quaternion.LookRotation(-dir.normalized, Vector3.up);
            wall.transform.localScale = new Vector3(width, height, 1f);
            RemoveColliderIfAny(wall);
            ApplyMaterial(wall, mat);
        }

        private static void RemoveColliderIfAny(GameObject go)
        {
            Collider col = go.GetComponent<Collider>();
            if (col != null)
            {
                Object.DestroyImmediate(col);
            }
        }

        private static void ApplyMaterial(GameObject go, Material mat)
        {
            if (go == null || mat == null)
            {
                return;
            }

            Renderer r = go.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = mat;
            }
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

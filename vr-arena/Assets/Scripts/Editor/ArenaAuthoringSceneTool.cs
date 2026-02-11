#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using VRArena.ArenaAuthoring;

namespace VRArena.Tools.Authoring
{
    [InitializeOnLoad]
    internal static class ArenaAuthoringSceneTool
    {
        private static readonly Color ValidOutline = new Color(0.2f, 1f, 0.2f, 0.9f);
        private static readonly Color InvalidOutline = new Color(1f, 0.2f, 0.2f, 0.9f);
        private static readonly Color Fill = new Color(0.2f, 0.6f, 1f, 0.1f);
        private static readonly List<Object> SelectionBuffer = new List<Object>(64);
        private static readonly Vector3[] RectPoints = new Vector3[4];

        static ArenaAuthoringSceneTool()
        {
            SceneView.duringSceneGui += OnSceneGUI;
            Selection.selectionChanged += () => SceneView.RepaintAll();
        }

        private static void OnSceneGUI(SceneView view)
        {
            if (Selection.objects == null || Selection.objects.Length == 0)
            {
                if (UnityEditor.Tools.hidden)
                {
                    UnityEditor.Tools.hidden = false;
                }
                return;
            }

            SelectionBuffer.Clear();
            SelectionBuffer.AddRange(Selection.objects);

            bool hasMarkers = false;
            for (int i = 0; i < SelectionBuffer.Count; i++)
            {
                Object obj = SelectionBuffer[i];
                if (!(obj is GameObject go))
                {
                    continue;
                }

                if (go.GetComponent<ArenaCornerMarker>() != null ||
                    go.GetComponent<ArenaSpawnBaseMarker>() != null ||
                    go.GetComponent<ArenaTrackingColumnMarker>() != null)
                {
                    hasMarkers = true;
                    break;
                }

                if (ArenaAuthoringEditorUtil.TryGetBindingsForBlockout(go.transform, out _, out _))
                {
                    hasMarkers = true;
                    break;
                }
            }

            UnityEditor.Tools.hidden = hasMarkers;

            if (!hasMarkers)
            {
                return;
            }

            if (Event.current.type == EventType.Layout)
            {
                HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
            }

            for (int i = 0; i < SelectionBuffer.Count; i++)
            {
                Object obj = SelectionBuffer[i];
                if (!(obj is GameObject go))
                {
                    continue;
                }

                ArenaCornerMarker corner = go.GetComponent<ArenaCornerMarker>();
                if (corner != null)
                {
                    HandleCorner(corner);
                    continue;
                }

                ArenaSpawnBaseMarker spawn = go.GetComponent<ArenaSpawnBaseMarker>();
                if (spawn != null)
                {
                    HandleSpawnBase(spawn);
                    continue;
                }

                ArenaTrackingColumnMarker column = go.GetComponent<ArenaTrackingColumnMarker>();
                if (column != null)
                {
                    HandleColumn(column);
                    continue;
                }

                if (ArenaAuthoringEditorUtil.TryGetBindingsForBlockout(go.transform, out ArenaSceneBindings bindings, out _))
                {
                    HandleBlockout(go, bindings);
                }
            }
        }

        private static void HandleCorner(ArenaCornerMarker marker)
        {
            if (!ArenaAuthoringEditorUtil.TryGetBindingsFor(marker, out ArenaSceneBindings bindings) || bindings.Profile == null)
            {
                return;
            }

            ArenaProfile profile = bindings.Profile;
            ArenaCornerMarker other = marker == bindings.CornerA ? bindings.CornerB : bindings.CornerA;
            if (other == null)
            {
                return;
            }

            Vector3 current = marker.transform.position;
            EditorGUI.BeginChangeCheck();
            Vector3 desired = Handles.PositionHandle(current, marker.transform.rotation);
            if (!EditorGUI.EndChangeCheck())
            {
                return;
            }

            Vector3 newPos = desired;
            if (profile.ExpectedPlaySize.x > 0f && profile.ExpectedPlaySize.y > 0f)
            {
                float signX = desired.x >= other.WorldPosition.x ? 1f : -1f;
                float signZ = desired.z >= other.WorldPosition.z ? 1f : -1f;
                newPos = other.WorldPosition + new Vector3(signX * profile.ExpectedPlaySize.x, desired.y - other.WorldPosition.y, signZ * profile.ExpectedPlaySize.y);
            }

            if (newPos != current)
            {
                Undo.RecordObject(marker.transform, "Move Arena Corner");
                marker.transform.position = newPos;
            }
        }

        private static void HandleSpawnBase(ArenaSpawnBaseMarker marker)
        {
            if (!ArenaAuthoringEditorUtil.TryGetBindingsFor(marker, out ArenaSceneBindings bindings) || bindings.Profile == null)
            {
                return;
            }

            ArenaProfile profile = bindings.Profile;
            Rect boundsRect = bindings.GetBoundsRectXZ();

            Vector3 current = marker.transform.position;
            EditorGUI.BeginChangeCheck();
            Vector3 desired = Handles.PositionHandle(current, marker.transform.rotation);
            if (!EditorGUI.EndChangeCheck())
            {
                DrawSpawnFootprint(marker, profile, current, true, string.Empty);
                return;
            }

            Vector2 size = marker.GetSize(profile);
            Rect allowed = ArenaMath.InsetRect(boundsRect, Mathf.Max(0f, profile.MinSpawnDistanceFromBounds));
            Rect allowedCenter = new Rect(
                allowed.xMin + size.x * 0.5f,
                allowed.yMin + size.y * 0.5f,
                allowed.width - size.x,
                allowed.height - size.y
            );
            Rect clampRect = allowedCenter.width > 0f && allowedCenter.height > 0f ? allowedCenter : allowed;

            Vector3 clamped = ArenaLayoutMath.ClampPointToRectXZ(desired, clampRect);
            bool clampedToBounds = (clamped - desired).sqrMagnitude > 0.000001f;

            bool pushedFromColumn = false;
            if (bindings.Columns != null && profile.MinSpawnDistanceFromColumns > 0f)
            {
                clamped = PushAwayFromColumns(clamped, marker, bindings.Columns, profile, out pushedFromColumn);
                clamped = ArenaLayoutMath.ClampPointToRectXZ(clamped, clampRect);
            }

            clamped.y = desired.y;
            if ((clamped - current).sqrMagnitude > 0.000001f)
            {
                Undo.RecordObject(marker.transform, "Move Spawn Base");
                marker.transform.position = clamped;
            }

            string label = clampedToBounds ? "clamped to bounds" : pushedFromColumn ? "pushed from column" : string.Empty;
            DrawSpawnFootprint(marker, profile, clamped, !clampedToBounds && !pushedFromColumn, label);
        }

        private static void HandleColumn(ArenaTrackingColumnMarker marker)
        {
            if (!ArenaAuthoringEditorUtil.TryGetBindingsFor(marker, out ArenaSceneBindings bindings) || bindings.Profile == null)
            {
                return;
            }

            ArenaProfile profile = bindings.Profile;
            Rect boundsRect = bindings.GetBoundsRectXZ();

            Vector3 current = marker.transform.position;
            EditorGUI.BeginChangeCheck();
            Vector3 desired = Handles.PositionHandle(current, marker.transform.rotation);
            if (!EditorGUI.EndChangeCheck())
            {
                DrawColumnFootprint(marker, profile, current, true, string.Empty);
                return;
            }

            float size = Mathf.Max(0f, marker.GetSideLength(profile));
            float half = size * 0.5f;
            Rect allowed = ArenaMath.InsetRect(boundsRect, half);

            Vector3 clamped = ArenaLayoutMath.ClampPointToRectXZ(desired, allowed);
            bool clampedToBounds = (clamped - desired).sqrMagnitude > 0.000001f;

            bool pushedFromBase = false;
            float minFromBases = Mathf.Max(0f, profile.MinSpawnDistanceFromColumns) + half;
            clamped = ArenaLayoutMath.PushAwayFromBases(clamped, minFromBases, bindings.SpawnBases, profile);
            if ((clamped - desired).sqrMagnitude > 0.000001f && !clampedToBounds)
            {
                pushedFromBase = true;
            }
            clamped = ArenaLayoutMath.ClampPointToRectXZ(clamped, allowed);

            clamped.y = desired.y;
            if ((clamped - current).sqrMagnitude > 0.000001f)
            {
                Undo.RecordObject(marker.transform, "Move Column");
                marker.transform.position = clamped;
            }

            string label = clampedToBounds ? "clamped to bounds" : pushedFromBase ? "pushed from base" : string.Empty;
            DrawColumnFootprint(marker, profile, clamped, !clampedToBounds && !pushedFromBase, label);
        }

        private static void HandleBlockout(GameObject go, ArenaSceneBindings bindings)
        {
            if (go == null || bindings == null || !bindings.IsConfigured())
            {
                return;
            }

            Rect boundsRect = bindings.GetRawBoundsRectXZ();

            Vector3 current = go.transform.position;
            Bounds worldBounds;
            bool hasBounds = TryGetWorldBounds(go, out worldBounds);
            Vector3 boundsCenter = hasBounds ? worldBounds.center : current;
            Vector3 pivotToCenter = boundsCenter - current;

            EditorGUI.BeginChangeCheck();
            Vector3 desired = Handles.PositionHandle(current, go.transform.rotation);
            if (!EditorGUI.EndChangeCheck())
            {
                DrawBlockoutFootprint(boundsRect, current, pivotToCenter, hasBounds, worldBounds, true, string.Empty);
                return;
            }

            Vector3 desiredCenter = desired + pivotToCenter;
            Vector2 extentsXZ = hasBounds ? new Vector2(worldBounds.extents.x, worldBounds.extents.z) : Vector2.zero;
            Rect clampRect = new Rect(
                boundsRect.xMin + extentsXZ.x,
                boundsRect.yMin + extentsXZ.y,
                boundsRect.width - extentsXZ.x * 2f,
                boundsRect.height - extentsXZ.y * 2f
            );
            if (clampRect.width <= 0f || clampRect.height <= 0f)
            {
                clampRect = boundsRect;
            }

            Vector3 clampedCenter = ArenaLayoutMath.ClampPointToRectXZ(desiredCenter, clampRect);
            bool clampedToBounds = (clampedCenter - desiredCenter).sqrMagnitude > 0.000001f;

            Vector3 newPos = clampedCenter - pivotToCenter;
            newPos.y = desired.y;
            if ((newPos - current).sqrMagnitude > 0.000001f)
            {
                Undo.RecordObject(go.transform, "Move Blockout");
                go.transform.position = newPos;
            }

            string label = clampedToBounds ? "clamped to arena bounds" : string.Empty;
            DrawBlockoutFootprint(boundsRect, newPos, pivotToCenter, hasBounds, worldBounds, !clampedToBounds, label);
        }

        private static void DrawSpawnFootprint(ArenaSpawnBaseMarker marker, ArenaProfile profile, Vector3 center, bool valid, string label)
        {
            Vector2 size = marker.GetSize(profile);
            Rect rect = ArenaMath.RectFromCenterSizeXZ(center, size);
            DrawRect(rect, center.y, valid, label);
        }

        private static void DrawColumnFootprint(ArenaTrackingColumnMarker marker, ArenaProfile profile, Vector3 center, bool valid, string label)
        {
            float size = marker.GetSideLength(profile);
            Rect rect = new Rect(center.x - size * 0.5f, center.z - size * 0.5f, size, size);
            DrawRect(rect, center.y, valid, label);
        }

        private static void DrawBlockoutFootprint(Rect boundsRect, Vector3 pivot, Vector3 pivotToCenter, bool hasBounds, Bounds worldBounds, bool valid, string label)
        {
            if (!hasBounds)
            {
                Rect pointRect = new Rect(pivot.x - 0.1f, pivot.z - 0.1f, 0.2f, 0.2f);
                DrawRect(pointRect, pivot.y, valid, label);
                return;
            }

            Vector3 center = pivot + pivotToCenter;
            Vector2 extents = new Vector2(worldBounds.extents.x, worldBounds.extents.z);
            Rect rect = new Rect(center.x - extents.x, center.z - extents.y, extents.x * 2f, extents.y * 2f);
            DrawRect(rect, center.y, valid, label);
        }

        private static void DrawRect(Rect rect, float y, bool valid, string label)
        {
            RectPoints[0] = new Vector3(rect.xMin, y, rect.yMin);
            RectPoints[1] = new Vector3(rect.xMax, y, rect.yMin);
            RectPoints[2] = new Vector3(rect.xMax, y, rect.yMax);
            RectPoints[3] = new Vector3(rect.xMin, y, rect.yMax);

            Color outline = valid ? ValidOutline : InvalidOutline;
            Handles.DrawSolidRectangleWithOutline(RectPoints, Fill, outline);
            if (!string.IsNullOrEmpty(label))
            {
                Handles.Label(new Vector3(rect.center.x, y, rect.center.y), label);
            }
        }

        private static Vector3 PushAwayFromColumns(Vector3 desired, ArenaSpawnBaseMarker baseMarker, List<ArenaTrackingColumnMarker> columns, ArenaProfile profile, out bool pushed)
        {
            pushed = false;
            if (columns == null || columns.Count == 0)
            {
                return desired;
            }

            Vector2 baseSize = baseMarker.GetSize(profile);
            float baseRadius = 0.5f * Mathf.Max(baseSize.x, baseSize.y);

            Vector3 result = desired;
            for (int i = 0; i < columns.Count; i++)
            {
                ArenaTrackingColumnMarker col = columns[i];
                if (col == null)
                {
                    continue;
                }

                float half = Mathf.Max(0f, col.GetSideLength(profile)) * 0.5f;
                float required = baseRadius + half + Mathf.Max(0f, profile.MinSpawnDistanceFromColumns);
                Vector2 baseXZ = new Vector2(result.x, result.z);
                Vector2 colXZ = new Vector2(col.transform.position.x, col.transform.position.z);
                float dist = Vector2.Distance(baseXZ, colXZ);
                if (dist >= required || required <= 0f)
                {
                    continue;
                }

                Vector2 dir = (baseXZ - colXZ);
                if (dir.sqrMagnitude < 0.0001f)
                {
                    dir = Vector2.right;
                }
                dir.Normalize();
                baseXZ = colXZ + dir * required;
                result = new Vector3(baseXZ.x, result.y, baseXZ.y);
                pushed = true;
            }

            return result;
        }

        private static bool TryGetWorldBounds(GameObject go, out Bounds bounds)
        {
            bounds = new Bounds();
            bool hasBounds = false;

            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer r = renderers[i];
                if (r == null)
                {
                    continue;
                }

                if (!hasBounds)
                {
                    bounds = r.bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(r.bounds);
                }
            }

            if (hasBounds)
            {
                return true;
            }

            Collider[] colliders = go.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                Collider c = colliders[i];
                if (c == null)
                {
                    continue;
                }

                if (!hasBounds)
                {
                    bounds = c.bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(c.bounds);
                }
            }

            return hasBounds;
        }
    }
}
#endif

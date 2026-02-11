using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace VRArena.ArenaAuthoring
{
    /*
    Usage:
    - Create an ArenaProfile asset via CreateAssetMenu.
    - Assign it to ArenaSceneBindings on a scene object.
    - Assign existing corner markers, spawn base markers, and optional column markers.
    - Assign a blockout root that contains only blockout props (not markers).
    - Use "Apply Layout" to auto-place bases/columns, and "Validate Now" to verify.
    */
    [ExecuteAlways]
    public class ArenaSceneBindings : MonoBehaviour
    {
        [Header("Profile")]
        [SerializeField] private ArenaProfile profile;

        [Header("Arena Corners")]
        [SerializeField] private ArenaCornerMarker cornerA;
        [SerializeField] private ArenaCornerMarker cornerB;

        [Header("Spawn Bases")]
        [SerializeField] private List<ArenaSpawnBaseMarker> spawnBases = new List<ArenaSpawnBaseMarker>();

        [Header("Columns")]
        [SerializeField] private List<ArenaTrackingColumnMarker> columns = new List<ArenaTrackingColumnMarker>();

        [Header("Bake")]
        [FormerlySerializedAs("blockoutRoot")]
        [SerializeField] private ArenaBlockoutRoot blockoutRoot;
        [SerializeField] private Material floorMaterial;
        [SerializeField] private Material wallMaterial;

        [NonSerialized] private ValidationReport lastValidationReport;

        public ArenaProfile Profile { get => profile; set => profile = value; }
        public ArenaCornerMarker CornerA { get => cornerA; set => cornerA = value; }
        public ArenaCornerMarker CornerB { get => cornerB; set => cornerB = value; }
        public List<ArenaSpawnBaseMarker> SpawnBases => spawnBases;
        public List<ArenaTrackingColumnMarker> Columns => columns;
        public ArenaBlockoutRoot BlockoutRoot { get => blockoutRoot; set => blockoutRoot = value; }
        public Material FloorMaterial { get => floorMaterial; set => floorMaterial = value; }
        public Material WallMaterial { get => wallMaterial; set => wallMaterial = value; }
        public ValidationReport LastValidationReport => lastValidationReport;

        public bool IsConfigured()
        {
            return profile != null && cornerA != null && cornerB != null;
        }

        public Rect GetRawBoundsRectXZ()
        {
            if (!IsConfigured())
            {
                return Rect.zero;
            }

            return ArenaMath.RectFromCornersXZ(cornerA.WorldPosition, cornerB.WorldPosition);
        }

        public Rect GetBoundsRectXZ()
        {
            if (!IsConfigured())
            {
                return Rect.zero;
            }

            Rect raw = ArenaMath.RectFromCornersXZ(cornerA.WorldPosition, cornerB.WorldPosition);
            return ArenaMath.InsetRect(raw, profile.SafetyInset);
        }

        public Vector3[] GetWorldCornersXZ()
        {
            if (!IsConfigured())
            {
                return Array.Empty<Vector3>();
            }

            Rect rect = GetBoundsRectXZ();
            float y = GetReferenceY();
            return ArenaMath.RectCornersXZ(rect, y);
        }

        public float GetReferenceY()
        {
            if (cornerA == null || cornerB == null)
            {
                return transform.position.y;
            }

            return (cornerA.WorldPosition.y + cornerB.WorldPosition.y) * 0.5f;
        }

        public ValidationReport ApplyLayout(bool placeSpawns = true, bool placeColumns = true)
        {
            if (!IsConfigured())
            {
                return ValidateAndCache(true);
            }

            Rect boundsRect = GetBoundsRectXZ();
            float y = GetReferenceY();

            if (placeSpawns && spawnBases != null)
            {
                for (int i = 0; i < spawnBases.Count; i++)
                {
                    ArenaSpawnBaseMarker marker = spawnBases[i];
                    if (marker == null)
                    {
                        continue;
                    }
                    if (IsCornerTransform(marker.transform))
                    {
                        continue;
                    }

                    marker.ApplyOverrideScale(false);
                    Vector2 size = marker.GetSize(profile);
                    Rect allowed = ArenaMath.InsetRect(boundsRect, Mathf.Max(0f, profile.MinSpawnDistanceFromBounds));
                    Rect allowedCenter = new Rect(
                        allowed.xMin + size.x * 0.5f,
                        allowed.yMin + size.y * 0.5f,
                        allowed.width - size.x,
                        allowed.height - size.y
                    );
                    Rect cornerRect = allowedCenter.width > 0f && allowedCenter.height > 0f ? allowedCenter : allowed;

                    Vector3 pos = ArenaLayoutMath.GetCornerTargetXZ(
                        cornerRect,
                        cornerA.WorldPosition,
                        cornerB.WorldPosition,
                        marker.CornerId,
                        y
                    );
                    pos.y = y;
                    if (cornerRect.width > 0f && cornerRect.height > 0f)
                    {
                        pos = ArenaLayoutMath.ClampPointToRectXZ(pos, cornerRect);
                    }

                    marker.PlaceAt(pos, marker.transform.rotation);
                }
            }

            if (placeColumns && profile.LayoutMode == LayoutMode.WithColumns)
            {
                if (columns != null && columns.Count > 0)
                {
                    List<ArenaLayoutMath.LayoutTarget> targets = new List<ArenaLayoutMath.LayoutTarget>();
                    ArenaLayoutMath.ComputeColumnTargets(profile, boundsRect, targets);

                    for (int i = 0; i < columns.Count; i++)
                    {
                        if (i >= targets.Count)
                        {
                            break;
                        }

                        ArenaTrackingColumnMarker marker = columns[i];
                        if (marker == null)
                        {
                            continue;
                        }
                        if (IsCornerTransform(marker.transform))
                        {
                            continue;
                        }

                        marker.ApplyOverrideScale(profile, false);
                        ArenaLayoutMath.LayoutTarget target = targets[i];
                        Vector3 pos = target.Position;

                        float size = Mathf.Max(0f, marker.GetSideLength(profile));
                        float half = size * 0.5f;
                        Rect allowed = ArenaMath.InsetRect(boundsRect, half);
                        if (allowed.width > 0f && allowed.height > 0f)
                        {
                            pos = ArenaLayoutMath.ClampPointToRectXZ(pos, allowed);
                        }

                        float minFromBases = Mathf.Max(0f, profile.MinSpawnDistanceFromColumns) + half;
                        pos = ArenaLayoutMath.PushAwayFromBases(pos, minFromBases, spawnBases, profile);
                        if (allowed.width > 0f && allowed.height > 0f)
                        {
                            pos = ArenaLayoutMath.ClampPointToRectXZ(pos, allowed);
                        }

                        float halfHeight = marker.transform.lossyScale.y * 0.5f;
                        pos.y = y + halfHeight;

                        marker.PlaceAt(pos, marker.transform.rotation);
                    }
                }
            }

            return ValidateAndCache(true);
        }

        private bool IsCornerTransform(Transform candidate)
        {
            if (candidate == null)
            {
                return false;
            }

            if (cornerA != null && cornerA.transform == candidate)
            {
                return true;
            }

            return cornerB != null && cornerB.transform == candidate;
        }

        public ValidationReport ValidateAndCache(bool editorFull)
        {
            ValidationReport report = ArenaValidation.Validate(profile, this, editorFull);
            lastValidationReport = report;
            return report;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            ValidateAndCache(true);
        }
#endif
    }
}

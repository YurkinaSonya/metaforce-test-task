using System;
using System.Collections.Generic;
using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    [CreateAssetMenu(menuName = "VR Arena/Arena Profile", fileName = "ArenaProfile")]
    public class ArenaProfile : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string profileId = "Default";

        [Header("Layout")]
        [SerializeField] private LayoutMode layoutMode = LayoutMode.NoColumns;
        [SerializeField] private Vector2 expectedPlaySize = new Vector2(10f, 20f);
        [SerializeField] private float safetyInset = 0.25f;
        [SerializeField] private Transform cornerA;
        [SerializeField] private Transform cornerB;
        [SerializeField] private float sizeToleranceMeters = 0.1f;

        [Header("Spawn Bases")]
        [SerializeField] private Vector2 spawnBaseSize = new Vector2(2f, 3f);
        [SerializeField] private float spawnBaseSizeTolerance = 0.1f;
        [SerializeField] private float minSpawnDistanceFromBounds = 0.5f;
        [SerializeField] private float minSpawnDistanceFromColumns = 0.5f;
        [SerializeField] private float minDistanceBetweenBases = 0.5f;
        [SerializeField] private List<SpawnBaseRef> spawnBases = new List<SpawnBaseRef>();

        [Header("Columns")]
        [SerializeField] private ColumnPreset columnPreset = ColumnPreset.None;
        [SerializeField] private float columnFootprintRadius = 0.25f;
        [SerializeField] private Vector2 columnPresetOffset = new Vector2(2f, 0f);
        [SerializeField] private List<Transform> columnTransforms = new List<Transform>();

        [Header("Authoring Flags")]
        [SerializeField] private bool warnOnLongSightlines = false;

        [NonSerialized] private ValidationReport lastValidationReport;

        public string ProfileId { get => profileId; set => profileId = value; }
        public LayoutMode LayoutMode { get => layoutMode; set => layoutMode = value; }
        public Vector2 ExpectedPlaySize { get => expectedPlaySize; set => expectedPlaySize = value; }
        public float SafetyInset { get => safetyInset; set => safetyInset = value; }
        public Transform CornerA { get => cornerA; set => cornerA = value; }
        public Transform CornerB { get => cornerB; set => cornerB = value; }
        public float SizeToleranceMeters { get => sizeToleranceMeters; set => sizeToleranceMeters = value; }

        public Vector2 SpawnBaseSize { get => spawnBaseSize; set => spawnBaseSize = value; }
        public float SpawnBaseSizeTolerance { get => spawnBaseSizeTolerance; set => spawnBaseSizeTolerance = value; }
        public float MinSpawnDistanceFromBounds { get => minSpawnDistanceFromBounds; set => minSpawnDistanceFromBounds = value; }
        public float MinSpawnDistanceFromColumns { get => minSpawnDistanceFromColumns; set => minSpawnDistanceFromColumns = value; }
        public float MinDistanceBetweenBases { get => minDistanceBetweenBases; set => minDistanceBetweenBases = value; }
        public List<SpawnBaseRef> SpawnBases => spawnBases;

        public ColumnPreset ColumnPreset { get => columnPreset; set => columnPreset = value; }
        public float ColumnFootprintRadius { get => columnFootprintRadius; set => columnFootprintRadius = value; }
        public Vector2 ColumnPresetOffset { get => columnPresetOffset; set => columnPresetOffset = value; }
        public List<Transform> ColumnTransforms => columnTransforms;

        public bool WarnOnLongSightlines { get => warnOnLongSightlines; set => warnOnLongSightlines = value; }

        public ValidationReport LastValidationReport => lastValidationReport;

        public bool IsConfigured()
        {
            return cornerA != null && cornerB != null;
        }

        public Rect GetRawBoundsRectXZ()
        {
            if (!IsConfigured())
            {
                return Rect.zero;
            }

            return ArenaMath.RectFromCornersXZ(cornerA.position, cornerB.position);
        }

        public Rect GetBoundsRectXZ()
        {
            if (!IsConfigured())
            {
                return Rect.zero;
            }

            Rect raw = ArenaMath.RectFromCornersXZ(cornerA.position, cornerB.position);
            return ArenaMath.InsetRect(raw, safetyInset);
        }

        public Vector3[] GetWorldCornersXZ()
        {
            if (!IsConfigured())
            {
                return Array.Empty<Vector3>();
            }

            Rect rect = GetBoundsRectXZ();
            float y = (cornerA.position.y + cornerB.position.y) * 0.5f;
            return ArenaMath.RectCornersXZ(rect, y);
        }

        public ValidationReport ValidateAndCache(bool editorFull)
        {
            ValidationReport report = ArenaValidation.Validate(this, editorFull);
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

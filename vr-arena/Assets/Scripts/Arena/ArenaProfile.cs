using UnityEngine;
using UnityEngine.Serialization;

namespace VRArena.ArenaAuthoring
{
    /*
    Usage:
    - Create an ArenaProfile asset in the project.
    - Assign it to ArenaSceneBindings in the scene.
    - Assign existing corner markers, spawn base markers, and optional column markers in the bindings.
    - Use "Apply Layout" to auto-place bases/columns, and "Validate Now" to verify.
    */
    [CreateAssetMenu(menuName = "VR Arena/Arena Profile", fileName = "ArenaProfile")]
    public class ArenaProfile : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string profileId = "Default";

        [Header("Layout")]
        [SerializeField] private LayoutMode layoutMode = LayoutMode.NoColumns;
        [SerializeField] private Vector2 expectedPlaySize = new Vector2(10f, 20f);
        [SerializeField] private float safetyInset = 0.25f;
        [SerializeField] private float sizeToleranceMeters = 0.1f;

        [Header("Spawn Bases")]
        [SerializeField] private Vector2 spawnBaseSize = new Vector2(2f, 3f);
        [SerializeField] private float spawnBaseSizeTolerance = 0.1f;
        [SerializeField] private float minSpawnDistanceFromBounds = 0.5f;
        [SerializeField] private float minSpawnDistanceFromColumns = 0.5f;
        [SerializeField] private float minDistanceBetweenBases = 0.5f;

        [Header("Columns")]
        [SerializeField] private ColumnPreset columnPreset = ColumnPreset.None;
        [FormerlySerializedAs("columnFootprintRadius")]
        [SerializeField] private float columnFootprintSize = 1f;
        [SerializeField] private Vector2 columnPresetOffset = new Vector2(2f, 0f);

        [Header("Authoring Flags")]
        [SerializeField] private bool warnOnLongSightlines = false;

        public string ProfileId { get => profileId; set => profileId = value; }
        public LayoutMode LayoutMode { get => layoutMode; set => layoutMode = value; }
        public Vector2 ExpectedPlaySize { get => expectedPlaySize; set => expectedPlaySize = value; }
        public float SafetyInset { get => safetyInset; set => safetyInset = value; }
        public float SizeToleranceMeters { get => sizeToleranceMeters; set => sizeToleranceMeters = value; }

        public Vector2 SpawnBaseSize { get => spawnBaseSize; set => spawnBaseSize = value; }
        public float SpawnBaseSizeTolerance { get => spawnBaseSizeTolerance; set => spawnBaseSizeTolerance = value; }
        public float MinSpawnDistanceFromBounds { get => minSpawnDistanceFromBounds; set => minSpawnDistanceFromBounds = value; }
        public float MinSpawnDistanceFromColumns { get => minSpawnDistanceFromColumns; set => minSpawnDistanceFromColumns = value; }
        public float MinDistanceBetweenBases { get => minDistanceBetweenBases; set => minDistanceBetweenBases = value; }

        public ColumnPreset ColumnPreset { get => columnPreset; set => columnPreset = value; }
        public float ColumnFootprintSize { get => columnFootprintSize; set => columnFootprintSize = value; }
        public Vector2 ColumnPresetOffset { get => columnPresetOffset; set => columnPresetOffset = value; }

        public bool WarnOnLongSightlines { get => warnOnLongSightlines; set => warnOnLongSightlines = value; }
    }
}

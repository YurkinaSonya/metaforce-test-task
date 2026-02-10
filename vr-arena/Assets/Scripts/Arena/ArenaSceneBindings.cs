using System;
using System.Collections.Generic;
using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    [ExecuteAlways]
    public class ArenaSceneBindings : MonoBehaviour
    {
        [Header("Profile")]
        [SerializeField] private ArenaProfile profile;

        [Header("Arena Corners")]
        [SerializeField] private Transform cornerA;
        [SerializeField] private Transform cornerB;

        [Header("Spawn Bases")]
        [SerializeField] private List<SpawnBaseRef> spawnBases = new List<SpawnBaseRef>();

        [Header("Columns")]
        [SerializeField] private List<Transform> columnTransforms = new List<Transform>();

        [NonSerialized] private ValidationReport lastValidationReport;

        public ArenaProfile Profile { get => profile; set => profile = value; }
        public Transform CornerA { get => cornerA; set => cornerA = value; }
        public Transform CornerB { get => cornerB; set => cornerB = value; }
        public List<SpawnBaseRef> SpawnBases => spawnBases;
        public List<Transform> ColumnTransforms => columnTransforms;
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

            return ArenaMath.RectFromCornersXZ(cornerA.position, cornerB.position);
        }

        public Rect GetBoundsRectXZ()
        {
            if (!IsConfigured())
            {
                return Rect.zero;
            }

            Rect raw = ArenaMath.RectFromCornersXZ(cornerA.position, cornerB.position);
            return ArenaMath.InsetRect(raw, profile.SafetyInset);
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

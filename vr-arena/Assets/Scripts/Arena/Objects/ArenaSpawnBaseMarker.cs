using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    /// <summary>
    /// Marker component for spawn bases. No gameplay logic.
    /// </summary>
    [ExecuteAlways]
    public class ArenaSpawnBaseMarker : MonoBehaviour
    {
        [SerializeField] private ArenaCornerId team = ArenaCornerId.A;
        [SerializeField] private ArenaSpawnSlot slot = ArenaSpawnSlot.Left;
        [SerializeField] private bool useOverrideSize = false;
        [SerializeField] private Vector2 overrideSize = new Vector2(2f, 3f);

        public ArenaCornerId CornerId { get => team; set => team = value; }
        public ArenaCornerId Team { get => team; set => team = value; }
        public ArenaSpawnSlot Slot { get => slot; set => slot = value; }
        public bool UseOverrideSize { get => useOverrideSize; set => useOverrideSize = value; }
        public Vector2 OverrideSize { get => overrideSize; set => overrideSize = value; }
        public Vector3 Forward => transform.forward;

        public Vector2 GetSize(ArenaProfile profile)
        {
            if (useOverrideSize)
            {
                return overrideSize;
            }

            return profile != null ? profile.SpawnBaseSize : Vector2.zero;
        }

        public Rect GetFootprintRectXZ(ArenaProfile profile)
        {
            Vector2 size = GetSize(profile);
            return ArenaMath.RectFromCenterSizeXZ(transform.position, size);
        }

        public bool ApplyOverrideScale(bool recordUndo)
        {
            if (!useOverrideSize)
            {
                return false;
            }

            Vector3 current = transform.localScale;
            Vector3 target = new Vector3(overrideSize.x, current.y, overrideSize.y);
            if (Approximately(current, target))
            {
                return false;
            }

#if UNITY_EDITOR
            if (recordUndo)
            {
                UnityEditor.Undo.RecordObject(transform, "Apply Spawn Base Override Size");
            }
#endif

            transform.localScale = target;

#if UNITY_EDITOR
            if (recordUndo)
            {
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
            }
#endif

            return true;
        }

        public void PlaceAt(Vector3 worldPos, Quaternion worldRot)
        {
            transform.position = worldPos;
            transform.rotation = worldRot;
        }

        private static bool Approximately(Vector3 a, Vector3 b)
        {
            return Mathf.Abs(a.x - b.x) < 0.0001f &&
                   Mathf.Abs(a.y - b.y) < 0.0001f &&
                   Mathf.Abs(a.z - b.z) < 0.0001f;
        }
    }
}

using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    /// <summary>
    /// Marker component for tracking columns. No gameplay logic.
    /// </summary>
    [ExecuteAlways]
    public class ArenaTrackingColumnMarker : MonoBehaviour
    {
        [SerializeField] private string columnId = "";
        [SerializeField] private float sideLength = 1f;

        public string ColumnId { get => columnId; set => columnId = value; }
        public float SideLength { get => sideLength; set => sideLength = value; }

        public float GetSideLength(ArenaProfile profile)
        {
            if (sideLength > 0f)
            {
                return sideLength;
            }

            return profile != null ? profile.ColumnFootprintSize : 0f;
        }

        public Rect GetFootprintRectXZ(ArenaProfile profile)
        {
            float size = GetSideLength(profile);
            Vector3 pos = transform.position;
            return new Rect(pos.x - size * 0.5f, pos.z - size * 0.5f, size, size);
        }

        public bool ApplyOverrideScale(ArenaProfile profile, bool recordUndo)
        {
            float size = GetSideLength(profile);
            if (size <= 0f)
            {
                return false;
            }

            Vector3 current = transform.localScale;
            Vector3 target = new Vector3(size, current.y, size);
            if (Approximately(current, target))
            {
                return false;
            }

#if UNITY_EDITOR
            if (recordUndo)
            {
                UnityEditor.Undo.RecordObject(transform, "Apply Column Override Size");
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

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
        [SerializeField] private float footprintRadius = 0.25f;

        public string ColumnId { get => columnId; set => columnId = value; }
        public float FootprintRadius { get => footprintRadius; set => footprintRadius = value; }

        public float GetRadius(ArenaProfile profile)
        {
            if (footprintRadius > 0f)
            {
                return footprintRadius;
            }

            return profile != null ? profile.ColumnFootprintRadius : 0f;
        }

        public Rect GetFootprintRectXZ(ArenaProfile profile)
        {
            float radius = GetRadius(profile);
            Vector3 pos = transform.position;
            return new Rect(pos.x - radius, pos.z - radius, radius * 2f, radius * 2f);
        }

        public void PlaceAt(Vector3 worldPos, Quaternion worldRot)
        {
            transform.position = worldPos;
            transform.rotation = worldRot;
        }
    }
}

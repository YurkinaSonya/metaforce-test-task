using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    /// <summary>
    /// Marker component for arena corners. No gameplay logic.
    /// </summary>
    [ExecuteAlways]
    public class ArenaCornerMarker : MonoBehaviour
    {
        [SerializeField] private ArenaCornerId cornerId = ArenaCornerId.A;
        [SerializeField] private bool drawLabel = true;

        public ArenaCornerId CornerId { get => cornerId; set => cornerId = value; }
        public Vector2 PositionXZ => new Vector2(transform.position.x, transform.position.z);
        public Vector3 WorldPosition => transform.position;

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!drawLabel)
            {
                return;
            }

            UnityEditor.Handles.Label(transform.position, $"Corner {cornerId}");
        }
#endif
    }
}

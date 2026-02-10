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

        public void PlaceAt(Vector3 worldPos, Quaternion worldRot)
        {
            transform.position = worldPos;
            transform.rotation = worldRot;
        }
    }
}

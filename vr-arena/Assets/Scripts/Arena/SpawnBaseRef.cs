using System;
using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    [Serializable]
    public class SpawnBaseRef
    {
        public Transform Transform;
        public SpawnTeam Team = SpawnTeam.Neutral;
        public SpawnSlot Slot = SpawnSlot.Slot1;

        public Vector3 PositionOrZero => Transform != null ? Transform.position : Vector3.zero;

        public Vector2 GetSizeXZ(Vector2 fallback)
        {
            if (Transform == null)
            {
                return fallback;
            }

            Vector3 scale = Transform.lossyScale;
            return new Vector2(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
        }
    }
}
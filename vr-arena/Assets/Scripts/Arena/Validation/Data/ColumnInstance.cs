using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    public struct ColumnInstance
    {
        public Vector3 Position;
        public float SideLength;
        public UnityEngine.Object Context;

        public ColumnInstance(Vector3 position, float sideLength, UnityEngine.Object context)
        {
            Position = position;
            SideLength = sideLength;
            Context = context;
        }

        public Rect GetFootprintRectXZ()
        {
            float half = SideLength * 0.5f;
            return new Rect(Position.x - half, Position.z - half, SideLength, SideLength);
        }
    }
}

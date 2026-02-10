using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    public struct ColumnInstance
    {
        public Vector3 Position;
        public float Radius;
        public UnityEngine.Object Context;

        public ColumnInstance(Vector3 position, float radius, UnityEngine.Object context)
        {
            Position = position;
            Radius = radius;
            Context = context;
        }
    }
}

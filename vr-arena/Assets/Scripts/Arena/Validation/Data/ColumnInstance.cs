using UnityEngine;

namespace VRArena.ArenaAuthoring
{

    public struct ColumnInstance
    {
        public Vector3 Position;
        public UnityEngine.Object Context;

        public ColumnInstance(Vector3 position, UnityEngine.Object context)
        {
            Position = position;
            Context = context;
        }
    }
}
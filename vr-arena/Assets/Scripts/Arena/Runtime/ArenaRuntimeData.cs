using System;
using System.Collections.Generic;
using UnityEngine;
using VRArena.ArenaAuthoring;

namespace VRArena.RuntimeData
{
    [Serializable]
    public struct SpawnBaseRuntimeInfo
    {
        public Vector3 Position;
        public Vector2 Size;
        public ArenaCornerId CornerId;
        public ArenaSpawnSlot Slot;
    }

    [Serializable]
    public struct ColumnRuntimeInfo
    {
        public Vector3 Position;
        public float SideLength;
    }

    public class ArenaRuntimeData : MonoBehaviour
    {
        [SerializeField] private Vector2 boundsMinXZ;
        [SerializeField] private Vector2 boundsMaxXZ;
        [SerializeField] private float safetyInset;
        [SerializeField] private Vector2 playSize;
        [SerializeField] private List<SpawnBaseRuntimeInfo> spawnBases = new List<SpawnBaseRuntimeInfo>();
        [SerializeField] private List<ColumnRuntimeInfo> columns = new List<ColumnRuntimeInfo>();

        public Vector2 BoundsMinXZ => boundsMinXZ;
        public Vector2 BoundsMaxXZ => boundsMaxXZ;
        public float SafetyInset => safetyInset;
        public Vector2 PlaySize => playSize;
        public IReadOnlyList<SpawnBaseRuntimeInfo> SpawnBases => spawnBases;
        public IReadOnlyList<ColumnRuntimeInfo> Columns => columns;

        public void SetData(Rect rawBoundsXZ, float safetyInsetValue, List<SpawnBaseRuntimeInfo> bases, List<ColumnRuntimeInfo> cols)
        {
            boundsMinXZ = rawBoundsXZ.min;
            boundsMaxXZ = rawBoundsXZ.max;
            playSize = rawBoundsXZ.size;
            safetyInset = safetyInsetValue;
            spawnBases = bases ?? new List<SpawnBaseRuntimeInfo>();
            columns = cols ?? new List<ColumnRuntimeInfo>();
        }
    }
}

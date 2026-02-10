using System.Collections.Generic;
using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    /// <summary>
    /// Deterministic layout helpers for arena markers (XZ plane).
    /// </summary>
    public static class ArenaLayoutMath
    {
        public struct LayoutTarget
        {
            public Vector3 Position;
            public Quaternion Rotation;

            public LayoutTarget(Vector3 position, Quaternion rotation)
            {
                Position = position;
                Rotation = rotation;
            }
        }

        public static LayoutTarget ComputeSpawnBaseTargets(ArenaProfile profile, Rect boundsRect, ArenaCornerId team, ArenaSpawnSlot slot)
        {
            return ComputeSpawnBaseTarget(profile, boundsRect, team, slot);
        }

        public static Vector3 GetNearestCornerXZ(Rect rect, Vector3 reference, float y)
        {
            Vector3 a = new Vector3(rect.xMin, y, rect.yMin);
            Vector3 b = new Vector3(rect.xMax, y, rect.yMin);
            Vector3 c = new Vector3(rect.xMax, y, rect.yMax);
            Vector3 d = new Vector3(rect.xMin, y, rect.yMax);

            Vector3 nearest = a;
            float best = (reference - a).sqrMagnitude;

            float distB = (reference - b).sqrMagnitude;
            if (distB < best)
            {
                best = distB;
                nearest = b;
            }

            float distC = (reference - c).sqrMagnitude;
            if (distC < best)
            {
                best = distC;
                nearest = c;
            }

            float distD = (reference - d).sqrMagnitude;
            if (distD < best)
            {
                nearest = d;
            }

            return nearest;
        }

        public static Vector3 GetCornerTargetXZ(Rect rect, Vector3 cornerAWorld, Vector3 cornerBWorld, ArenaCornerId cornerId, float y)
        {
            Vector3 reference = cornerId == ArenaCornerId.A ? cornerAWorld : cornerBWorld;
            reference.y = y;
            return GetNearestCornerXZ(rect, reference, y);
        }

        public static LayoutTarget ComputeSpawnBaseTarget(ArenaProfile profile, Rect boundsRect, ArenaCornerId team, ArenaSpawnSlot slot)
        {
            Vector2 size = profile != null ? profile.SpawnBaseSize : Vector2.zero;
            return ComputeSpawnBaseTarget(profile, boundsRect, size, team, slot);
        }

        public static LayoutTarget ComputeSpawnBaseTarget(ArenaProfile profile, Rect boundsRect, Vector2 baseSize, ArenaCornerId team, ArenaSpawnSlot slot)
        {
            if (profile == null)
            {
                return new LayoutTarget(Vector3.zero, Quaternion.identity);
            }

            Rect allowed = ArenaMath.InsetRect(boundsRect, Mathf.Max(0f, profile.MinSpawnDistanceFromBounds));
            Vector2 size = baseSize;

            bool longIsX = allowed.width >= allowed.height;
            float longMin = longIsX ? allowed.xMin : allowed.yMin;
            float longMax = longIsX ? allowed.xMax : allowed.yMax;
            float shortMin = longIsX ? allowed.yMin : allowed.xMin;
            float shortMax = longIsX ? allowed.yMax : allowed.xMax;
            float longCenter = (longMin + longMax) * 0.5f;
            float shortCenter = (shortMin + shortMax) * 0.5f;

            float baseLong = longIsX ? size.x : size.y;
            float baseShort = longIsX ? size.y : size.x;

            float halfLong = baseLong * 0.5f;
            float halfShort = baseShort * 0.5f;

            float longPos = team == ArenaCornerId.A ? longMin + halfLong : longMax - halfLong;

            float shortSpan = shortMax - shortMin;
            float desiredOffset = (baseShort + Mathf.Max(0f, profile.MinDistanceBetweenBases)) * 0.5f;
            float maxOffset = Mathf.Max(0f, shortSpan * 0.5f - halfShort);
            float laneOffset = Mathf.Min(desiredOffset, maxOffset);

            float shortPos = shortCenter + (slot == ArenaSpawnSlot.Left ? -laneOffset : laneOffset);

            Vector3 pos = longIsX
                ? new Vector3(longPos, 0f, shortPos)
                : new Vector3(shortPos, 0f, longPos);

            Vector3 center = new Vector3(allowed.center.x, 0f, allowed.center.y);
            Vector3 forward = center - pos;
            if (forward.sqrMagnitude < 0.0001f)
            {
                forward = Vector3.forward;
            }

            Quaternion rot = Quaternion.LookRotation(new Vector3(forward.x, 0f, forward.z), Vector3.up);
            return new LayoutTarget(pos, rot);
        }

        public static int ComputeColumnTargets(ArenaProfile profile, Rect boundsRect, List<LayoutTarget> targets)
        {
            targets.Clear();
            if (profile == null)
            {
                return 0;
            }

            if (profile.ColumnPreset == ColumnPreset.None)
            {
                return 0;
            }

            Vector3 center = new Vector3(boundsRect.center.x, 0f, boundsRect.center.y);
            if (profile.ColumnPreset == ColumnPreset.Center1)
            {
                targets.Add(new LayoutTarget(center, Quaternion.identity));
                return 1;
            }

            if (profile.ColumnPreset == ColumnPreset.Offset2)
            {
                bool longIsX = boundsRect.width >= boundsRect.height;
                float offset = profile.ColumnPresetOffset.x;
                Vector3 off3 = longIsX ? new Vector3(offset, 0f, 0f) : new Vector3(0f, 0f, offset);
                targets.Add(new LayoutTarget(center + off3, Quaternion.identity));
                targets.Add(new LayoutTarget(center - off3, Quaternion.identity));
                return 2;
            }

            return 0;
        }

        public static Vector3 ClampPointToRectXZ(Vector3 point, Rect rect)
        {
            float x = Mathf.Clamp(point.x, rect.xMin, rect.xMax);
            float z = Mathf.Clamp(point.z, rect.yMin, rect.yMax);
            return new Vector3(x, point.y, z);
        }

        public static Vector3 PushAwayFromBases(Vector3 desired, float minDistanceFromBaseEdge, IReadOnlyList<ArenaSpawnBaseMarker> bases, ArenaProfile profile)
        {
            Vector3 result = desired;
            if (bases == null)
            {
                return result;
            }

            for (int i = 0; i < bases.Count; i++)
            {
                ArenaSpawnBaseMarker marker = bases[i];
                if (marker == null)
                {
                    continue;
                }

                Vector3 basePos = marker.transform.position;
                Vector2 baseSize = marker.GetSize(profile);
                float baseRadius = 0.5f * Mathf.Max(baseSize.x, baseSize.y);

                Vector2 baseXZ = new Vector2(basePos.x, basePos.z);
                Vector2 targetXZ = new Vector2(result.x, result.z);
                float required = minDistanceFromBaseEdge + baseRadius;
                float dist = Vector2.Distance(baseXZ, targetXZ);

                if (dist >= required || required <= 0f)
                {
                    continue;
                }

                Vector2 dir = (targetXZ - baseXZ);
                if (dir.sqrMagnitude < 0.0001f)
                {
                    dir = Vector2.right;
                }
                dir.Normalize();
                targetXZ = baseXZ + dir * required;
                result = new Vector3(targetXZ.x, result.y, targetXZ.y);
            }

            return result;
        }
    }
}

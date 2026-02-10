using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    /// <summary>
    /// Pure math helpers for arena authoring (XZ plane). Unit-test friendly.
    /// </summary>
    public static class ArenaMath
    {
        public static Rect RectFromCornersXZ(Vector3 a, Vector3 b)
        {
            float minX = Mathf.Min(a.x, b.x);
            float maxX = Mathf.Max(a.x, b.x);
            float minZ = Mathf.Min(a.z, b.z);
            float maxZ = Mathf.Max(a.z, b.z);
            return new Rect(minX, minZ, maxX - minX, maxZ - minZ);
        }

        public static Rect InsetRect(Rect rect, float inset)
        {
            return new Rect(
                rect.x + inset,
                rect.y + inset,
                rect.width - inset * 2f,
                rect.height - inset * 2f
            );
        }

        public static Vector3[] RectCornersXZ(Rect rect, float y)
        {
            return new[]
            {
                new Vector3(rect.xMin, y, rect.yMin),
                new Vector3(rect.xMax, y, rect.yMin),
                new Vector3(rect.xMax, y, rect.yMax),
                new Vector3(rect.xMin, y, rect.yMax)
            };
        }

        public static Rect RectFromCenterSizeXZ(Vector3 center, Vector2 size)
        {
            return new Rect(center.x - size.x * 0.5f, center.z - size.y * 0.5f, size.x, size.y);
        }

        public static bool RectContainsRect(Rect outer, Rect inner)
        {
            return inner.xMin >= outer.xMin && inner.xMax <= outer.xMax &&
                   inner.yMin >= outer.yMin && inner.yMax <= outer.yMax;
        }

        public static float RectDistance(Rect a, Rect b)
        {
            float dx = Mathf.Max(0f, Mathf.Max(a.xMin - b.xMax, b.xMin - a.xMax));
            float dy = Mathf.Max(0f, Mathf.Max(a.yMin - b.yMax, b.yMin - a.yMax));
            return Mathf.Sqrt(dx * dx + dy * dy);
        }
    }
}

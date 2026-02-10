using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    /// <summary>
    /// Editor visualization helper. Draws arena bounds, safety inset, spawn bases, and columns.
    /// </summary>
    [ExecuteAlways]
    public class ArenaGizmoDrawer : MonoBehaviour
    {
        public ArenaSceneBindings Bindings;
        public bool DrawWhenNotSelected = true;

        public Color BoundsColor = new Color(0.1f, 0.7f, 1f, 1f);
        public Color SafetyInsetColor = new Color(1f, 0.8f, 0.2f, 1f);
        public Color SpawnBaseColor = new Color(0.2f, 1f, 0.4f, 1f);
        public Color ColumnColor = new Color(1f, 0.3f, 0.3f, 1f);

        private void OnDrawGizmos()
        {
            if (DrawWhenNotSelected)
            {
                DrawGizmosInternal();
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (!DrawWhenNotSelected)
            {
                DrawGizmosInternal();
            }
        }

        private void DrawGizmosInternal()
        {
            if (Bindings == null || !Bindings.IsConfigured())
            {
                return;
            }

            ArenaProfile profile = Bindings.Profile;
            if (profile == null)
            {
                return;
            }

            Rect raw = Bindings.GetRawBoundsRectXZ();
            Rect inset = Bindings.GetBoundsRectXZ();
            float y = Bindings.GetReferenceY();

            DrawRectXZ(raw, y, BoundsColor);
            DrawRectXZ(inset, y, SafetyInsetColor);

            if (Bindings.SpawnBases != null)
            {
                Gizmos.color = SpawnBaseColor;
                for (int i = 0; i < Bindings.SpawnBases.Count; i++)
                {
                    ArenaSpawnBaseMarker baseMarker = Bindings.SpawnBases[i];
                    if (baseMarker == null)
                    {
                        continue;
                    }

                    Vector3 pos = baseMarker.transform.position;
                    Vector2 size = baseMarker.GetSize(profile);
                    Gizmos.DrawWireCube(new Vector3(pos.x, y, pos.z), new Vector3(size.x, 0.05f, size.y));
                }
            }

            if (profile.LayoutMode == LayoutMode.WithColumns)
            {
                ArenaValidationContext ctx = new ArenaValidationContext(profile, Bindings, false, false);
                Gizmos.color = ColumnColor;
                for (int i = 0; i < ctx.Columns.Count; i++)
                {
                    Vector3 pos = ctx.Columns[i].Position;
                    float size = ctx.Columns[i].SideLength;
                    Gizmos.DrawWireCube(new Vector3(pos.x, y, pos.z), new Vector3(size, 0.05f, size));
                }
            }
        }

        private static void DrawRectXZ(Rect rect, float y, Color color)
        {
            Gizmos.color = color;
            Vector3 a = new Vector3(rect.xMin, y, rect.yMin);
            Vector3 b = new Vector3(rect.xMax, y, rect.yMin);
            Vector3 c = new Vector3(rect.xMax, y, rect.yMax);
            Vector3 d = new Vector3(rect.xMin, y, rect.yMax);
            Gizmos.DrawLine(a, b);
            Gizmos.DrawLine(b, c);
            Gizmos.DrawLine(c, d);
            Gizmos.DrawLine(d, a);
        }
    }
}

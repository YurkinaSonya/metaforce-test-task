using System.Collections.Generic;
using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    public sealed class ArenaValidationContext
    {
        private static readonly List<ArenaSpawnBaseMarker> EmptySpawnBases = new List<ArenaSpawnBaseMarker>();
        private static readonly List<ColumnInstance> EmptyColumns = new List<ColumnInstance>();

        private readonly List<ArenaSpawnBaseMarker> spawnBases;
        private readonly List<ColumnInstance> columns;

        public ArenaProfile Profile { get; }
        public ArenaSceneBindings Bindings { get; }
        public bool EditorFull { get; }
        public bool ApplyOverrides { get; }
        public bool IsConfigured { get; }
        public Rect RawBoundsXZ { get; }
        public Rect InsetBoundsXZ { get; }
        public Vector2 DerivedPlaySize { get; }
        public float ReferenceY { get; }
        public IReadOnlyList<ArenaSpawnBaseMarker> SpawnBases => spawnBases ?? EmptySpawnBases;
        public IReadOnlyList<ColumnInstance> Columns => columns ?? EmptyColumns;
        public bool UsingColumnMarkers { get; private set; }
        public bool UsingColumnPreset { get; private set; }

        public ArenaValidationContext(ArenaProfile profile, ArenaSceneBindings bindings, bool editorFull, bool applyOverrides)
        {
            Profile = profile;
            Bindings = bindings;
            EditorFull = editorFull;
            ApplyOverrides = applyOverrides;

            if (profile == null || bindings == null)
            {
                spawnBases = EmptySpawnBases;
                columns = EmptyColumns;
                RawBoundsXZ = Rect.zero;
                InsetBoundsXZ = Rect.zero;
                DerivedPlaySize = Vector2.zero;
                ReferenceY = 0f;
                IsConfigured = false;
                return;
            }

            spawnBases = bindings.SpawnBases ?? EmptySpawnBases;
            columns = new List<ColumnInstance>();
            IsConfigured = bindings.CornerA != null && bindings.CornerB != null;

            if (IsConfigured)
            {
                Vector3 a = bindings.CornerA.WorldPosition;
                Vector3 b = bindings.CornerB.WorldPosition;
                ReferenceY = (a.y + b.y) * 0.5f;
                RawBoundsXZ = ArenaMath.RectFromCornersXZ(a, b);
                InsetBoundsXZ = ArenaMath.InsetRect(RawBoundsXZ, profile.SafetyInset);
                DerivedPlaySize = RawBoundsXZ.size;
            }
            else
            {
                ReferenceY = 0f;
                RawBoundsXZ = Rect.zero;
                InsetBoundsXZ = Rect.zero;
                DerivedPlaySize = Vector2.zero;
            }

            BuildColumns();
        }

        private void BuildColumns()
        {
            if (Profile == null || Bindings == null)
            {
                return;
            }

            if (Profile.LayoutMode != LayoutMode.WithColumns)
            {
                return;
            }

            bool hasMarkers = false;
            List<ArenaTrackingColumnMarker> markers = Bindings.Columns;
            if (markers != null)
            {
                for (int i = 0; i < markers.Count; i++)
                {
                    ArenaTrackingColumnMarker marker = markers[i];
                    if (marker == null)
                    {
                        continue;
                    }

                    float size = marker.GetSideLength(Profile);
                    columns.Add(new ColumnInstance(marker.transform.position, size, marker));
                    hasMarkers = true;
                }
            }

            if (hasMarkers)
            {
                UsingColumnMarkers = true;
                return;
            }

            if (!IsConfigured)
            {
                return;
            }

            if (Profile.ColumnPreset == ColumnPreset.None)
            {
                return;
            }

            UsingColumnPreset = true;
            float sizePreset = Mathf.Max(0f, Profile.ColumnFootprintSize);
            Vector3 center = new Vector3(RawBoundsXZ.center.x, ReferenceY, RawBoundsXZ.center.y);

            switch (Profile.ColumnPreset)
            {
                case ColumnPreset.Center1:
                    columns.Add(new ColumnInstance(center, sizePreset, Profile));
                    break;
                case ColumnPreset.Offset2:
                    bool longIsX = RawBoundsXZ.width >= RawBoundsXZ.height;
                    float offset = Profile.ColumnPresetOffset.x;
                    Vector3 off3 = longIsX ? new Vector3(offset, 0f, 0f) : new Vector3(0f, 0f, offset);
                    columns.Add(new ColumnInstance(center + off3, sizePreset, Profile));
                    columns.Add(new ColumnInstance(center - off3, sizePreset, Profile));
                    break;
            }
        }
    }
}

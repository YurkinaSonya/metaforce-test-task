using System.Collections.Generic;
using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    public sealed class ArenaValidationContext
    {
        private static readonly List<SpawnBaseRef> EmptySpawnBases = new List<SpawnBaseRef>();
        private static readonly List<ColumnInstance> EmptyColumns = new List<ColumnInstance>();

        private readonly List<SpawnBaseRef> spawnBases;
        private readonly List<ColumnInstance> columns;

        public ArenaProfile Profile { get; }
        public ArenaSceneBindings Bindings { get; }
        public bool EditorFull { get; }
        public bool IsConfigured { get; }
        public Rect RawBoundsXZ { get; }
        public Rect InsetBoundsXZ { get; }
        public Vector2 DerivedPlaySize { get; }
        public float ReferenceY { get; }
        public IReadOnlyList<SpawnBaseRef> SpawnBases => spawnBases ?? EmptySpawnBases;
        public IReadOnlyList<ColumnInstance> Columns => columns ?? EmptyColumns;
        public bool UsingColumnTransforms { get; private set; }
        public bool UsingColumnPreset { get; private set; }

        public ArenaValidationContext(ArenaProfile profile, ArenaSceneBindings bindings, bool editorFull)
        {
            Profile = profile;
            Bindings = bindings;
            EditorFull = editorFull;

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
            IsConfigured = bindings.CornerA != null && bindings.CornerB != null && profile != null;

            if (IsConfigured)
            {
                Vector3 a = bindings.CornerA.position;
                Vector3 b = bindings.CornerB.position;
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

            bool hasTransformColumns = false;
            List<Transform> transforms = Bindings.ColumnTransforms;
            if (transforms != null)
            {
                for (int i = 0; i < transforms.Count; i++)
                {
                    Transform t = transforms[i];
                    if (t == null)
                    {
                        continue;
                    }

                    columns.Add(new ColumnInstance(t.position, t));
                    hasTransformColumns = true;
                }
            }

            if (hasTransformColumns)
            {
                UsingColumnTransforms = true;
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
            Vector3 center = new Vector3(RawBoundsXZ.center.x, ReferenceY, RawBoundsXZ.center.y);

            switch (Profile.ColumnPreset)
            {
                case ColumnPreset.Center1:
                    columns.Add(new ColumnInstance(center, Profile));
                    break;
                case ColumnPreset.Offset2:
                    Vector2 offset = Profile.ColumnPresetOffset;
                    Vector3 off3 = new Vector3(offset.x, 0f, offset.y);
                    columns.Add(new ColumnInstance(center + off3, Profile));
                    columns.Add(new ColumnInstance(center - off3, Profile));
                    break;
            }
        }
    }
}

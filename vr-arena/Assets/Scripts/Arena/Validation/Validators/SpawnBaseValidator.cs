using System.Collections.Generic;
using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    internal sealed class SpawnBaseValidator : IArenaValidator
    {
        public string Name => "SpawnBaseValidator";

        public void Validate(ArenaProfile profile, ArenaValidationContext ctx, ValidationReport report)
        {
            IReadOnlyList<ArenaSpawnBaseMarker> bases = ctx.SpawnBases;
            if (bases == null || bases.Count == 0)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Info, "SPAWN_BASES_EMPTY", "No spawn bases are assigned.", ctx.Bindings));
                return;
            }

            float minBounds = Mathf.Max(0f, profile.MinSpawnDistanceFromBounds);
            float minBetween = Mathf.Max(0f, profile.MinDistanceBetweenBases);
            float minFromColumns = Mathf.Max(0f, profile.MinSpawnDistanceFromColumns);

            Rect allowed = ctx.InsetBoundsXZ;
            if (ctx.IsConfigured)
            {
                allowed = ArenaMath.InsetRect(allowed, minBounds);
                if (allowed.width <= 0f || allowed.height <= 0f)
                {
                    report.Add(new ValidationIssue(ValidationSeverity.Error, "SPAWN_BOUNDS_TOO_SMALL",
                        "MinSpawnDistanceFromBounds is too large for the current play area.", profile));
                }
            }

            List<Rect> baseRects = new List<Rect>(bases.Count);
            List<Vector3> basePositions = new List<Vector3>(bases.Count);
            List<Vector2> baseSizes = new List<Vector2>(bases.Count);

            bool recordUndo = ctx.ApplyOverrides && ctx.EditorFull && !Application.isPlaying;

            for (int i = 0; i < bases.Count; i++)
            {
                ArenaSpawnBaseMarker baseMarker = bases[i];
                if (baseMarker == null)
                {
                    report.Add(new ValidationIssue(ValidationSeverity.Error, "SPAWN_BASE_REF_NULL", "Spawn base marker is null.", ctx.Bindings));
                    continue;
                }
                if (ctx.Bindings != null)
                {
                    Transform baseTransform = baseMarker.transform;
                    if (ctx.Bindings.CornerA != null && ctx.Bindings.CornerA.transform == baseTransform ||
                        ctx.Bindings.CornerB != null && ctx.Bindings.CornerB.transform == baseTransform)
                    {
                        report.Add(new ValidationIssue(ValidationSeverity.Error, "SPAWN_BASE_ON_CORNER",
                            "Spawn base marker is assigned to a corner marker object.", baseMarker));
                        continue;
                    }
                }

                if (ctx.ApplyOverrides)
                {
                    baseMarker.ApplyOverrideScale(recordUndo);
                }

                Vector3 pos = baseMarker.transform.position;
                Vector2 size = baseMarker.GetSize(profile);
                if (size.x <= 0f || size.y <= 0f)
                {
                    report.Add(new ValidationIssue(ValidationSeverity.Error, "SPAWN_BASE_SIZE_INVALID", "Spawn base size is invalid.", baseMarker));
                }

                if (ctx.EditorFull && !baseMarker.UseOverrideSize)
                {
                    float tol = Mathf.Max(0f, profile.SpawnBaseSizeTolerance);
                    float sx = Mathf.Abs(size.x - profile.SpawnBaseSize.x);
                    float sy = Mathf.Abs(size.y - profile.SpawnBaseSize.y);
                    if (sx > tol || sy > tol)
                    {
                        report.Add(new ValidationIssue(ValidationSeverity.Error, "SPAWN_BASE_SIZE_MISMATCH",
                            $"Spawn base size ({size.x:F2} x {size.y:F2}) does not match SpawnBaseSize ({profile.SpawnBaseSize.x:F2} x {profile.SpawnBaseSize.y:F2}) within tolerance {tol:F2}.",
                            baseMarker));
                    }
                }

                Rect baseRect = ArenaMath.RectFromCenterSizeXZ(pos, size);

                if (ctx.IsConfigured)
                {
                    if (!ArenaMath.RectContainsRect(allowed, baseRect))
                    {
                        report.Add(new ValidationIssue(ValidationSeverity.Error, "SPAWN_BASE_OUT_OF_BOUNDS",
                            "Spawn base footprint is outside the allowed bounds (including SafetyInset and MinSpawnDistanceFromBounds).",
                            baseMarker).WithRectXZ(baseRect));
                    }
                }

                baseRects.Add(baseRect);
                basePositions.Add(pos);
                baseSizes.Add(size);
            }

            if (!ctx.EditorFull)
            {
                return;
            }

            for (int i = 0; i < baseRects.Count; i++)
            {
                for (int j = i + 1; j < baseRects.Count; j++)
                {
                    float distance = ArenaMath.RectDistance(baseRects[i], baseRects[j]);
                    if (distance <= 0f)
                    {
                        report.Add(new ValidationIssue(ValidationSeverity.Error, "SPAWN_BASES_OVERLAP",
                            "Spawn base footprints overlap.", ctx.Bindings));
                    }
                    else if (distance < minBetween)
                    {
                        report.Add(new ValidationIssue(ValidationSeverity.Error, "SPAWN_BASES_TOO_CLOSE",
                            $"Spawn bases are closer than MinDistanceBetweenBases ({minBetween:F2}).",
                            ctx.Bindings));
                    }
                }
            }

            if (ctx.Columns.Count > 0)
            {
                for (int i = 0; i < basePositions.Count; i++)
                {
                    Vector2 basePosXZ = new Vector2(basePositions[i].x, basePositions[i].z);
                    float baseRadius = 0.5f * Mathf.Max(baseSizes[i].x, baseSizes[i].y);

                    for (int c = 0; c < ctx.Columns.Count; c++)
                    {
                        Vector3 colPos3 = ctx.Columns[c].Position;
                        Vector2 colPosXZ = new Vector2(colPos3.x, colPos3.z);
                        float colHalf = Mathf.Max(0f, ctx.Columns[c].SideLength) * 0.5f;
                        float required = baseRadius + colHalf + minFromColumns;
                        float dist = Vector2.Distance(basePosXZ, colPosXZ);
                        if (dist < required)
                        {
                            report.Add(new ValidationIssue(ValidationSeverity.Error, "SPAWN_BASE_TOO_CLOSE_TO_COLUMN",
                                $"Spawn base is too close to a column (required >= {required:F2}).",
                                ctx.Bindings));
                        }
                    }
                }
            }
        }
    }
}

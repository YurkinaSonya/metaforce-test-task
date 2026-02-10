using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    internal sealed class ColumnValidator : IArenaValidator
    {
        public string Name => "ColumnValidator";

        public void Validate(ArenaProfile profile, ArenaValidationContext ctx, ValidationReport report)
        {
            if (profile.LayoutMode == LayoutMode.NoColumns)
            {
                if (profile.ColumnPreset != ColumnPreset.None)
                {
                    report.Add(new ValidationIssue(ValidationSeverity.Warning, "COLUMNS_PRESET_IGNORED",
                        "ColumnPreset is set but LayoutMode is NoColumns.", profile));
                }

                if (ctx.Bindings != null && ctx.Bindings.ColumnTransforms != null && ctx.Bindings.ColumnTransforms.Count > 0)
                {
                    report.Add(new ValidationIssue(ValidationSeverity.Warning, "COLUMNS_TRANSFORMS_IGNORED",
                        "ColumnTransforms are assigned but LayoutMode is NoColumns.", ctx.Bindings));
                }

                return;
            }

            if (profile.ColumnFootprintRadius <= 0f)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_RADIUS_INVALID",
                    "ColumnFootprintRadius must be positive.", profile));
            }

            if (ctx.Bindings != null && ctx.Bindings.ColumnTransforms != null)
            {
                for (int i = 0; i < ctx.Bindings.ColumnTransforms.Count; i++)
                {
                    if (ctx.Bindings.ColumnTransforms[i] == null)
                    {
                        report.Add(new ValidationIssue(ValidationSeverity.Warning, "COLUMNS_NULL_REF",
                            "A column Transform reference is null.", ctx.Bindings));
                    }
                }
            }

            if (ctx.Columns.Count == 0)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_MISSING",
                    "LayoutMode is WithColumns but no column transforms or preset positions are available.", profile));
                return;
            }

            if (!ctx.IsConfigured)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_NO_BOUNDS",
                    "Columns cannot be validated because CornerA/CornerB are missing.", profile));
                return;
            }

            if (ctx.UsingColumnTransforms && profile.ColumnPreset != ColumnPreset.None)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Info, "COLUMNS_PRESET_OVERRIDDEN",
                    "ColumnTransforms are assigned; ColumnPreset positions are ignored.", profile));
            }

            Rect allowed = ArenaMath.InsetRect(ctx.InsetBoundsXZ, profile.ColumnFootprintRadius);
            if (allowed.width <= 0f || allowed.height <= 0f)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_BOUNDS_TOO_SMALL",
                    "ColumnFootprintRadius is too large for the current play area.", profile));
            }

            for (int i = 0; i < ctx.Columns.Count; i++)
            {
                Vector3 pos = ctx.Columns[i].Position;
                if (pos.x < allowed.xMin || pos.x > allowed.xMax || pos.z < allowed.yMin || pos.z > allowed.yMax)
                {
                    report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_OUT_OF_BOUNDS",
                        "A column footprint is outside the allowed bounds (including SafetyInset).",
                        ctx.Columns[i].Context).WithPosition(pos));
                }
            }

            if (!ctx.EditorFull)
            {
                return;
            }

            float minCenterDistance = profile.ColumnFootprintRadius * 2f;
            for (int i = 0; i < ctx.Columns.Count; i++)
            {
                Vector2 a = new Vector2(ctx.Columns[i].Position.x, ctx.Columns[i].Position.z);
                for (int j = i + 1; j < ctx.Columns.Count; j++)
                {
                    Vector2 b = new Vector2(ctx.Columns[j].Position.x, ctx.Columns[j].Position.z);
                    float dist = Vector2.Distance(a, b);
                    if (dist < minCenterDistance)
                    {
                        report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_OVERLAP",
                            "Column footprints overlap.", profile));
                    }
                }
            }
        }
    }
}

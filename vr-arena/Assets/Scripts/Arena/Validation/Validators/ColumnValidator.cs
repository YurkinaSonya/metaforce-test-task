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

                if (ctx.Bindings != null && ctx.Bindings.Columns != null && ctx.Bindings.Columns.Count > 0)
                {
                    report.Add(new ValidationIssue(ValidationSeverity.Warning, "COLUMNS_MARKERS_IGNORED",
                        "Column markers are assigned but LayoutMode is NoColumns.", ctx.Bindings));
                }

                return;
            }

            if (profile.ColumnFootprintRadius <= 0f)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_RADIUS_INVALID",
                    "ColumnFootprintRadius must be positive.", profile));
            }

            if (ctx.Bindings != null && ctx.Bindings.Columns != null)
            {
                for (int i = 0; i < ctx.Bindings.Columns.Count; i++)
                {
                    if (ctx.Bindings.Columns[i] == null)
                    {
                        report.Add(new ValidationIssue(ValidationSeverity.Warning, "COLUMNS_NULL_REF",
                            "A column marker reference is null.", ctx.Bindings));
                    }
                }
            }

            if (ctx.Columns.Count == 0)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_MISSING",
                    "LayoutMode is WithColumns but no column markers or preset positions are available.", profile));
                return;
            }

            if (!ctx.IsConfigured)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_NO_BOUNDS",
                    "Columns cannot be validated because CornerA/CornerB are missing.", profile));
                return;
            }

            if (ctx.UsingColumnMarkers && profile.ColumnPreset != ColumnPreset.None)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Info, "COLUMNS_PRESET_OVERRIDDEN",
                    "Column markers are assigned; ColumnPreset positions are ignored.", profile));
            }

            for (int i = 0; i < ctx.Columns.Count; i++)
            {
                ColumnInstance col = ctx.Columns[i];
                float radius = Mathf.Max(0f, col.Radius);
                Rect allowed = ArenaMath.InsetRect(ctx.InsetBoundsXZ, radius);
                if (allowed.width <= 0f || allowed.height <= 0f)
                {
                    report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_BOUNDS_TOO_SMALL",
                        "Column footprint radius is too large for the current play area.", profile));
                    break;
                }

                Vector3 pos = col.Position;
                if (pos.x < allowed.xMin || pos.x > allowed.xMax || pos.z < allowed.yMin || pos.z > allowed.yMax)
                {
                    report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_OUT_OF_BOUNDS",
                        "A column footprint is outside the allowed bounds (including SafetyInset).",
                        col.Context).WithPosition(pos));
                }
            }

            if (!ctx.EditorFull)
            {
                return;
            }

            for (int i = 0; i < ctx.Columns.Count; i++)
            {
                Vector2 a = new Vector2(ctx.Columns[i].Position.x, ctx.Columns[i].Position.z);
                float ra = Mathf.Max(0f, ctx.Columns[i].Radius);
                for (int j = i + 1; j < ctx.Columns.Count; j++)
                {
                    Vector2 b = new Vector2(ctx.Columns[j].Position.x, ctx.Columns[j].Position.z);
                    float rb = Mathf.Max(0f, ctx.Columns[j].Radius);
                    float dist = Vector2.Distance(a, b);
                    if (dist < ra + rb)
                    {
                        report.Add(new ValidationIssue(ValidationSeverity.Error, "COLUMNS_OVERLAP",
                            "Column footprints overlap.", profile));
                    }
                }
            }
        }
    }
}

using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    internal sealed class BoundsValidator : IArenaValidator
    {
        public string Name => "BoundsValidator";

        public void Validate(ArenaProfile profile, ArenaValidationContext ctx, ValidationReport report)
        {
            if (ctx.Bindings == null)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "BINDINGS_NULL", "ArenaSceneBindings reference is null.", profile));
                return;
            }

            if (ctx.Bindings.CornerA == null)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "BOUNDS_CORNER_A_MISSING", "CornerA is not assigned.", ctx.Bindings));
            }

            if (ctx.Bindings.CornerB == null)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "BOUNDS_CORNER_B_MISSING", "CornerB is not assigned.", ctx.Bindings));
            }

            if (!ctx.IsConfigured)
            {
                return;
            }

            if (profile.ExpectedPlaySize.x <= 0f || profile.ExpectedPlaySize.y <= 0f)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "BOUNDS_EXPECTED_SIZE_INVALID", "ExpectedPlaySize must be positive.", profile));
            }

            Vector2 derived = ctx.DerivedPlaySize;
            if (derived.x <= 0f || derived.y <= 0f)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "BOUNDS_DERIVED_SIZE_INVALID", "Derived play area size is invalid (check corner positions).", profile));
            }

            float tolerance = Mathf.Max(0f, profile.SizeToleranceMeters);
            float dx = Mathf.Abs(derived.x - profile.ExpectedPlaySize.x);
            float dy = Mathf.Abs(derived.y - profile.ExpectedPlaySize.y);
            if (dx > tolerance || dy > tolerance)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "BOUNDS_SIZE_MISMATCH",
                    $"Derived size ({derived.x:F2} x {derived.y:F2}) does not match ExpectedPlaySize ({profile.ExpectedPlaySize.x:F2} x {profile.ExpectedPlaySize.y:F2}) within tolerance {tolerance:F2}.",
                    profile).WithRectXZ(ctx.RawBoundsXZ));
            }

            if (profile.SafetyInset < 0f)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "BOUNDS_NEGATIVE_INSET", "SafetyInset must be non-negative.", profile));
            }
            else if (profile.SafetyInset * 2f >= derived.x || profile.SafetyInset * 2f >= derived.y)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "BOUNDS_INSET_INVERTS",
                    "SafetyInset is too large and collapses/inverts the play area.", profile));
            }
        }
    }
}

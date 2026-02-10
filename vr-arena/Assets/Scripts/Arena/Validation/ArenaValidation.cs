namespace VRArena.ArenaAuthoring
{
    /*
    Usage:
    - Create an ArenaProfile asset via CreateAssetMenu.
    - Assign it to ArenaSceneBindings on a scene object.
    - Assign existing corner markers, spawn bases, and optional columns in the bindings.
    - Validation runs in editor via OnValidate on the bindings, and can be run manually via ArenaValidation.Validate().
    */
    public static class ArenaValidation
    {
        private static readonly IArenaValidator[] Validators =
        {
            new BoundsValidator(),
            new SpawnBaseValidator(),
            new ColumnValidator()
        };

        public static ValidationReport Validate(ArenaProfile profile, ArenaSceneBindings bindings, bool editorFull = true)
        {
            return Validate(profile, bindings, editorFull, false);
        }

        public static ValidationReport Validate(ArenaProfile profile, ArenaSceneBindings bindings, bool editorFull, bool applyOverrides)
        {
            ValidationReport report = new ValidationReport();

            if (profile == null)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "PROFILE_NULL", "ArenaProfile reference is null."));
                return report;
            }

            if (bindings == null)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "BINDINGS_NULL", "ArenaSceneBindings reference is null.", profile));
                return report;
            }

            if (bindings.Profile != null && bindings.Profile != profile)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Warning, "PROFILE_MISMATCH",
                    "ArenaSceneBindings.Profile does not match the profile passed to validation.", bindings));
            }
            else if (bindings.Profile == null)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Warning, "BINDINGS_PROFILE_MISSING",
                    "ArenaSceneBindings.Profile is not assigned.", bindings));
            }

            ArenaValidationContext ctx = new ArenaValidationContext(profile, bindings, editorFull, applyOverrides);
            for (int i = 0; i < Validators.Length; i++)
            {
                Validators[i].Validate(profile, ctx, report);
            }

            return report;
        }
    }
}

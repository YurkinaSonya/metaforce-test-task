using System.Collections.Generic;
using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    public static class ArenaValidation
    {
        private static readonly IArenaValidator[] Validators =
        {
            new BoundsValidator(),
            new SpawnBaseValidator(),
            new ColumnValidator()
        };

        public static ValidationReport Validate(ArenaProfile profile, bool editorFull = true)
        {
            ValidationReport report = new ValidationReport();

            if (profile == null)
            {
                report.Add(new ValidationIssue(ValidationSeverity.Error, "PROFILE_NULL", "ArenaProfile reference is null."));
                return report;
            }

            ArenaValidationContext ctx = new ArenaValidationContext(profile, editorFull);
            for (int i = 0; i < Validators.Length; i++)
            {
                Validators[i].Validate(profile, ctx, report);
            }

            return report;
        }
    }
}

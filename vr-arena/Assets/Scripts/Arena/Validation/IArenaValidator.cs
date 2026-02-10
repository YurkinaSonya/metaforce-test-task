using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    public interface IArenaValidator
    {
        string Name { get; }
        void Validate(ArenaProfile profile, ArenaValidationContext ctx, ValidationReport report);
    }
}
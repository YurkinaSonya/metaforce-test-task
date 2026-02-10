using System;
using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    [Serializable]
    public struct ValidationIssue
    {
        public ValidationSeverity Severity;
        public string Code;
        public string Message;
        public UnityEngine.Object Context;

        public bool HasPosition;
        public Vector3 Position;

        public bool HasRect;
        public Rect RectXZ;

        public ValidationIssue(ValidationSeverity severity, string code, string message, UnityEngine.Object context = null)
        {
            Severity = severity;
            Code = code;
            Message = message;
            Context = context;
            HasPosition = false;
            Position = default;
            HasRect = false;
            RectXZ = default;
        }

        public ValidationIssue WithPosition(Vector3 position)
        {
            HasPosition = true;
            Position = position;
            return this;
        }

        public ValidationIssue WithRectXZ(Rect rect)
        {
            HasRect = true;
            RectXZ = rect;
            return this;
        }
    }
}

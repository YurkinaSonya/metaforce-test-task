using System;
using System.Collections.Generic;
using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    [Serializable]
    public class ValidationReport
    {
        [SerializeField] private List<ValidationIssue> issues = new List<ValidationIssue>();
        [SerializeField] private int errorCount;
        [SerializeField] private int warningCount;
        [SerializeField] private int infoCount;

        public IReadOnlyList<ValidationIssue> Issues => issues;
        public int ErrorCount => errorCount;
        public int WarningCount => warningCount;
        public int InfoCount => infoCount;
        public bool HasErrors => errorCount > 0;
        public bool HasWarnings => warningCount > 0;

        public void Clear()
        {
            issues.Clear();
            errorCount = 0;
            warningCount = 0;
            infoCount = 0;
        }

        public void Add(ValidationIssue issue)
        {
            issues.Add(issue);
            switch (issue.Severity)
            {
                case ValidationSeverity.Error:
                    errorCount++;
                    break;
                case ValidationSeverity.Warning:
                    warningCount++;
                    break;
                case ValidationSeverity.Info:
                    infoCount++;
                    break;
            }
        }

        public string BuildSummary()
        {
            return $"Errors: {errorCount}, Warnings: {warningCount}, Info: {infoCount}";
        }
    }
}

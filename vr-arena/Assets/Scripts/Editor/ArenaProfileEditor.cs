#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace VRArena.ArenaAuthoring
{
    [CustomEditor(typeof(ArenaProfile))]
    public class ArenaProfileEditor : Editor
    {
        private SerializedProperty profileIdProp;
        private SerializedProperty layoutModeProp;
        private SerializedProperty expectedPlaySizeProp;
        private SerializedProperty safetyInsetProp;
        private SerializedProperty cornerAProp;
        private SerializedProperty cornerBProp;
        private SerializedProperty sizeToleranceProp;

        private SerializedProperty spawnBaseSizeProp;
        private SerializedProperty spawnBaseSizeToleranceProp;
        private SerializedProperty minSpawnDistanceFromBoundsProp;
        private SerializedProperty minSpawnDistanceFromColumnsProp;
        private SerializedProperty minDistanceBetweenBasesProp;
        private SerializedProperty spawnBasesProp;

        private SerializedProperty columnPresetProp;
        private SerializedProperty columnFootprintRadiusProp;
        private SerializedProperty columnPresetOffsetProp;
        private SerializedProperty columnTransformsProp;

        private SerializedProperty warnOnLongSightlinesProp;

        private void OnEnable()
        {
            profileIdProp = serializedObject.FindProperty("profileId");
            layoutModeProp = serializedObject.FindProperty("layoutMode");
            expectedPlaySizeProp = serializedObject.FindProperty("expectedPlaySize");
            safetyInsetProp = serializedObject.FindProperty("safetyInset");
            cornerAProp = serializedObject.FindProperty("cornerA");
            cornerBProp = serializedObject.FindProperty("cornerB");
            sizeToleranceProp = serializedObject.FindProperty("sizeToleranceMeters");

            spawnBaseSizeProp = serializedObject.FindProperty("spawnBaseSize");
            spawnBaseSizeToleranceProp = serializedObject.FindProperty("spawnBaseSizeTolerance");
            minSpawnDistanceFromBoundsProp = serializedObject.FindProperty("minSpawnDistanceFromBounds");
            minSpawnDistanceFromColumnsProp = serializedObject.FindProperty("minSpawnDistanceFromColumns");
            minDistanceBetweenBasesProp = serializedObject.FindProperty("minDistanceBetweenBases");
            spawnBasesProp = serializedObject.FindProperty("spawnBases");

            columnPresetProp = serializedObject.FindProperty("columnPreset");
            columnFootprintRadiusProp = serializedObject.FindProperty("columnFootprintRadius");
            columnPresetOffsetProp = serializedObject.FindProperty("columnPresetOffset");
            columnTransformsProp = serializedObject.FindProperty("columnTransforms");

            warnOnLongSightlinesProp = serializedObject.FindProperty("warnOnLongSightlines");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.LabelField("Identity", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(profileIdProp);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Layout", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(layoutModeProp);
            EditorGUILayout.PropertyField(expectedPlaySizeProp);
            EditorGUILayout.PropertyField(safetyInsetProp);
            EditorGUILayout.PropertyField(cornerAProp);
            EditorGUILayout.PropertyField(cornerBProp);
            EditorGUILayout.PropertyField(sizeToleranceProp);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Spawn Bases", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(spawnBaseSizeProp);
            EditorGUILayout.PropertyField(spawnBaseSizeToleranceProp);
            EditorGUILayout.PropertyField(minSpawnDistanceFromBoundsProp);
            EditorGUILayout.PropertyField(minSpawnDistanceFromColumnsProp);
            EditorGUILayout.PropertyField(minDistanceBetweenBasesProp);
            EditorGUILayout.PropertyField(spawnBasesProp, true);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Columns", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(columnPresetProp);
            EditorGUILayout.PropertyField(columnFootprintRadiusProp);
            EditorGUILayout.PropertyField(columnPresetOffsetProp);
            EditorGUILayout.PropertyField(columnTransformsProp, true);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Authoring Flags", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(warnOnLongSightlinesProp);

            serializedObject.ApplyModifiedProperties();

            ArenaProfile profile = (ArenaProfile)target;
            DrawComputedInfo(profile);
            DrawValidationReport(profile);

            EditorGUILayout.Space();
            if (GUILayout.Button("Validate Now"))
            {
                profile.ValidateAndCache(true);
                Repaint();
            }
        }

        private static void DrawComputedInfo(ArenaProfile profile)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Computed Info", EditorStyles.boldLabel);

            if (!profile.IsConfigured())
            {
                EditorGUILayout.HelpBox("CornerA/CornerB are not assigned.", MessageType.Info);
                return;
            }

            Rect raw = profile.GetRawBoundsRectXZ();
            Vector2 size = raw.size;
            EditorGUILayout.LabelField("Derived Size (m)", $"{size.x:F2} x {size.y:F2}");

            Vector3[] corners = profile.GetWorldCornersXZ();
            if (corners.Length == 4)
            {
                EditorGUILayout.Vector3Field("Corner 0", corners[0]);
                EditorGUILayout.Vector3Field("Corner 1", corners[1]);
                EditorGUILayout.Vector3Field("Corner 2", corners[2]);
                EditorGUILayout.Vector3Field("Corner 3", corners[3]);
            }

            int spawnCount = profile.SpawnBases != null ? profile.SpawnBases.Count : 0;
            EditorGUILayout.LabelField("Spawn Bases", spawnCount.ToString());
            EditorGUILayout.LabelField("Column Preset", profile.ColumnPreset.ToString());
        }

        private static void DrawValidationReport(ArenaProfile profile)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Validation Report", EditorStyles.boldLabel);

            ValidationReport report = profile.LastValidationReport;
            if (report == null)
            {
                EditorGUILayout.HelpBox("No validation report yet. Use Validate Now.", MessageType.Info);
                return;
            }

            EditorGUILayout.HelpBox(report.BuildSummary(), MessageType.None);

            IReadOnlyList<ValidationIssue> issues = report.Issues;
            for (int i = 0; i < issues.Count; i++)
            {
                ValidationIssue issue = issues[i];
                MessageType type = MessageType.Info;
                switch (issue.Severity)
                {
                    case ValidationSeverity.Error:
                        type = MessageType.Error;
                        break;
                    case ValidationSeverity.Warning:
                        type = MessageType.Warning;
                        break;
                }

                EditorGUILayout.HelpBox($"{issue.Code}: {issue.Message}", type);
            }
        }
    }
}
#endif

#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VRArena.ArenaAuthoring;

namespace VRArena.Tools.Authoring
{
    [CustomEditor(typeof(ArenaSceneBindings))]
    public class ArenaSceneBindingsEditor : Editor
    {
        private SerializedProperty profileProp;
        private SerializedProperty cornerAProp;
        private SerializedProperty cornerBProp;
        private SerializedProperty spawnBasesProp;
        private SerializedProperty columnsProp;
        private SerializedProperty blockoutRootProp;
        private SerializedProperty floorMaterialProp;
        private SerializedProperty wallMaterialProp;

        private void OnEnable()
        {
            profileProp = serializedObject.FindProperty("profile");
            cornerAProp = serializedObject.FindProperty("cornerA");
            cornerBProp = serializedObject.FindProperty("cornerB");
            spawnBasesProp = serializedObject.FindProperty("spawnBases");
            columnsProp = serializedObject.FindProperty("columns");
            blockoutRootProp = serializedObject.FindProperty("blockoutRoot");
            floorMaterialProp = serializedObject.FindProperty("floorMaterial");
            wallMaterialProp = serializedObject.FindProperty("wallMaterial");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.LabelField("Profile", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(profileProp);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Arena Corners", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(cornerAProp);
            EditorGUILayout.PropertyField(cornerBProp);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Spawn Bases", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(spawnBasesProp, true);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Columns", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(columnsProp, true);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Bake", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(blockoutRootProp);
            EditorGUILayout.PropertyField(floorMaterialProp);
            EditorGUILayout.PropertyField(wallMaterialProp);

            serializedObject.ApplyModifiedProperties();

            ArenaSceneBindings bindings = (ArenaSceneBindings)target;
            DrawProfileSummary(bindings);
            DrawComputedInfo(bindings);
            DrawValidationReport(bindings);

            EditorGUILayout.Space();
            if (GUILayout.Button("Validate Now (Full)"))
            {
                bindings.ValidateAndCache(true);
                Repaint();
            }

            if (GUILayout.Button("Bake Arena Prefab..."))
            {
                ArenaBaker.BakePrefab(bindings);
                Repaint();
            }

            if (GUILayout.Button("Apply Layout"))
            {
                RecordLayoutUndo(bindings);
                bindings.ApplyLayout();
                EditorSceneManager.MarkSceneDirty(bindings.gameObject.scene);
                Repaint();
            }
        }

        private static void RecordLayoutUndo(ArenaSceneBindings bindings)
        {
            if (bindings == null)
            {
                return;
            }

            List<Object> toRecord = new List<Object>();
            if (bindings.SpawnBases != null)
            {
                for (int i = 0; i < bindings.SpawnBases.Count; i++)
                {
                    ArenaSpawnBaseMarker marker = bindings.SpawnBases[i];
                    if (marker != null && !IsCornerTransform(bindings, marker.transform))
                    {
                        toRecord.Add(marker.transform);
                    }
                }
            }

            if (bindings.Columns != null)
            {
                for (int i = 0; i < bindings.Columns.Count; i++)
                {
                    ArenaTrackingColumnMarker marker = bindings.Columns[i];
                    if (marker != null && !IsCornerTransform(bindings, marker.transform))
                    {
                        toRecord.Add(marker.transform);
                    }
                }
            }

            if (toRecord.Count > 0)
            {
                Undo.RecordObjects(toRecord.ToArray(), "Apply Arena Layout");
            }
        }

        private static bool IsCornerTransform(ArenaSceneBindings bindings, Transform candidate)
        {
            if (bindings == null || candidate == null)
            {
                return false;
            }

            if (bindings.CornerA != null && bindings.CornerA.transform == candidate)
            {
                return true;
            }

            return bindings.CornerB != null && bindings.CornerB.transform == candidate;
        }

        private static void DrawProfileSummary(ArenaSceneBindings bindings)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Profile Summary", EditorStyles.boldLabel);

            if (bindings == null || bindings.Profile == null)
            {
                EditorGUILayout.HelpBox("ArenaProfile is not assigned.", MessageType.Warning);
                return;
            }

            ArenaProfile profile = bindings.Profile;
            EditorGUILayout.LabelField("Profile", profile.name);
            EditorGUILayout.LabelField("Expected Size (m)", $"{profile.ExpectedPlaySize.x:F2} x {profile.ExpectedPlaySize.y:F2}");
            EditorGUILayout.LabelField("Safety Inset (m)", profile.SafetyInset.ToString("F2"));
            EditorGUILayout.LabelField("Layout Mode", profile.LayoutMode.ToString());
            EditorGUILayout.LabelField("Column Preset", profile.ColumnPreset.ToString());
        }

        private static void DrawComputedInfo(ArenaSceneBindings bindings)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Computed Info", EditorStyles.boldLabel);

            if (bindings == null || !bindings.IsConfigured())
            {
                EditorGUILayout.HelpBox("Assign a profile and both corners to compute bounds.", MessageType.Info);
                return;
            }

            Rect raw = bindings.GetRawBoundsRectXZ();
            Vector2 size = raw.size;
            EditorGUILayout.LabelField("Derived Size (m)", $"{size.x:F2} x {size.y:F2}");

            Vector3[] corners = bindings.GetWorldCornersXZ();
            if (corners.Length == 4)
            {
                EditorGUILayout.Vector3Field("Corner 0", corners[0]);
                EditorGUILayout.Vector3Field("Corner 1", corners[1]);
                EditorGUILayout.Vector3Field("Corner 2", corners[2]);
                EditorGUILayout.Vector3Field("Corner 3", corners[3]);
            }

            int spawnCount = bindings.SpawnBases != null ? bindings.SpawnBases.Count : 0;
            int columnCount = bindings.Columns != null ? bindings.Columns.Count : 0;
            EditorGUILayout.LabelField("Spawn Bases", spawnCount.ToString());
            EditorGUILayout.LabelField("Columns", columnCount.ToString());
        }

        private static void DrawValidationReport(ArenaSceneBindings bindings)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Validation Report", EditorStyles.boldLabel);

            ValidationReport report = bindings != null ? bindings.LastValidationReport : null;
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

                EditorGUILayout.BeginVertical("box");
                EditorGUILayout.HelpBox($"{issue.Code}: {issue.Message}", type);
                if (issue.Context != null)
                {
                    if (GUILayout.Button("Ping Context"))
                    {
                        EditorGUIUtility.PingObject(issue.Context);
                    }
                }
                EditorGUILayout.EndVertical();
            }
        }
    }
}
#endif

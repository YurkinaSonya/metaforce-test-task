#if UNITY_EDITOR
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
        private SerializedProperty sizeToleranceProp;

        private SerializedProperty spawnBaseSizeProp;
        private SerializedProperty spawnBaseSizeToleranceProp;
        private SerializedProperty minSpawnDistanceFromBoundsProp;
        private SerializedProperty minSpawnDistanceFromColumnsProp;
        private SerializedProperty minDistanceBetweenBasesProp;

        private SerializedProperty columnPresetProp;
        private SerializedProperty columnFootprintRadiusProp;
        private SerializedProperty columnPresetOffsetProp;

        private SerializedProperty warnOnLongSightlinesProp;

        private void OnEnable()
        {
            profileIdProp = serializedObject.FindProperty("profileId");
            layoutModeProp = serializedObject.FindProperty("layoutMode");
            expectedPlaySizeProp = serializedObject.FindProperty("expectedPlaySize");
            safetyInsetProp = serializedObject.FindProperty("safetyInset");
            sizeToleranceProp = serializedObject.FindProperty("sizeToleranceMeters");

            spawnBaseSizeProp = serializedObject.FindProperty("spawnBaseSize");
            spawnBaseSizeToleranceProp = serializedObject.FindProperty("spawnBaseSizeTolerance");
            minSpawnDistanceFromBoundsProp = serializedObject.FindProperty("minSpawnDistanceFromBounds");
            minSpawnDistanceFromColumnsProp = serializedObject.FindProperty("minSpawnDistanceFromColumns");
            minDistanceBetweenBasesProp = serializedObject.FindProperty("minDistanceBetweenBases");

            columnPresetProp = serializedObject.FindProperty("columnPreset");
            columnFootprintRadiusProp = serializedObject.FindProperty("columnFootprintRadius");
            columnPresetOffsetProp = serializedObject.FindProperty("columnPresetOffset");

            warnOnLongSightlinesProp = serializedObject.FindProperty("warnOnLongSightlines");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.HelpBox("Scene references are stored on ArenaSceneBindings. Assign this profile there for validation.", MessageType.Info);

            EditorGUILayout.LabelField("Identity", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(profileIdProp);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Layout", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(layoutModeProp);
            EditorGUILayout.PropertyField(expectedPlaySizeProp);
            EditorGUILayout.PropertyField(safetyInsetProp);
            EditorGUILayout.PropertyField(sizeToleranceProp);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Spawn Bases", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(spawnBaseSizeProp);
            EditorGUILayout.PropertyField(spawnBaseSizeToleranceProp);
            EditorGUILayout.PropertyField(minSpawnDistanceFromBoundsProp);
            EditorGUILayout.PropertyField(minSpawnDistanceFromColumnsProp);
            EditorGUILayout.PropertyField(minDistanceBetweenBasesProp);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Columns", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(columnPresetProp);
            EditorGUILayout.PropertyField(columnFootprintRadiusProp);
            EditorGUILayout.PropertyField(columnPresetOffsetProp);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Authoring Flags", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(warnOnLongSightlinesProp);

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif

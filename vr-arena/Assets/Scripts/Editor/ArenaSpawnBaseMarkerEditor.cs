#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using VRArena.ArenaAuthoring;

namespace VRArena.Tools.Authoring
{
    [CustomEditor(typeof(ArenaSpawnBaseMarker))]
    public class ArenaSpawnBaseMarkerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            ArenaSpawnBaseMarker marker = (ArenaSpawnBaseMarker)target;
            if (!ArenaAuthoringEditorUtil.TryGetBindingsFor(marker, out ArenaSceneBindings bindings) || bindings.Profile == null)
            {
                EditorGUILayout.HelpBox("No ArenaSceneBindings/Profile found for this marker.", MessageType.Info);
                return;
            }

            ArenaProfile profile = bindings.Profile;
            Vector2 size = marker.GetSize(profile);
            Rect rect = marker.GetFootprintRectXZ(profile);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Computed", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Effective Size", $"{size.x:F2} x {size.y:F2}");
            EditorGUILayout.LabelField("Footprint Center", $"({rect.center.x:F2}, {rect.center.y:F2})");
            EditorGUILayout.LabelField("Footprint Size", $"{rect.width:F2} x {rect.height:F2}");
        }
    }
}
#endif

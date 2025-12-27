#if UNITY_EDITOR
using UnityEngine; using UnityEditor; using ToadFoot.Core;
namespace ToadFoot.Editor.Events
{
    [CustomEditor(typeof(GameEvent))]
    public class GameEventEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            var e = (GameEvent)target;
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Debug", EditorStyles.boldLabel);
            GUI.enabled = Application.isPlaying;
            EditorGUILayout.LabelField($"Listeners: {e.ListenerCount}");
            if (GUILayout.Button("Raise")) e.Raise();
            GUI.enabled = true;
        }
    }
}
#endif

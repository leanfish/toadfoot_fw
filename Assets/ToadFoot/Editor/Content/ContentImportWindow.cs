#if UNITY_EDITOR
using UnityEngine; using UnityEditor;
namespace ToadFoot.Editor.Content
{
    public class ContentImportWindow : EditorWindow
    {
        enum Type { Weapons, Items, Enemies }
        Type _type; string _path; ImportResult _result; Vector2 _scroll;
        [MenuItem("Tools/ToadFoot/Content Importer")] static void Show() => GetWindow<ContentImportWindow>("Importer");
        void OnGUI()
        {
            EditorGUILayout.LabelField("Content Importer", EditorStyles.boldLabel);
            _type = (Type)EditorGUILayout.EnumPopup("Type", _type);
            EditorGUILayout.BeginHorizontal(); _path = EditorGUILayout.TextField("CSV", _path); if (GUILayout.Button("...", GUILayout.Width(30))) { var p = EditorUtility.OpenFilePanel("CSV", "Assets/Game/Content/CSV", "csv"); if (!string.IsNullOrEmpty(p)) _path = p; } EditorGUILayout.EndHorizontal();
            GUI.enabled = !string.IsNullOrEmpty(_path); if (GUILayout.Button("Import", GUILayout.Height(25))) { _result = _type switch { Type.Weapons => new WeaponImporter().Import(_path), Type.Items => new ItemImporter().Import(_path), Type.Enemies => new EnemyImporter().Import(_path), _ => null }; } GUI.enabled = true;
            if (_result != null) { _scroll = EditorGUILayout.BeginScrollView(_scroll, GUILayout.Height(150)); EditorGUILayout.LabelField($"Created: {_result.Created.Count}, Updated: {_result.Updated.Count}"); foreach (var w in _result.Warnings) EditorGUILayout.HelpBox(w, MessageType.Warning); foreach (var e in _result.Errors) EditorGUILayout.HelpBox(e, MessageType.Error); EditorGUILayout.EndScrollView(); }
        }
    }
}
#endif

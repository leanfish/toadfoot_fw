#if UNITY_EDITOR
using System.Collections.Generic; using System.Linq; using UnityEngine; using UnityEditor; using ToadFoot.Content;
namespace ToadFoot.Editor.Validation
{
    public class ProjectValidator : EditorWindow
    {
        List<string> _errors = new(), _warnings = new(); Vector2 _scroll;
        [MenuItem("Tools/ToadFoot/Validate")] static void Show() => GetWindow<ProjectValidator>("Validator");
        void OnGUI()
        {
            if (GUILayout.Button("Validate", GUILayout.Height(25))) Run();
            EditorGUILayout.LabelField($"Errors: {_errors.Count}, Warnings: {_warnings.Count}");
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (var e in _errors) EditorGUILayout.HelpBox(e, MessageType.Error);
            foreach (var w in _warnings) EditorGUILayout.HelpBox(w, MessageType.Warning);
            EditorGUILayout.EndScrollView();
        }
        void Run()
        {
            _errors.Clear(); _warnings.Clear();
            // Check duplicate weapon IDs
            var wg = AssetDatabase.FindAssets("t:WeaponData", new[] { "Assets/Game/Content" });
            var ids = new Dictionary<string, string>();
            foreach (var g in wg) { var p = AssetDatabase.GUIDToAssetPath(g); var w = AssetDatabase.LoadAssetAtPath<WeaponData>(p); if (string.IsNullOrEmpty(w.weaponId)) continue; if (ids.TryGetValue(w.weaponId, out var ex)) _errors.Add($"Dup ID: {w.weaponId}"); else ids[w.weaponId] = p; if (w.icon == null) _warnings.Add($"No icon: {w.weaponId}"); }
            // Check build settings
            if (EditorBuildSettings.scenes.Length == 0) _errors.Add("No scenes in build");
        }
    }
}
#endif

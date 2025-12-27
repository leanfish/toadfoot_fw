#if UNITY_EDITOR
using System.IO; using UnityEngine; using UnityEditor; using ToadFoot.Core;
namespace ToadFoot.Editor.Wizards
{
    public class ProjectSetupWizard : EditorWindow
    {
        string _name = "MyGame"; bool _folders = true, _events = true;
        [MenuItem("Tools/ToadFoot/Project Setup")] static void Show() => GetWindow<ProjectSetupWizard>("Setup");
        void OnGUI()
        {
            EditorGUILayout.LabelField("Project Setup", EditorStyles.boldLabel);
            _name = EditorGUILayout.TextField("Name", _name);
            _folders = EditorGUILayout.Toggle("Create Folders", _folders);
            _events = EditorGUILayout.Toggle("Create Events", _events);
            if (GUILayout.Button("Create", GUILayout.Height(25))) { if (_folders) Folders(); if (_events) Events(); AssetDatabase.Refresh(); EditorUtility.DisplayDialog("Done", "Project created", "OK"); }
        }
        void Folders() { string[] f = { "Assets/Game", "Assets/Game/Scenes", "Assets/Game/Content", "Assets/Game/Content/CSV", "Assets/Game/Content/Weapons", "Assets/Game/Content/Items", "Assets/Game/Content/Enemies", "Assets/Game/Prefabs", "Assets/Game/Prefabs/Characters", "Assets/Game/Prefabs/Weapons", "Assets/Game/Prefabs/Projectiles", "Assets/Game/Prefabs/Items", "Assets/Game/Prefabs/Enemies", "Assets/Game/Prefabs/UI", "Assets/Game/Art", "Assets/Game/Art/Icons", "Assets/Game/Audio", "Assets/Game/Audio/Music", "Assets/Game/Audio/SFX", "Assets/Game/Events", "Assets/Game/Scripts", "Assets/Resources", "Assets/Resources/ToadFoot" }; foreach (var p in f) if (!AssetDatabase.IsValidFolder(p)) { var d = Path.GetDirectoryName(p).Replace("\\", "/"); AssetDatabase.CreateFolder(d, Path.GetFileName(p)); } }
        void Events() { string[] e = { "OnGameStart", "OnGamePause", "OnPlayerSpawned", "OnPlayerDied", "OnLevelComplete" }; foreach (var n in e) { var p = $"Assets/Game/Events/{n}.asset"; if (!File.Exists(p)) AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<GameEvent>(), p); } }
    }
}
#endif

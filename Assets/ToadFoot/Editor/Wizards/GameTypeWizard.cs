#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using ToadFoot.Editor.Data;
using System.IO;

namespace ToadFoot.Editor.Wizards
{
    public class GameTypeWizard : EditorWindow
    {
        private string gameName = "My Game";
        private GamePerspective perspective = GamePerspective.ThirdPerson;
        private GameCoreLoop coreLoop = GameCoreLoop.Action;
        private GameCombatStyle combatStyle = GameCombatStyle.RealTime;
        private GamePlayerCount playerCount = GamePlayerCount.SinglePlayer;

        private GameTypeManifest existingManifest;
        private Vector2 scrollPos;

        [MenuItem("Tools/ToadFoot/Wizards/Game Type Setup", false, 100)]
        public static void ShowWindow()
        {
            var window = GetWindow<GameTypeWizard>("Game Type Setup");
            window.minSize = new Vector2(400, 500);
            window.LoadExistingManifest();
        }

        private void LoadExistingManifest()
        {
            // Check if manifest already exists
            string path = "Assets/ToadFoot/Runtime/ScriptableObjects/GameTypeManifest.asset";
            existingManifest = AssetDatabase.LoadAssetAtPath<GameTypeManifest>(path);

            if (existingManifest != null)
            {
                gameName = existingManifest.gameName;
                perspective = existingManifest.perspective;
                coreLoop = existingManifest.coreLoop;
                combatStyle = existingManifest.combatStyle;
                playerCount = existingManifest.playerCount;
            }
        }

        private void OnGUI()
        {
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            // Header
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Game Type Setup", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Configure your game type. This determines what options appear in Character and Weapon wizards.",
                MessageType.Info);
            EditorGUILayout.Space(10);

            // Status
            if (existingManifest != null)
            {
                EditorGUILayout.HelpBox(
                    $"Existing manifest found. Last modified: {existingManifest.lastModified}",
                    MessageType.None);
                EditorGUILayout.Space(5);
            }

            // Game Name
            EditorGUILayout.LabelField("Project", EditorStyles.boldLabel);
            gameName = EditorGUILayout.TextField("Game Name", gameName);
            EditorGUILayout.Space(10);

            // Perspective
            EditorGUILayout.LabelField("Perspective", EditorStyles.boldLabel);
            perspective = (GamePerspective)EditorGUILayout.EnumPopup("Camera Style", perspective);
            DrawPerspectiveHelp();
            EditorGUILayout.Space(10);

            // Core Loop
            EditorGUILayout.LabelField("Core Loop", EditorStyles.boldLabel);
            coreLoop = (GameCoreLoop)EditorGUILayout.EnumPopup("Primary Gameplay", coreLoop);
            DrawCoreLoopHelp();
            EditorGUILayout.Space(10);

            // Combat
            EditorGUILayout.LabelField("Combat", EditorStyles.boldLabel);
            combatStyle = (GameCombatStyle)EditorGUILayout.EnumPopup("Combat Style", combatStyle);
            DrawCombatHelp();
            EditorGUILayout.Space(10);

            // Player Count
            EditorGUILayout.LabelField("Players", EditorStyles.boldLabel);
            playerCount = (GamePlayerCount)EditorGUILayout.EnumPopup("Player Count", playerCount);
            EditorGUILayout.Space(20);

            // Summary
            DrawSummary();
            EditorGUILayout.Space(20);

            // Generate Button
            GUI.backgroundColor = new Color(0.4f, 0.8f, 0.4f);
            if (GUILayout.Button(existingManifest != null ? "Update Game Type" : "Create Game Type", GUILayout.Height(40)))
            {
                GenerateManifest();
            }
            GUI.backgroundColor = Color.white;

            EditorGUILayout.EndScrollView();
        }

        private void DrawPerspectiveHelp()
        {
            string help = perspective switch
            {
                GamePerspective.FirstPerson => "Camera at player's eyes. Shooters, horror, immersive sims.",
                GamePerspective.ThirdPerson => "Camera behind player. Action, adventure, RPG.",
                GamePerspective.TopDown => "Camera above. Strategy, ARPG, twin-stick.",
                GamePerspective.SideScroller => "Camera to the side. Platformers, beat 'em ups.",
                GamePerspective.FixedCamera => "Pre-set camera angles. Classic survival horror, point-and-click.",
                _ => ""
            };
            EditorGUILayout.HelpBox(help, MessageType.None);
        }

        private void DrawCoreLoopHelp()
        {
            string help = coreLoop switch
            {
                GameCoreLoop.Action => "Combat-focused. Fast reflexes, skill expression.",
                GameCoreLoop.Exploration => "Discovery-focused. Environmental puzzles, secrets.",
                GameCoreLoop.Narrative => "Story-focused. Dialogue, choices, character drama.",
                GameCoreLoop.Strategy => "Tactics-focused. Planning, resource management.",
                GameCoreLoop.Hybrid => "Mixed gameplay. Multiple pillars equally weighted.",
                _ => ""
            };
            EditorGUILayout.HelpBox(help, MessageType.None);
        }

        private void DrawCombatHelp()
        {
            string help = combatStyle switch
            {
                GameCombatStyle.None => "No combat. Puzzles, narrative, exploration only.",
                GameCombatStyle.RealTime => "Live action. Attacks, dodges, combos.",
                GameCombatStyle.TurnBased => "Sequential turns. Think, then act.",
                GameCombatStyle.CardBased => "Deckbuilding. Draw, play, synergize.",
                _ => ""
            };
            EditorGUILayout.HelpBox(help, MessageType.None);
        }

        private void DrawSummary()
        {
            EditorGUILayout.LabelField("Summary", EditorStyles.boldLabel);

            string summary = $"{gameName}\n";
            summary += $"- {perspective} perspective\n";
            summary += $"- {coreLoop} core loop\n";
            summary += $"- {combatStyle} combat\n";
            summary += $"- {playerCount}";

            EditorGUILayout.HelpBox(summary, MessageType.None);
        }

        private void GenerateManifest()
        {
            // Ensure directory exists
            string dir = "Assets/ToadFoot/Runtime/ScriptableObjects";
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string path = $"{dir}/GameTypeManifest.asset";

            GameTypeManifest manifest;
            if (existingManifest != null)
            {
                manifest = existingManifest;
            }
            else
            {
                manifest = ScriptableObject.CreateInstance<GameTypeManifest>();
                AssetDatabase.CreateAsset(manifest, path);
            }

            manifest.gameName = gameName;
            manifest.perspective = perspective;
            manifest.coreLoop = coreLoop;
            manifest.combatStyle = combatStyle;
            manifest.playerCount = playerCount;
            manifest.lastModified = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            if (string.IsNullOrEmpty(manifest.createdDate))
            {
                manifest.createdDate = manifest.lastModified;
            }

            EditorUtility.SetDirty(manifest);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            existingManifest = manifest;

            EditorUtility.DisplayDialog("Game Type Setup",
                $"Game type manifest saved!\n\nCharacter and Weapon wizards will now use these settings.",
                "OK");

            // Ping the asset
            EditorGUIUtility.PingObject(manifest);
        }
    }
}
#endif

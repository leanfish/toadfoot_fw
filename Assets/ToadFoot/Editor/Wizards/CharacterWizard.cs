#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using ToadFoot.Editor.Data;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ToadFoot.Editor.Wizards
{
    public class CharacterWizard : EditorWindow
    {
        // Step tracking
        private int currentStep = 0;
        private readonly string[] stepNames = { "Role", "Model", "Archetype", "Animations", "Generate" };

        // Step 1: Role
        public enum CharacterRole
        {
            Player,
            NPC_Friendly,
            NPC_Enemy,
            NPC_Ambient
        }
        private CharacterRole role = CharacterRole.Player;

        // Step 2: Model
        private GameObject selectedFBX;
        private UnityEditor.Editor modelPreviewEditor;

        // Step 3: Archetype
        public enum CharacterArchetype
        {
            // Action archetypes
            Unarmed,
            Melee,
            Ranged,
            MeleeRangedHybrid,
            // Non-combat archetypes
            Walker,
            PointAndClick
        }
        private CharacterArchetype archetype = CharacterArchetype.Melee;

        // Step 4: Animations
        private Dictionary<string, List<AnimationClipInfo>> availableAnimations = new Dictionary<string, List<AnimationClipInfo>>();
        private Vector2 animScrollPos;

        // Context
        private GameTypeManifest manifest;
        private string characterName = "NewCharacter";

        private class AnimationClipInfo
        {
            public AnimationClip clip;
            public string category;
            public string name;
            public bool selected;
        }

        [MenuItem("Tools/ToadFoot/Wizards/Character Builder", false, 101)]
        public static void ShowWindow()
        {
            var window = GetWindow<CharacterWizard>("Character Builder");
            window.minSize = new Vector2(500, 600);
            window.LoadManifest();
            window.ScanAnimationLibrary();
        }

        private void LoadManifest()
        {
            string path = "Assets/ToadFoot/Runtime/ScriptableObjects/GameTypeManifest.asset";
            manifest = AssetDatabase.LoadAssetAtPath<GameTypeManifest>(path);
        }

        private void ScanAnimationLibrary()
        {
            availableAnimations.Clear();
            string libraryPath = "Assets/ToadFoot/AnimationLibrary";

            if (!Directory.Exists(libraryPath))
            {
                Directory.CreateDirectory(libraryPath);
                Directory.CreateDirectory($"{libraryPath}/Locomotion");
                Directory.CreateDirectory($"{libraryPath}/Combat");
                Directory.CreateDirectory($"{libraryPath}/Reactions");
                Directory.CreateDirectory($"{libraryPath}/Interaction");
                Directory.CreateDirectory($"{libraryPath}/Emotes");
                AssetDatabase.Refresh();
                return;
            }

            string[] categories = Directory.GetDirectories(libraryPath);
            foreach (string categoryPath in categories)
            {
                string category = Path.GetFileName(categoryPath);
                availableAnimations[category] = new List<AnimationClipInfo>();

                string[] files = Directory.GetFiles(categoryPath, "*.fbx");
                foreach (string file in files)
                {
                    string assetPath = file.Replace("\\", "/");
                    var clips = AssetDatabase.LoadAllAssetsAtPath(assetPath)
                        .OfType<AnimationClip>()
                        .Where(c => !c.name.StartsWith("__preview__"));

                    foreach (var clip in clips)
                    {
                        availableAnimations[category].Add(new AnimationClipInfo
                        {
                            clip = clip,
                            category = category,
                            name = Path.GetFileNameWithoutExtension(file),
                            selected = false
                        });
                    }
                }

                // Also check for standalone .anim files
                string[] animFiles = Directory.GetFiles(categoryPath, "*.anim");
                foreach (string file in animFiles)
                {
                    string assetPath = file.Replace("\\", "/");
                    var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(assetPath);
                    if (clip != null)
                    {
                        availableAnimations[category].Add(new AnimationClipInfo
                        {
                            clip = clip,
                            category = category,
                            name = clip.name,
                            selected = false
                        });
                    }
                }
            }

            // Pre-select based on archetype
            PreselectAnimationsForArchetype();
        }

        private void PreselectAnimationsForArchetype()
        {
            // Clear previous selections
            foreach (var category in availableAnimations.Values)
            {
                foreach (var anim in category)
                {
                    anim.selected = false;
                }
            }

            // Default selections for common archetypes
            var toSelect = new List<string>();

            switch (archetype)
            {
                case CharacterArchetype.Melee:
                case CharacterArchetype.MeleeRangedHybrid:
                    toSelect.AddRange(new[] { "idle", "walk", "run", "attack", "hit", "death", "dodge", "block" });
                    break;
                case CharacterArchetype.Ranged:
                    toSelect.AddRange(new[] { "idle", "walk", "run", "shoot", "reload", "hit", "death", "dodge" });
                    break;
                case CharacterArchetype.Unarmed:
                    toSelect.AddRange(new[] { "idle", "walk", "run", "punch", "kick", "hit", "death", "dodge" });
                    break;
                case CharacterArchetype.Walker:
                case CharacterArchetype.PointAndClick:
                    toSelect.AddRange(new[] { "idle", "walk", "talk", "pickup", "use" });
                    break;
            }

            foreach (var category in availableAnimations.Values)
            {
                foreach (var anim in category)
                {
                    string lower = anim.name.ToLower();
                    if (toSelect.Any(s => lower.Contains(s)))
                    {
                        anim.selected = true;
                    }
                }
            }
        }

        private void OnGUI()
        {
            // Check for manifest
            if (manifest == null)
            {
                EditorGUILayout.HelpBox(
                    "No Game Type Manifest found. Please run Game Type Setup first.",
                    MessageType.Error);
                if (GUILayout.Button("Open Game Type Setup"))
                {
                    GameTypeWizard.ShowWindow();
                }
                return;
            }

            // Header
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Character Builder", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"Game: {manifest.gameName} | {manifest.perspective} | {manifest.combatStyle}", EditorStyles.miniLabel);
            EditorGUILayout.Space(5);

            // Step indicator
            DrawStepIndicator();
            EditorGUILayout.Space(10);

            // Current step content
            switch (currentStep)
            {
                case 0: DrawRoleStep(); break;
                case 1: DrawModelStep(); break;
                case 2: DrawArchetypeStep(); break;
                case 3: DrawAnimationsStep(); break;
                case 4: DrawGenerateStep(); break;
            }

            // Navigation
            EditorGUILayout.Space(20);
            DrawNavigation();
        }

        private void DrawStepIndicator()
        {
            EditorGUILayout.BeginHorizontal();
            for (int i = 0; i < stepNames.Length; i++)
            {
                GUI.backgroundColor = (i == currentStep) ? Color.cyan :
                                     (i < currentStep) ? Color.green : Color.gray;
                GUILayout.Button($"{i + 1}. {stepNames[i]}", GUILayout.Height(25));
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();
        }

        private void DrawRoleStep()
        {
            EditorGUILayout.LabelField("Step 1: Character Role", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("What type of character is this?", MessageType.Info);
            EditorGUILayout.Space(10);

            role = (CharacterRole)EditorGUILayout.EnumPopup("Role", role);

            EditorGUILayout.Space(10);
            string roleHelp = role switch
            {
                CharacterRole.Player => "The player-controlled character. Gets input handling, camera target, player-specific components.",
                CharacterRole.NPC_Friendly => "Non-hostile NPCs. Dialogue triggers, shop/quest hooks, idle behaviors.",
                CharacterRole.NPC_Enemy => "Hostile NPCs. AI controller, combat brain, health, aggro system.",
                CharacterRole.NPC_Ambient => "Background characters. Waypoint walking, schedules, no interaction.",
                _ => ""
            };
            EditorGUILayout.HelpBox(roleHelp, MessageType.None);

            EditorGUILayout.Space(10);
            characterName = EditorGUILayout.TextField("Character Name", characterName);
        }

        private void DrawModelStep()
        {
            EditorGUILayout.LabelField("Step 2: Select Model", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Drag your character FBX here.", MessageType.Info);
            EditorGUILayout.Space(10);

            EditorGUI.BeginChangeCheck();
            selectedFBX = (GameObject)EditorGUILayout.ObjectField("Character FBX", selectedFBX, typeof(GameObject), false);
            if (EditorGUI.EndChangeCheck())
            {
                // Recreate preview editor when model changes
                if (modelPreviewEditor != null)
                {
                    DestroyImmediate(modelPreviewEditor);
                }
            }

            if (selectedFBX != null)
            {
                EditorGUILayout.Space(10);

                // Model info
                var animator = selectedFBX.GetComponent<Animator>();
                if (animator != null && animator.avatar != null)
                {
                    EditorGUILayout.LabelField($"Rig: {(animator.avatar.isHuman ? "Humanoid" : "Generic")}", EditorStyles.miniLabel);
                }

                // Preview
                if (modelPreviewEditor == null)
                {
                    modelPreviewEditor = UnityEditor.Editor.CreateEditor(selectedFBX);
                }
                modelPreviewEditor.OnInteractivePreviewGUI(
                    GUILayoutUtility.GetRect(200, 200),
                    EditorStyles.helpBox);
            }
            else
            {
                EditorGUILayout.HelpBox("No model selected.", MessageType.Warning);
            }
        }

        private void DrawArchetypeStep()
        {
            EditorGUILayout.LabelField("Step 3: Character Archetype", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("This pre-selects appropriate animations.", MessageType.Info);
            EditorGUILayout.Space(10);

            // Filter archetypes based on game type
            EditorGUI.BeginChangeCheck();

            if (manifest.combatStyle == GameCombatStyle.None)
            {
                // Non-combat game - only show non-combat archetypes
                int selected = archetype == CharacterArchetype.PointAndClick ? 1 : 0;
                selected = EditorGUILayout.Popup("Archetype", selected, new[] { "Walker", "Point-and-Click" });
                archetype = selected == 0 ? CharacterArchetype.Walker : CharacterArchetype.PointAndClick;
            }
            else if (manifest.perspective == GamePerspective.TopDown)
            {
                // Top-down - different options
                archetype = (CharacterArchetype)EditorGUILayout.EnumPopup("Archetype", archetype);
            }
            else
            {
                // Full options
                archetype = (CharacterArchetype)EditorGUILayout.EnumPopup("Archetype", archetype);
            }

            if (EditorGUI.EndChangeCheck())
            {
                PreselectAnimationsForArchetype();
            }

            EditorGUILayout.Space(10);
            string archetypeHelp = archetype switch
            {
                CharacterArchetype.Unarmed => "Fists and feet. Punch, kick, grapple.",
                CharacterArchetype.Melee => "Swords, axes, clubs. Close-range combat.",
                CharacterArchetype.Ranged => "Guns, bows, spells. Distance combat.",
                CharacterArchetype.MeleeRangedHybrid => "Both melee and ranged. Weapon switching.",
                CharacterArchetype.Walker => "Movement only. No combat, dialogue-focused.",
                CharacterArchetype.PointAndClick => "Click-to-move. Classic adventure game style.",
                _ => ""
            };
            EditorGUILayout.HelpBox(archetypeHelp, MessageType.None);
        }

        private void DrawAnimationsStep()
        {
            EditorGUILayout.LabelField("Step 4: Animations", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Select which animations to include. Pre-selected based on archetype.", MessageType.Info);
            EditorGUILayout.Space(10);

            if (availableAnimations.Count == 0 || availableAnimations.Values.All(v => v.Count == 0))
            {
                EditorGUILayout.HelpBox(
                    "No animations found in AnimationLibrary.\n\n" +
                    "Add .fbx or .anim files to:\n" +
                    "Assets/ToadFoot/AnimationLibrary/[Category]/\n\n" +
                    "Categories: Locomotion, Combat, Reactions, Interaction, Emotes",
                    MessageType.Warning);

                if (GUILayout.Button("Refresh Animation Library"))
                {
                    ScanAnimationLibrary();
                }
                return;
            }

            animScrollPos = EditorGUILayout.BeginScrollView(animScrollPos, GUILayout.Height(350));

            foreach (var kvp in availableAnimations)
            {
                if (kvp.Value.Count == 0) continue;

                EditorGUILayout.LabelField(kvp.Key, EditorStyles.boldLabel);
                EditorGUI.indentLevel++;

                foreach (var anim in kvp.Value)
                {
                    EditorGUILayout.BeginHorizontal();
                    anim.selected = EditorGUILayout.Toggle(anim.selected, GUILayout.Width(20));
                    EditorGUILayout.LabelField(anim.name);
                    if (anim.clip != null)
                    {
                        EditorGUILayout.LabelField($"{anim.clip.length:F2}s", EditorStyles.miniLabel, GUILayout.Width(50));
                    }
                    EditorGUILayout.EndHorizontal();
                }

                EditorGUI.indentLevel--;
                EditorGUILayout.Space(5);
            }

            EditorGUILayout.EndScrollView();

            // Quick actions
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Select All"))
            {
                foreach (var cat in availableAnimations.Values)
                    foreach (var a in cat) a.selected = true;
            }
            if (GUILayout.Button("Select None"))
            {
                foreach (var cat in availableAnimations.Values)
                    foreach (var a in cat) a.selected = false;
            }
            if (GUILayout.Button("Reset to Archetype"))
            {
                PreselectAnimationsForArchetype();
            }
            EditorGUILayout.EndHorizontal();
        }

        private void DrawGenerateStep()
        {
            EditorGUILayout.LabelField("Step 5: Generate", EditorStyles.boldLabel);
            EditorGUILayout.Space(10);

            // Summary
            EditorGUILayout.LabelField("Summary", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"Name: {characterName}");
            EditorGUILayout.LabelField($"Role: {role}");
            EditorGUILayout.LabelField($"Model: {(selectedFBX != null ? selectedFBX.name : "None")}");
            EditorGUILayout.LabelField($"Archetype: {archetype}");

            int animCount = availableAnimations.Values.Sum(v => v.Count(a => a.selected));
            EditorGUILayout.LabelField($"Animations: {animCount} selected");

            EditorGUILayout.Space(10);

            // What will be generated
            EditorGUILayout.LabelField("Will Generate:", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(GetGenerationSummary(), MessageType.None);

            EditorGUILayout.Space(20);

            // Validation
            bool canGenerate = ValidateGeneration();

            GUI.enabled = canGenerate;
            GUI.backgroundColor = canGenerate ? new Color(0.4f, 0.8f, 0.4f) : Color.gray;
            if (GUILayout.Button("Generate Character", GUILayout.Height(40)))
            {
                GenerateCharacter();
            }
            GUI.backgroundColor = Color.white;
            GUI.enabled = true;
        }

        private string GetGenerationSummary()
        {
            string summary = $"- Prefab: Assets/Game/Characters/{(role == CharacterRole.Player ? "Player" : "NPCs")}/{characterName}.prefab\n";
            summary += $"- Animator Controller: {characterName}_Controller.controller\n";
            summary += "- Components: ";

            var components = new List<string>();
            switch (role)
            {
                case CharacterRole.Player:
                    components.AddRange(new[] { "CharacterController", "PlayerInput", "Health", "CameraTarget" });
                    break;
                case CharacterRole.NPC_Friendly:
                    components.AddRange(new[] { "DialogueTrigger", "Interactable", "IdleBehavior" });
                    break;
                case CharacterRole.NPC_Enemy:
                    components.AddRange(new[] { "AIController", "Health", "CombatBrain", "TickRegistration" });
                    break;
                case CharacterRole.NPC_Ambient:
                    components.AddRange(new[] { "WaypointWalker", "Scheduler" });
                    break;
            }
            summary += string.Join(", ", components);

            return summary;
        }

        private bool ValidateGeneration()
        {
            if (string.IsNullOrEmpty(characterName))
            {
                EditorGUILayout.HelpBox("Character name required.", MessageType.Error);
                return false;
            }
            if (selectedFBX == null)
            {
                EditorGUILayout.HelpBox("Model required.", MessageType.Error);
                return false;
            }
            return true;
        }

        private void GenerateCharacter()
        {
            // Determine output path
            string folder = role == CharacterRole.Player ? "Player" : "NPCs";
            string dir = $"Assets/Game/Characters/{folder}";
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // Create prefab from FBX
            string prefabPath = $"{dir}/{characterName}.prefab";

            // Instantiate the model
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(selectedFBX);
            instance.name = characterName;

            // Add components based on role
            AddComponentsForRole(instance);

            // Create animator controller
            CreateAnimatorController(instance, dir);

            // Save as prefab
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            DestroyImmediate(instance);

            EditorUtility.DisplayDialog("Character Builder",
                $"Character created!\n\n{prefabPath}",
                "OK");

            EditorGUIUtility.PingObject(prefab);
        }

        private void AddComponentsForRole(GameObject go)
        {
            // Ensure Animator exists
            var animator = go.GetComponent<Animator>();
            if (animator == null)
            {
                animator = go.AddComponent<Animator>();
            }

            switch (role)
            {
                case CharacterRole.Player:
                    if (go.GetComponent<CharacterController>() == null)
                        go.AddComponent<CharacterController>();
                    // Add placeholder components - these would be your actual scripts
                    // go.AddComponent<PlayerController>();
                    // go.AddComponent<Health>();
                    break;

                case CharacterRole.NPC_Friendly:
                    // go.AddComponent<DialogueTrigger>();
                    // go.AddComponent<Interactable>();
                    break;

                case CharacterRole.NPC_Enemy:
                    // go.AddComponent<AIController>();
                    // go.AddComponent<Health>();
                    // go.AddComponent<CombatBrain>();
                    break;

                case CharacterRole.NPC_Ambient:
                    // go.AddComponent<WaypointWalker>();
                    break;
            }
        }

        private void CreateAnimatorController(GameObject go, string outputDir)
        {
            string controllerPath = $"{outputDir}/{characterName}_Controller.controller";

            var controller = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

            // Add parameters
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
            if (manifest.HasCombat)
            {
                controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
                controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
                controller.AddParameter("IsDead", AnimatorControllerParameterType.Bool);
            }

            // Get the base layer
            var rootStateMachine = controller.layers[0].stateMachine;

            // Add states for selected animations
            foreach (var category in availableAnimations)
            {
                foreach (var anim in category.Value.Where(a => a.selected && a.clip != null))
                {
                    var state = rootStateMachine.AddState(anim.name);
                    state.motion = anim.clip;

                    // Set idle as default
                    if (anim.name.ToLower().Contains("idle"))
                    {
                        rootStateMachine.defaultState = state;
                    }
                }
            }

            // Assign to animator
            var animator = go.GetComponent<Animator>();
            animator.runtimeAnimatorController = controller;

            AssetDatabase.SaveAssets();
        }

        private void DrawNavigation()
        {
            EditorGUILayout.BeginHorizontal();

            GUI.enabled = currentStep > 0;
            if (GUILayout.Button("<- Back", GUILayout.Height(30)))
            {
                currentStep--;
            }
            GUI.enabled = true;

            GUILayout.FlexibleSpace();

            GUI.enabled = currentStep < stepNames.Length - 1;
            if (GUILayout.Button("Next ->", GUILayout.Height(30)))
            {
                currentStep++;
            }
            GUI.enabled = true;

            EditorGUILayout.EndHorizontal();
        }

        private void OnDestroy()
        {
            if (modelPreviewEditor != null)
            {
                DestroyImmediate(modelPreviewEditor);
            }
        }
    }
}
#endif

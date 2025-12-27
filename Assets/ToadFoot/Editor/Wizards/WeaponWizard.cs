#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using ToadFoot.Editor.Data;
using ToadFoot.Content;
using System.IO;

namespace ToadFoot.Editor.Wizards
{
    public class WeaponWizard : EditorWindow
    {
        // Step tracking
        private int currentStep = 0;
        private readonly string[] stepNames = { "Class", "Model", "Grip", "Stats", "Generate" };

        // Step 1: Class
        public enum WeaponClass
        {
            Melee_OneHanded,
            Melee_TwoHanded,
            Ranged_Pistol,
            Ranged_Rifle,
            Ranged_Thrown,
            Shield
        }
        private WeaponClass weaponClass = WeaponClass.Melee_OneHanded;

        // Step 2: Model
        private GameObject selectedModel;
        private UnityEditor.Editor modelPreviewEditor;

        // Step 3: Grip
        private Vector3 gripPosition = Vector3.zero;
        private Vector3 gripRotation = Vector3.zero;
        private Vector3 secondaryGripPosition = Vector3.zero;
        private bool hasSecondaryGrip = false;

        // Step 4: Stats
        private float damage = 10f;
        private float attackSpeed = 1f;
        private float range = 2f;
        private float fireRate = 0.5f;
        private string ammoType = "Bullet";
        private int magazineSize = 12;
        private float spread = 0.1f;

        // Context
        private GameTypeManifest manifest;
        private string weaponName = "NewWeapon";

        [MenuItem("Tools/ToadFoot/Wizards/Weapon Builder", false, 102)]
        public static void ShowWindow()
        {
            var window = GetWindow<WeaponWizard>("Weapon Builder");
            window.minSize = new Vector2(450, 550);
            window.LoadManifest();
        }

        private void LoadManifest()
        {
            string path = "Assets/ToadFoot/Runtime/ScriptableObjects/GameTypeManifest.asset";
            manifest = AssetDatabase.LoadAssetAtPath<GameTypeManifest>(path);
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

            // Check for combat
            if (!manifest.HasCombat)
            {
                EditorGUILayout.HelpBox(
                    $"Game type '{manifest.gameName}' has no combat.\n\nWeapon Builder is not needed.",
                    MessageType.Warning);
                return;
            }

            // Header
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Weapon Builder", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"Game: {manifest.gameName}", EditorStyles.miniLabel);
            EditorGUILayout.Space(5);

            // Step indicator
            DrawStepIndicator();
            EditorGUILayout.Space(10);

            // Current step content
            switch (currentStep)
            {
                case 0: DrawClassStep(); break;
                case 1: DrawModelStep(); break;
                case 2: DrawGripStep(); break;
                case 3: DrawStatsStep(); break;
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

        private void DrawClassStep()
        {
            EditorGUILayout.LabelField("Step 1: Weapon Class", EditorStyles.boldLabel);
            EditorGUILayout.Space(10);

            weaponClass = (WeaponClass)EditorGUILayout.EnumPopup("Class", weaponClass);

            EditorGUILayout.Space(10);
            string classHelp = weaponClass switch
            {
                WeaponClass.Melee_OneHanded => "Swords, axes, maces. Single hand, allows shield or dual wield.",
                WeaponClass.Melee_TwoHanded => "Greatswords, halberds, staves. Both hands, more damage.",
                WeaponClass.Ranged_Pistol => "Handguns, revolvers. One hand, fast, close-mid range.",
                WeaponClass.Ranged_Rifle => "Rifles, shotguns, SMGs. Two hands, varied ranges.",
                WeaponClass.Ranged_Thrown => "Grenades, knives, axes. Single use or returning.",
                WeaponClass.Shield => "Shields, bucklers. Defensive, can bash.",
                _ => ""
            };
            EditorGUILayout.HelpBox(classHelp, MessageType.None);

            // Update secondary grip based on class
            hasSecondaryGrip = weaponClass == WeaponClass.Melee_TwoHanded ||
                              weaponClass == WeaponClass.Ranged_Rifle;

            EditorGUILayout.Space(10);
            weaponName = EditorGUILayout.TextField("Weapon Name", weaponName);
        }

        private void DrawModelStep()
        {
            EditorGUILayout.LabelField("Step 2: Select Model", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Drag your weapon model here.", MessageType.Info);
            EditorGUILayout.Space(10);

            EditorGUI.BeginChangeCheck();
            selectedModel = (GameObject)EditorGUILayout.ObjectField("Weapon Model", selectedModel, typeof(GameObject), false);
            if (EditorGUI.EndChangeCheck())
            {
                if (modelPreviewEditor != null)
                {
                    DestroyImmediate(modelPreviewEditor);
                }
            }

            if (selectedModel != null)
            {
                EditorGUILayout.Space(10);

                // Preview
                if (modelPreviewEditor == null)
                {
                    modelPreviewEditor = UnityEditor.Editor.CreateEditor(selectedModel);
                }
                modelPreviewEditor.OnInteractivePreviewGUI(
                    GUILayoutUtility.GetRect(200, 200),
                    EditorStyles.helpBox);

                // Bounds info
                var renderer = selectedModel.GetComponentInChildren<Renderer>();
                if (renderer != null)
                {
                    var bounds = renderer.bounds;
                    EditorGUILayout.LabelField($"Size: {bounds.size.x:F2} x {bounds.size.y:F2} x {bounds.size.z:F2}", EditorStyles.miniLabel);
                }
            }
            else
            {
                EditorGUILayout.HelpBox("No model selected.", MessageType.Warning);
            }
        }

        private void DrawGripStep()
        {
            EditorGUILayout.LabelField("Step 3: Grip Configuration", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Set where the hand grips the weapon.", MessageType.Info);
            EditorGUILayout.Space(10);

            EditorGUILayout.LabelField("Primary Grip", EditorStyles.boldLabel);
            gripPosition = EditorGUILayout.Vector3Field("Position", gripPosition);
            gripRotation = EditorGUILayout.Vector3Field("Rotation", gripRotation);

            if (hasSecondaryGrip)
            {
                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField("Secondary Grip (Off-hand)", EditorStyles.boldLabel);
                secondaryGripPosition = EditorGUILayout.Vector3Field("Position", secondaryGripPosition);
            }

            EditorGUILayout.Space(10);
            EditorGUILayout.HelpBox(
                "Tip: Position is relative to weapon pivot.\n" +
                "X = left/right, Y = up/down, Z = forward/back",
                MessageType.None);

            // Reset button
            if (GUILayout.Button("Reset to Default"))
            {
                gripPosition = Vector3.zero;
                gripRotation = Vector3.zero;
                secondaryGripPosition = new Vector3(0, 0.3f, 0);
            }
        }

        private void DrawStatsStep()
        {
            EditorGUILayout.LabelField("Step 4: Weapon Stats", EditorStyles.boldLabel);
            EditorGUILayout.Space(10);

            bool isMelee = weaponClass == WeaponClass.Melee_OneHanded ||
                          weaponClass == WeaponClass.Melee_TwoHanded;
            bool isRanged = weaponClass == WeaponClass.Ranged_Pistol ||
                           weaponClass == WeaponClass.Ranged_Rifle ||
                           weaponClass == WeaponClass.Ranged_Thrown;
            bool isShield = weaponClass == WeaponClass.Shield;

            // Common
            damage = EditorGUILayout.FloatField("Damage", damage);

            if (isMelee)
            {
                attackSpeed = EditorGUILayout.Slider("Attack Speed", attackSpeed, 0.5f, 3f);
                range = EditorGUILayout.Slider("Range", range, 1f, 5f);
            }

            if (isRanged)
            {
                fireRate = EditorGUILayout.Slider("Fire Rate (shots/sec)", fireRate, 0.1f, 20f);
                spread = EditorGUILayout.Slider("Spread", spread, 0f, 1f);

                if (weaponClass != WeaponClass.Ranged_Thrown)
                {
                    EditorGUILayout.Space(5);
                    ammoType = EditorGUILayout.TextField("Ammo Type", ammoType);
                    magazineSize = EditorGUILayout.IntSlider("Magazine Size", magazineSize, 1, 100);
                }
            }

            if (isShield)
            {
                EditorGUILayout.LabelField("Shield Stats", EditorStyles.miniLabel);
                // Block percentage, bash damage, etc.
            }
        }

        private void DrawGenerateStep()
        {
            EditorGUILayout.LabelField("Step 5: Generate", EditorStyles.boldLabel);
            EditorGUILayout.Space(10);

            // Summary
            EditorGUILayout.LabelField("Summary", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"Name: {weaponName}");
            EditorGUILayout.LabelField($"Class: {weaponClass}");
            EditorGUILayout.LabelField($"Model: {(selectedModel != null ? selectedModel.name : "None")}");
            EditorGUILayout.LabelField($"Damage: {damage}");

            EditorGUILayout.Space(10);

            // Output
            string folderPath = GetOutputFolder();
            EditorGUILayout.LabelField("Will Generate:", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                $"- Prefab: {folderPath}/{weaponName}.prefab\n" +
                $"- WeaponData: {folderPath}/{weaponName}_Data.asset\n" +
                $"- Collider and grip points configured",
                MessageType.None);

            EditorGUILayout.Space(20);

            // Validation
            bool canGenerate = selectedModel != null && !string.IsNullOrEmpty(weaponName);

            GUI.enabled = canGenerate;
            GUI.backgroundColor = canGenerate ? new Color(0.4f, 0.8f, 0.4f) : Color.gray;
            if (GUILayout.Button("Generate Weapon", GUILayout.Height(40)))
            {
                GenerateWeapon();
            }
            GUI.backgroundColor = Color.white;
            GUI.enabled = true;

            if (!canGenerate)
            {
                EditorGUILayout.HelpBox("Model and name required.", MessageType.Error);
            }
        }

        private string GetOutputFolder()
        {
            string baseFolder = "Assets/Game/Weapons";
            string subfolder = weaponClass switch
            {
                WeaponClass.Melee_OneHanded => "Melee/OneHanded",
                WeaponClass.Melee_TwoHanded => "Melee/TwoHanded",
                WeaponClass.Ranged_Pistol => "Ranged/Pistol",
                WeaponClass.Ranged_Rifle => "Ranged/Rifle",
                WeaponClass.Ranged_Thrown => "Ranged/Thrown",
                WeaponClass.Shield => "Shields",
                _ => "Other"
            };
            return $"{baseFolder}/{subfolder}";
        }

        private void GenerateWeapon()
        {
            string dir = GetOutputFolder();
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // Create prefab
            string prefabPath = $"{dir}/{weaponName}.prefab";
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(selectedModel);
            instance.name = weaponName;

            // Add collider if missing
            if (instance.GetComponentInChildren<Collider>() == null)
            {
                var renderer = instance.GetComponentInChildren<Renderer>();
                if (renderer != null)
                {
                    var boxCollider = instance.AddComponent<BoxCollider>();
                    boxCollider.center = renderer.bounds.center - instance.transform.position;
                    boxCollider.size = renderer.bounds.size;
                    boxCollider.isTrigger = true;
                }
            }

            // Create grip point
            var gripPoint = new GameObject("GripPoint");
            gripPoint.transform.SetParent(instance.transform);
            gripPoint.transform.localPosition = gripPosition;
            gripPoint.transform.localEulerAngles = gripRotation;

            if (hasSecondaryGrip)
            {
                var secondaryGrip = new GameObject("SecondaryGripPoint");
                secondaryGrip.transform.SetParent(instance.transform);
                secondaryGrip.transform.localPosition = secondaryGripPosition;
            }

            // Save prefab
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            DestroyImmediate(instance);

            // Create WeaponData ScriptableObject
            string dataPath = $"{dir}/{weaponName}_Data.asset";
            var weaponData = ScriptableObject.CreateInstance<WeaponData>();
            weaponData.weaponId = weaponName.ToLower().Replace(" ", "_");
            weaponData.weaponName = weaponName;
            weaponData.damage = damage;
            weaponData.range = range;

            // Determine weapon type based on class
            bool isMelee = weaponClass == WeaponClass.Melee_OneHanded ||
                          weaponClass == WeaponClass.Melee_TwoHanded ||
                          weaponClass == WeaponClass.Shield;
            weaponData.type = isMelee ? WeaponType.Melee : WeaponType.Ranged;

            if (!isMelee)
            {
                weaponData.fireRate = fireRate;
                weaponData.clipSize = magazineSize;
            }

            AssetDatabase.CreateAsset(weaponData, dataPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Weapon Builder",
                $"Weapon created!\n\n{prefabPath}",
                "OK");

            EditorGUIUtility.PingObject(prefab);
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

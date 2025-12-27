#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace ToadFoot.Editor.Wizards
{
    /// <summary>
    /// Shared styling utilities for ToadFoot wizards.
    /// </summary>
    public static class WizardStyles
    {
        // Colors
        public static readonly Color HeaderColor = new Color(0.2f, 0.6f, 0.9f);
        public static readonly Color SuccessColor = new Color(0.4f, 0.8f, 0.4f);
        public static readonly Color WarningColor = new Color(0.9f, 0.7f, 0.2f);
        public static readonly Color ErrorColor = new Color(0.9f, 0.3f, 0.3f);
        public static readonly Color StepActiveColor = Color.cyan;
        public static readonly Color StepCompleteColor = Color.green;
        public static readonly Color StepPendingColor = Color.gray;

        // Cached styles
        private static GUIStyle _headerStyle;
        private static GUIStyle _subHeaderStyle;
        private static GUIStyle _stepButtonStyle;
        private static GUIStyle _actionButtonStyle;

        public static GUIStyle HeaderStyle
        {
            get
            {
                if (_headerStyle == null)
                {
                    _headerStyle = new GUIStyle(EditorStyles.boldLabel)
                    {
                        fontSize = 16,
                        alignment = TextAnchor.MiddleLeft,
                        margin = new RectOffset(4, 4, 8, 8)
                    };
                }
                return _headerStyle;
            }
        }

        public static GUIStyle SubHeaderStyle
        {
            get
            {
                if (_subHeaderStyle == null)
                {
                    _subHeaderStyle = new GUIStyle(EditorStyles.boldLabel)
                    {
                        fontSize = 12,
                        margin = new RectOffset(4, 4, 4, 4)
                    };
                }
                return _subHeaderStyle;
            }
        }

        public static GUIStyle StepButtonStyle
        {
            get
            {
                if (_stepButtonStyle == null)
                {
                    _stepButtonStyle = new GUIStyle(GUI.skin.button)
                    {
                        fixedHeight = 25,
                        fontStyle = FontStyle.Bold
                    };
                }
                return _stepButtonStyle;
            }
        }

        public static GUIStyle ActionButtonStyle
        {
            get
            {
                if (_actionButtonStyle == null)
                {
                    _actionButtonStyle = new GUIStyle(GUI.skin.button)
                    {
                        fixedHeight = 40,
                        fontSize = 14,
                        fontStyle = FontStyle.Bold
                    };
                }
                return _actionButtonStyle;
            }
        }

        /// <summary>
        /// Draw a horizontal separator line.
        /// </summary>
        public static void DrawSeparator()
        {
            EditorGUILayout.Space(5);
            var rect = EditorGUILayout.GetControlRect(false, 1);
            EditorGUI.DrawRect(rect, new Color(0.5f, 0.5f, 0.5f, 0.5f));
            EditorGUILayout.Space(5);
        }

        /// <summary>
        /// Draw a section header with optional separator.
        /// </summary>
        public static void DrawSectionHeader(string title, bool withSeparator = true)
        {
            if (withSeparator)
            {
                DrawSeparator();
            }
            EditorGUILayout.LabelField(title, HeaderStyle);
        }

        /// <summary>
        /// Draw step indicator for multi-step wizards.
        /// </summary>
        public static void DrawStepIndicator(string[] stepNames, int currentStep)
        {
            EditorGUILayout.BeginHorizontal();
            for (int i = 0; i < stepNames.Length; i++)
            {
                GUI.backgroundColor = GetStepColor(i, currentStep);
                GUILayout.Button($"{i + 1}. {stepNames[i]}", StepButtonStyle);
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Get the appropriate color for a step based on its state.
        /// </summary>
        public static Color GetStepColor(int stepIndex, int currentStep)
        {
            if (stepIndex == currentStep) return StepActiveColor;
            if (stepIndex < currentStep) return StepCompleteColor;
            return StepPendingColor;
        }

        /// <summary>
        /// Draw a primary action button (e.g., Generate, Create).
        /// </summary>
        public static bool DrawActionButton(string label, bool enabled = true)
        {
            GUI.enabled = enabled;
            GUI.backgroundColor = enabled ? SuccessColor : Color.gray;
            bool clicked = GUILayout.Button(label, ActionButtonStyle);
            GUI.backgroundColor = Color.white;
            GUI.enabled = true;
            return clicked;
        }

        /// <summary>
        /// Draw navigation buttons for multi-step wizards.
        /// </summary>
        public static void DrawNavigation(ref int currentStep, int maxSteps, System.Action onBack = null, System.Action onNext = null)
        {
            EditorGUILayout.BeginHorizontal();

            GUI.enabled = currentStep > 0;
            if (GUILayout.Button("<- Back", GUILayout.Height(30)))
            {
                currentStep--;
                onBack?.Invoke();
            }
            GUI.enabled = true;

            GUILayout.FlexibleSpace();

            GUI.enabled = currentStep < maxSteps - 1;
            if (GUILayout.Button("Next ->", GUILayout.Height(30)))
            {
                currentStep++;
                onNext?.Invoke();
            }
            GUI.enabled = true;

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Draw a centered info box.
        /// </summary>
        public static void DrawInfoBox(string message, MessageType type = MessageType.Info)
        {
            EditorGUILayout.HelpBox(message, type);
        }

        /// <summary>
        /// Begin a boxed section.
        /// </summary>
        public static void BeginBox()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        }

        /// <summary>
        /// End a boxed section.
        /// </summary>
        public static void EndBox()
        {
            EditorGUILayout.EndVertical();
        }
    }
}
#endif

using UnityEditor;
using UnityEngine;

namespace UnityModernize
{
    public class ModernSettingsWindow : EditorWindow
    {
        [MenuItem("Window/Modernize/Settings %#m")]
        public static void Open()
        {
            var w = GetWindow<ModernSettingsWindow>("Modernize");
            w.minSize = new Vector2(360, 360);
        }

        Vector2 _scroll;

        void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUI.BeginChangeCheck();

            DrawHeader("Theme");
            ModernSettings.DarkTheme = EditorGUILayout.Toggle(new GUIContent("Force dark theme",
                "Tries to flip Personal edition into the Pro dark skin via reflection. " +
                "Check the console after enabling — if it warns the flip didn't take, this 2018.4 patch level may not expose the field we need."),
                ModernSettings.DarkTheme);
            ModernSettings.AccentColor = EditorGUILayout.ColorField("Accent color", ModernSettings.AccentColor);
            EditorGUILayout.LabelField("Current skin:", EditorGUIUtility.isProSkin ? "Dark (Pro)" : "Light (Personal)");

            DrawHeader("Hierarchy");
            ModernSettings.HierarchyEnhancements = EditorGUILayout.Toggle("Enhancements enabled", ModernSettings.HierarchyEnhancements);
            using (new EditorGUI.DisabledScope(!ModernSettings.HierarchyEnhancements))
            {
                EditorGUI.indentLevel++;
                ModernSettings.HierarchyComponentIcons = EditorGUILayout.Toggle("Component icons", ModernSettings.HierarchyComponentIcons);
                ModernSettings.HierarchyMaxComponentIcons = EditorGUILayout.IntSlider("Max icons per row", ModernSettings.HierarchyMaxComponentIcons, 1, 12);
                ModernSettings.HierarchyAlternatingRows = EditorGUILayout.Toggle("Alternating rows", ModernSettings.HierarchyAlternatingRows);
                ModernSettings.HierarchyVisibilityToggle = EditorGUILayout.Toggle("Inline visibility toggle", ModernSettings.HierarchyVisibilityToggle);
                EditorGUI.indentLevel--;
            }

            DrawHeader("Project");
            ModernSettings.ProjectEnhancements = EditorGUILayout.Toggle("Enhancements enabled", ModernSettings.ProjectEnhancements);
            using (new EditorGUI.DisabledScope(!ModernSettings.ProjectEnhancements))
            {
                EditorGUI.indentLevel++;
                ModernSettings.ProjectAlternatingRows = EditorGUILayout.Toggle("Alternating rows", ModernSettings.ProjectAlternatingRows);
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("Re-apply all", GUILayout.Height(28)))
            {
                ModernizeBootstrap.ReapplyAll();
            }

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                "Shortcut: Ctrl+Shift+M opens this window.\n" +
                "If something looks wrong after a Unity restart, click Re-apply all.",
                MessageType.Info);

            if (EditorGUI.EndChangeCheck())
            {
                ModernizeBootstrap.ReapplyAll();
            }

            EditorGUILayout.EndScrollView();
        }

        static void DrawHeader(string title)
        {
            EditorGUILayout.Space();
            var s = new GUIStyle(EditorStyles.boldLabel);
            s.fontSize = 13;
            EditorGUILayout.LabelField(title, s);
            var r = EditorGUILayout.GetControlRect(false, 1);
            EditorGUI.DrawRect(r, EditorGUIUtility.isProSkin ? new Color(1, 1, 1, 0.15f) : new Color(0, 0, 0, 0.2f));
        }
    }
}

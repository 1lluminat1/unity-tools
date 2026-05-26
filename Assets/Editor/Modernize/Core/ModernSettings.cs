using UnityEditor;
using UnityEngine;

namespace UnityModernize
{
    public static class ModernSettings
    {
        const string K = "Modernize.";

        public static bool DarkTheme
        {
            get { return EditorPrefs.GetBool(K + "DarkTheme", true); }
            set { EditorPrefs.SetBool(K + "DarkTheme", value); }
        }

        public static bool HierarchyEnhancements
        {
            get { return EditorPrefs.GetBool(K + "Hierarchy", true); }
            set { EditorPrefs.SetBool(K + "Hierarchy", value); }
        }

        public static bool HierarchyComponentIcons
        {
            get { return EditorPrefs.GetBool(K + "HierComponentIcons", true); }
            set { EditorPrefs.SetBool(K + "HierComponentIcons", value); }
        }

        public static bool HierarchyAlternatingRows
        {
            get { return EditorPrefs.GetBool(K + "HierAltRows", true); }
            set { EditorPrefs.SetBool(K + "HierAltRows", value); }
        }

        public static bool HierarchyVisibilityToggle
        {
            get { return EditorPrefs.GetBool(K + "HierVisToggle", true); }
            set { EditorPrefs.SetBool(K + "HierVisToggle", value); }
        }

        public static int HierarchyMaxComponentIcons
        {
            get { return EditorPrefs.GetInt(K + "HierMaxIcons", 6); }
            set { EditorPrefs.SetInt(K + "HierMaxIcons", Mathf.Clamp(value, 0, 12)); }
        }

        public static bool ProjectEnhancements
        {
            get { return EditorPrefs.GetBool(K + "Project", true); }
            set { EditorPrefs.SetBool(K + "Project", value); }
        }

        public static bool ProjectAlternatingRows
        {
            get { return EditorPrefs.GetBool(K + "ProjAltRows", true); }
            set { EditorPrefs.SetBool(K + "ProjAltRows", value); }
        }

        public static Color AccentColor
        {
            get
            {
                Color c;
                ColorUtility.TryParseHtmlString(EditorPrefs.GetString(K + "Accent", "#3B82F6"), out c);
                return c;
            }
            set { EditorPrefs.SetString(K + "Accent", "#" + ColorUtility.ToHtmlStringRGB(value)); }
        }
    }
}

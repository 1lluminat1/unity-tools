using System;
using UnityEditor;
using UnityEngine;

namespace UnityModernize
{
    public static class ProjectEnhancer
    {
        static bool _enabled;
        static bool _loggedError;

        public static void Enable()
        {
            if (_enabled) return;
            _enabled = true;
            EditorApplication.projectWindowItemOnGUI -= OnItemGUI;
            EditorApplication.projectWindowItemOnGUI += OnItemGUI;
        }

        public static void Disable()
        {
            if (!_enabled) return;
            _enabled = false;
            EditorApplication.projectWindowItemOnGUI -= OnItemGUI;
        }

        static void OnItemGUI(string guid, Rect r)
        {
            try
            {
                if (!ModernSettings.ProjectAlternatingRows) return;

                // Heuristic: skip the grid view (taller, square-ish items) and only tint the list view rows.
                if (r.height > 20f) return;

                int row = Mathf.FloorToInt(r.y / Mathf.Max(1f, r.height));
                if ((row & 1) != 0) return;

                var bg = new Rect(0, r.y, r.xMax + 400, r.height);
                var col = EditorGUIUtility.isProSkin ? new Color(1, 1, 1, 0.025f) : new Color(0, 0, 0, 0.035f);
                EditorGUI.DrawRect(bg, col);
            }
            catch (Exception e)
            {
                if (!_loggedError)
                {
                    Debug.LogWarning("[Modernize] ProjectEnhancer error (suppressing further): " + e.Message);
                    _loggedError = true;
                }
            }
        }
    }
}

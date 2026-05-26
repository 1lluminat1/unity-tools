using System;
using UnityEditor;
using UnityEngine;

namespace UnityModernize
{
    public static class HierarchyEnhancer
    {
        static bool _enabled;
        static bool _loggedError;

        public static void Enable()
        {
            if (_enabled) return;
            _enabled = true;
            EditorApplication.hierarchyWindowItemOnGUI -= OnItemGUI;
            EditorApplication.hierarchyWindowItemOnGUI += OnItemGUI;
            EditorApplication.RepaintHierarchyWindow();
        }

        public static void Disable()
        {
            if (!_enabled) return;
            _enabled = false;
            EditorApplication.hierarchyWindowItemOnGUI -= OnItemGUI;
            EditorApplication.RepaintHierarchyWindow();
        }

        static void OnItemGUI(int instanceID, Rect selectionRect)
        {
            try
            {
                var go = EditorUtility.InstanceIDToObject(instanceID) as GameObject;
                if (go == null) return;

                if (ModernSettings.HierarchyAlternatingRows)
                {
                    DrawRowTint(selectionRect);
                }

                if (ModernSettings.HierarchyComponentIcons)
                {
                    DrawComponentIcons(go, selectionRect);
                }

                if (ModernSettings.HierarchyVisibilityToggle)
                {
                    DrawVisibilityToggle(go, selectionRect);
                }
            }
            catch (Exception e)
            {
                if (!_loggedError)
                {
                    Debug.LogWarning("[Modernize] HierarchyEnhancer error (suppressing further): " + e.Message);
                    _loggedError = true;
                }
            }
        }

        static void DrawRowTint(Rect r)
        {
            int row = Mathf.FloorToInt(r.y / Mathf.Max(1f, r.height));
            if ((row & 1) != 0) return;
            var bg = new Rect(0, r.y, r.xMax + 400, r.height);
            var col = EditorGUIUtility.isProSkin ? new Color(1, 1, 1, 0.03f) : new Color(0, 0, 0, 0.04f);
            EditorGUI.DrawRect(bg, col);
        }

        static void DrawComponentIcons(GameObject go, Rect r)
        {
            float x = r.xMax;
            var comps = go.GetComponents<Component>();
            int drawn = 0;
            int max = ModernSettings.HierarchyMaxComponentIcons;

            for (int i = comps.Length - 1; i >= 0 && drawn < max; i--)
            {
                var c = comps[i];
                if (c == null) continue;
                if (c is Transform) continue;

                Texture icon = AssetPreview.GetMiniThumbnail(c);
                if (icon == null)
                {
                    var content = EditorGUIUtility.ObjectContent(null, c.GetType());
                    icon = content != null ? content.image : null;
                }
                if (icon == null) continue;

                x -= 16f;
                var iconRect = new Rect(x, r.y + 1, 14, 14);

                var behaviour = c as Behaviour;
                bool dim = behaviour != null && !behaviour.enabled;
                var prev = GUI.color;
                GUI.color = dim ? new Color(1, 1, 1, 0.4f) : Color.white;
                GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit);
                GUI.color = prev;

                drawn++;
            }
        }

        static void DrawVisibilityToggle(GameObject go, Rect r)
        {
            // Default hierarchy reserves ~16px on the left for the foldout arrow / indent gutter.
            // We park the toggle just left of the icon, in a region the default UI doesn't draw to.
            float toggleX = r.x - 28f;
            if (toggleX < 0f) return;
            var toggleRect = new Rect(toggleX, r.y + 1, 14, 14);

            bool was = go.activeSelf;
            bool now = GUI.Toggle(toggleRect, was, GUIContent.none);
            if (now != was)
            {
                Undo.RecordObject(go, now ? "Enable GameObject" : "Disable GameObject");
                go.SetActive(now);
                EditorUtility.SetDirty(go);
            }
        }
    }
}

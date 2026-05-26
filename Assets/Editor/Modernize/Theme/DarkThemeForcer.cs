using System;
using System.Reflection;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace UnityModernize
{
    public static class DarkThemeForcer
    {
        static bool _attempted;

        public static void Apply()
        {
            if (_attempted) return;
            _attempted = true;

            // Bail early on Pro — dark theme is already on.
            if (EditorGUIUtility.isProSkin) return;

            bool changed = false;

            // Strategy A: set the UserSkin preference + call internal SwitchSkinAndRepaintAllViews.
            // Works on some 2018 builds even on Personal because the license check is loose at this layer.
            try
            {
                EditorPrefs.SetInt("UserSkin", 1);
                var m = typeof(InternalEditorUtility).GetMethod(
                    "SwitchSkinAndRepaintAllViews",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (m != null) m.Invoke(null, null);
            }
            catch (Exception e) { ReflectionUtil.LogWarn("SwitchSkinAndRepaintAllViews", e); }

            if (EditorGUIUtility.isProSkin) { changed = true; }

            // Strategy B: flip the backing field directly.
            // The field name changed across Unity versions; try the known candidates.
            if (!EditorGUIUtility.isProSkin)
            {
                string[] boolFields = { "s_LastPersonalProSkin" };
                foreach (var name in boolFields)
                {
                    if (ReflectionUtil.TrySetStaticField(typeof(EditorGUIUtility), name, true))
                    {
                        Debug.Log("[Modernize] Flipped EditorGUIUtility." + name);
                        changed = true;
                        break;
                    }
                }

                string[] intFields = { "s_SkinIndex", "s_CurrentSkinIdx" };
                foreach (var name in intFields)
                {
                    if (ReflectionUtil.TrySetStaticField(typeof(EditorGUIUtility), name, 1))
                    {
                        Debug.Log("[Modernize] Flipped EditorGUIUtility." + name);
                        changed = true;
                        break;
                    }
                }
            }

            if (changed)
            {
                InternalEditorUtility.RepaintAllViews();
                Debug.Log("[Modernize] Dark theme applied. If some windows still look light, restart Unity.");
            }
            else
            {
                Debug.LogWarning(
                    "[Modernize] Could not force dark theme on this Unity build. " +
                    "EditorGUIUtility.isProSkin remains false. Either the reflection target moved, " +
                    "or the license enforcement is stricter in this patch level. " +
                    "Other modernization features will still work.");
            }
        }

        public static void ResetAttempted()
        {
            _attempted = false;
        }
    }
}

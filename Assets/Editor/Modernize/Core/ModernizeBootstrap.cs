using System;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace UnityModernize
{
    [InitializeOnLoad]
    static class ModernizeBootstrap
    {
        static ModernizeBootstrap()
        {
            EditorApplication.delayCall += Initialize;
        }

        static void Initialize()
        {
            try
            {
                if (ModernSettings.DarkTheme) DarkThemeForcer.Apply();
                if (ModernSettings.HierarchyEnhancements) HierarchyEnhancer.Enable();
                else HierarchyEnhancer.Disable();
                if (ModernSettings.ProjectEnhancements) ProjectEnhancer.Enable();
                else ProjectEnhancer.Disable();
            }
            catch (Exception e)
            {
                Debug.LogError("[Modernize] Bootstrap failed: " + e);
            }
        }

        public static void ReapplyAll()
        {
            HierarchyEnhancer.Disable();
            ProjectEnhancer.Disable();
            Initialize();
            InternalEditorUtility.RepaintAllViews();
        }
    }
}

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace UnityModernize
{
    internal static class ReflectionUtil
    {
        public const BindingFlags AnyInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        public const BindingFlags AnyStatic = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        public const BindingFlags AnyMember = AnyInstance | AnyStatic;

        public static readonly Assembly EditorAssembly = typeof(Editor).Assembly;

        public static Type GetEditorType(string fullName)
        {
            return EditorAssembly.GetType(fullName);
        }

        public static bool TrySetStaticField(Type type, string fieldName, object value)
        {
            if (type == null) return false;
            var f = type.GetField(fieldName, AnyStatic);
            if (f == null) return false;
            try { f.SetValue(null, value); return true; }
            catch (Exception e) { LogWarn(type.Name + ".SetField " + fieldName, e); return false; }
        }

        public static bool TryGetStaticField<T>(Type type, string fieldName, out T value)
        {
            value = default(T);
            if (type == null) return false;
            var f = type.GetField(fieldName, AnyStatic);
            if (f == null) return false;
            try { value = (T)f.GetValue(null); return true; }
            catch (Exception e) { LogWarn(type.Name + ".GetField " + fieldName, e); return false; }
        }

        public static bool TrySetStaticProperty(Type type, string propertyName, object value)
        {
            if (type == null) return false;
            var p = type.GetProperty(propertyName, AnyStatic);
            if (p == null || !p.CanWrite) return false;
            try { p.SetValue(null, value, null); return true; }
            catch (Exception e) { LogWarn(type.Name + ".SetProp " + propertyName, e); return false; }
        }

        public static bool TryInvokeStatic(Type type, string methodName, object[] args, out object result)
        {
            result = null;
            if (type == null) return false;
            var m = type.GetMethod(methodName, AnyStatic);
            if (m == null) return false;
            try { result = m.Invoke(null, args); return true; }
            catch (Exception e) { LogWarn(type.Name + ".Invoke " + methodName, e); return false; }
        }

        public static void LogWarn(string what, Exception e)
        {
            Debug.LogWarning("[Modernize] Reflection " + what + " failed: " + e.GetBaseException().Message);
        }
    }
}

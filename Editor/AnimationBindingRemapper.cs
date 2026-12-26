using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace LLib.Animation
{
    internal static class AnimationBindingRemapper
    {
        public static void Apply(AnimationClip clip, GameObject oldObject, GameObject newObject)
        {
            if (oldObject == null || newObject == null || clip == null)
                return;

            if (oldObject == newObject)
            {
                Debug.LogError(
                    "Old Object and New Object are identical.",
                    clip);
                return;
            }

            string oldPath = GetPath(oldObject.transform);
            string newPath = GetPath(newObject.transform);

            var curveBindings = AnimationUtility.GetCurveBindings(clip);
            var objectBindings =
                AnimationUtility.GetObjectReferenceCurveBindings(clip);

            var allBindings = curveBindings
                .Concat(objectBindings)
                .ToArray();

            var targetBindings = allBindings
                .Where(binding =>
                    IsSameOrChildPath(binding.path, oldPath))
                .ToArray();

            if (targetBindings.Length == 0)
            {
                Debug.LogWarning(
                    "No matching animation bindings found.",
                    clip);
                return;
            }

            var conflicts = new List<string>();

            // 1. 변경 후 경로와 프로퍼티 충돌 검사
            foreach (var binding in targetBindings)
            {
                var newBinding = binding;
                newBinding.path = ReplacePath(
                    binding.path, oldPath, newPath);

                bool exists = allBindings.Any(existing =>
                    existing.path == newBinding.path &&
                    existing.type == newBinding.type &&
                    existing.propertyName == newBinding.propertyName &&
                    existing.isPPtrCurve == newBinding.isPPtrCurve);

                if (exists)
                {
                    conflicts.Add(
                        $"{binding.path} -> {newBinding.path} " +
                        $"({binding.type.Name}.{binding.propertyName})");
                }
            }

            // 2. 충돌이 하나라도 있으면 전체 작업 취소
            if (conflicts.Count > 0)
            {
                Debug.LogError(
                    $"Animation Binding Remap cancelled. " +
                    $"{conflicts.Count} conflict(s) found:\n" +
                    string.Join("\n", conflicts),
                    clip);

                return;
            }

            // 3. 충돌이 없을 때만 실제 변경
            Undo.RecordObject(clip, "Remap Animation Bindings");

            foreach (var binding in targetBindings)
            {
                var newBinding = binding;
                newBinding.path = ReplacePath(
                    binding.path, oldPath, newPath);

                if (binding.isPPtrCurve)
                {
                    var keys = AnimationUtility.GetObjectReferenceCurve(
                        clip, binding);

                    AnimationUtility.SetObjectReferenceCurve(
                        clip, binding, null);

                    AnimationUtility.SetObjectReferenceCurve(
                        clip, newBinding, keys);
                }
                else
                {
                    var curve = AnimationUtility.GetEditorCurve(
                        clip, binding);

                    AnimationUtility.SetEditorCurve(
                        clip, binding, null);

                    AnimationUtility.SetEditorCurve(
                        clip, newBinding, curve);
                }
            }

            EditorUtility.SetDirty(clip);
            AssetDatabase.SaveAssets();

            Debug.Log(
                $"Successfully remapped {targetBindings.Length} " +
                "animation bindings.",
                clip);
        }

        private static string GetPath(Transform target)
        {
            return AnimationUtility.CalculateTransformPath(target, target.root);
        }

        private static bool IsSameOrChildPath(string path, string rootPath)
        {
            if (string.IsNullOrEmpty(rootPath))
                return true;

            return path == rootPath || path.StartsWith(rootPath + "/");
        }

        private static string ReplacePath(string path, string oldPath, string newPath)
        {
            string childPath = path.Substring(oldPath.Length).TrimStart('/');

            if (string.IsNullOrEmpty(childPath))
            {
                return newPath;
            }

            if (string.IsNullOrEmpty(newPath))
            {
                return childPath;
            }

            return newPath + "/" + childPath;
        }
    }
}
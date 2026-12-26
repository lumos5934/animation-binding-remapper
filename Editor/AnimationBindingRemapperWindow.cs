using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace LLib.Animation
{
    public class AnimationBindingRemapperWindow : EditorWindow
    {
        private const string LayoutPath = "Packages/com.llib.animationbindingremapper/Editor/AnimationBindingRemapperWindow.uxml";

        [SerializeField] private AnimationClip clip;
        [SerializeField] private GameObject oldObject;
        [SerializeField] private GameObject newObject;

        private ObjectField clipField;
        private ObjectField oldObjectField;
        private ObjectField newObjectField;
        private Button applyButton;

        [MenuItem("Tools/Animation Binding Remapper")]
        private static void Open()
        {
            GetWindow<AnimationBindingRemapperWindow>("Animation Binding Remapper");
        }

        private void OnEnable()
        {
            Selection.selectionChanged += OnSelectionChanged;
            UpdateSelectedClip();
        }

        private void OnDisable()
        {
            Selection.selectionChanged -= OnSelectionChanged;
        }

        public void CreateGUI()
        {
            var layout = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(LayoutPath);
            if (layout == null)
            {
                rootVisualElement.Add(new Label("Animation Binding Remapper layout could not be loaded."));
                return;
            }

            rootVisualElement.Clear();
            layout.CloneTree(rootVisualElement);

            clipField = rootVisualElement.Q<ObjectField>("InputField_AnimationClip");
            oldObjectField = rootVisualElement.Q<ObjectField>("InputField_OldObject");
            newObjectField = rootVisualElement.Q<ObjectField>("InputField_NewObject");
            applyButton = rootVisualElement.Q<Button>("Apply");

            clipField.objectType = typeof(AnimationClip);
            clipField.allowSceneObjects = false;
            clipField.SetEnabled(false);
            oldObjectField.objectType = typeof(GameObject);
            newObjectField.objectType = typeof(GameObject);
            oldObjectField.allowSceneObjects = true;
            newObjectField.allowSceneObjects = true;

            clipField.SetValueWithoutNotify(clip);
            oldObjectField.SetValueWithoutNotify(oldObject);
            newObjectField.SetValueWithoutNotify(newObject);

            oldObjectField.RegisterValueChangedCallback(evt =>
            {
                oldObject = evt.newValue as GameObject;
                RefreshApplyButton();
            });
            newObjectField.RegisterValueChangedCallback(evt =>
            {
                newObject = evt.newValue as GameObject;
                RefreshApplyButton();
            });

            rootVisualElement.Q<Button>("ClearOld").clicked += () => oldObjectField.value = null;
            rootVisualElement.Q<Button>("ClearNew").clicked += () => newObjectField.value = null;
            applyButton.clicked += () => AnimationBindingRemapper.Apply(clip, oldObject, newObject);
            RefreshApplyButton();
        }

        private void OnSelectionChanged()
        {
            UpdateSelectedClip();
            clipField?.SetValueWithoutNotify(clip);
            RefreshApplyButton();
        }

        private void UpdateSelectedClip()
        {
            if (Selection.activeObject is AnimationClip selectedClip)
                clip = selectedClip;
        }

        private void RefreshApplyButton()
        {
            applyButton?.SetEnabled(clip != null && oldObject != null && newObject != null);
        }
    }
}
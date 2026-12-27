using Strawhenge.Common.Unity.Editor.Helpers;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Interactions.Unity.Editor
{
    public class CreateSleepLayerWizard : ScriptableWizard
    {
        const string Name = "Sleep Animator Layer";
        const string Create = "Create";
        const string Update = "Update";

        [MenuItem("Strawhenge/Interactions/" + Name)]
        public static void ShowEditorWindow()
        {
            DisplayWizard<CreateSleepLayerWizard>(Name, Create);
        }

        [SerializeField] AnimatorController _animatorController;

        void OnEnable()
        {
            _animatorController = LastUsed.AnimatorController;
        }

        void OnWizardUpdate()
        {
            isValid = _animatorController != null;

            if (_animatorController == null)
            {
                createButtonName = Create;
                helpString = string.Empty;
                return;
            }

            LastUsed.AnimatorController = _animatorController;

            var exists = CreateSleepLayer.Exists(_animatorController);

            createButtonName = exists ? Update : Create;
            helpString = exists
                ? "Sleep layer already exists. Update adds anything it is missing."
                : string.Empty;
        }

        void OnWizardCreate()
        {
            CreateSleepLayer.CreateOrUpdate(_animatorController);
        }
    }
}

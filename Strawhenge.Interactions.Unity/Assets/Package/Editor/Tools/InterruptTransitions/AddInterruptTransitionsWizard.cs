using Strawhenge.Common.Unity.Editor.Helpers;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Interactions.Unity.Editor
{
    public class AddInterruptTransitionsWizard : ScriptableWizard
    {
        const string Name = "Add Interrupt Transitions";

        [MenuItem("Strawhenge/Interactions/" + Name)]
        public static void ShowEditorWindow()
        {
            DisplayWizard<AddInterruptTransitionsWizard>(Name, "Add");
        }

        [SerializeField] AnimatorController _animatorController;

        void OnEnable()
        {
            _animatorController = LastUsed.AnimatorController;
        }

        void OnWizardUpdate()
        {
            isValid = _animatorController != null;

            if (_animatorController != null)
                LastUsed.AnimatorController = _animatorController;
        }

        void OnWizardCreate()
        {
            AddInterruptTransitions.Add(_animatorController);
        }
    }
}

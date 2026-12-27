using Strawhenge.Common.Unity.Editor.Helpers;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Interactions.Unity.Editor
{
    public class CreateEmotesLayerWizard : ScriptableWizard
    {
        const string Name = "Emotes Animator Layer";
        const string Create = "Create";
        const string Update = "Update";

        [MenuItem("Strawhenge/Interactions/" + Name)]
        public static void ShowEditorWindow()
        {
            DisplayWizard<CreateEmotesLayerWizard>(Name, Create);
        }

        [SerializeField] AnimatorController _animatorController;

        // There can be several emotes layers, so whether to create or update can't be worked out from the controller.
        [SerializeField] LayerAction _action;

        [SerializeField, Tooltip("Only used when creating a layer.")]
        string _layerName;

        [SerializeField, Tooltip("Only used when creating a layer. Optional.")]
        AvatarMask _avatarMask;

        void OnEnable()
        {
            _animatorController = LastUsed.AnimatorController;
        }

        void OnWizardUpdate()
        {
            createButtonName = _action == LayerAction.UpdateExisting ? Update : Create;
            helpString = string.Empty;
            errorString = string.Empty;
            isValid = false;

            if (_animatorController == null)
                return;

            LastUsed.AnimatorController = _animatorController;

            if (_action == LayerAction.UpdateExisting)
                ValidateUpdate();
            else
                ValidateCreate();
        }

        void ValidateCreate()
        {
            if (string.IsNullOrWhiteSpace(_layerName))
                return;

            if (_animatorController.layers.Any(layer => layer.name == _layerName))
            {
                errorString = $"Layer '{_layerName}' already exists.";
                return;
            }

            isValid = true;
        }

        void ValidateUpdate()
        {
            var layerNames = CreateEmotesLayer.GetExistingNames(_animatorController);

            if (!layerNames.Any())
            {
                errorString = "No emotes layers found.";
                return;
            }

            helpString = $"Update adds anything missing from: {string.Join(", ", layerNames)}.";
            isValid = true;
        }

        void OnWizardCreate()
        {
            if (_action == LayerAction.UpdateExisting)
                CreateEmotesLayer.UpdateExisting(_animatorController);
            else
                CreateEmotesLayer.Create(_animatorController, _layerName, _avatarMask);
        }

        enum LayerAction
        {
            CreateNew,
            UpdateExisting
        }
    }
}

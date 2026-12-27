using Strawhenge.Interactions.Unity.Emotes;
using UnityEditor;
using UnityEngine;

namespace Strawhenge.Interactions.Unity.Editor
{
    public class CreateEmotesLayerWizard : LayerWizard<EmotesStateMachine>
    {
        const string Name = "Emotes Animator Layer";

        static readonly string[] Actions = { "Create New Layer", "Update Existing Layer" };

        [MenuItem("Strawhenge/Interactions/" + Name)]
        public static void ShowEditorWindow()
        {
            DisplayWizard<CreateEmotesLayerWizard>(Name, CreateButton);
        }

        int _selectedActionIndex;
        string _layerName;
        AvatarMask _avatarMask;

        internal override LayerSetup<EmotesStateMachine> Setup => CreateEmotesLayer.Setup;

        protected override string NewLayerName => _layerName;

        protected override AvatarMask NewLayerAvatarMask => _avatarMask;

        // There can be several emotes layers, so another can be created when some already exist.
        protected override bool DrawIsUpdating(bool hasExistingLayers)
        {
            _selectedActionIndex = EditorGUILayout.Popup(
                label: "Action",
                selectedIndex: _selectedActionIndex,
                displayedOptions: Actions);

            return _selectedActionIndex == 1;
        }

        protected override void DrawNewLayerFields()
        {
            _layerName = EditorGUILayout.TextField(
                label: "Layer Name",
                text: _layerName);

            _avatarMask = EditorGUILayout.ObjectField(
                label: "Avatar Mask (optional)",
                obj: _avatarMask,
                objType: typeof(AvatarMask),
                allowSceneObjects: false) as AvatarMask;
        }
    }
}

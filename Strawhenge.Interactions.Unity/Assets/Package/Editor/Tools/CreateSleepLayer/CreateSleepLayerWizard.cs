using Strawhenge.Interactions.Unity.Sleep;
using UnityEditor;

namespace Strawhenge.Interactions.Unity.Editor
{
    public class CreateSleepLayerWizard : LayerWizard<SleepStateMachine>
    {
        const string Name = "Sleep Animator Layer";

        [MenuItem("Strawhenge/Interactions/" + Name)]
        public static void ShowEditorWindow()
        {
            DisplayWizard<CreateSleepLayerWizard>(Name, CreateButton);
        }

        internal override LayerSetup<SleepStateMachine> Setup => CreateSleepLayer.Setup;

        protected override string NewLayerName => CreateSleepLayer.LayerName;

        // Only one is needed, so an existing one is updated.
        protected override bool DrawIsUpdating(bool hasExistingLayers) => hasExistingLayers;
    }
}

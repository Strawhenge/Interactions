using Strawhenge.Interactions.Unity.Sit;
using UnityEditor;

namespace Strawhenge.Interactions.Unity.Editor
{
    public class CreateSitLayerWizard : LayerWizard<SitStateMachine>
    {
        const string Name = "Sit Animator Layer";

        [MenuItem("Strawhenge/Interactions/" + Name)]
        public static void ShowEditorWindow()
        {
            DisplayWizard<CreateSitLayerWizard>(Name, CreateButton);
        }

        internal override LayerSetup<SitStateMachine> Setup => CreateSitLayer.Setup;

        protected override string NewLayerName => CreateSitLayer.LayerName;

        // Only one is needed, so an existing one is updated.
        protected override bool DrawIsUpdating(bool hasExistingLayers) => hasExistingLayers;
    }
}

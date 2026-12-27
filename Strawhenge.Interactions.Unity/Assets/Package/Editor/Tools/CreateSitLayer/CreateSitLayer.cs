using Strawhenge.Common.Unity.Editor.Helpers;
using Strawhenge.Interactions.Unity.Sit;
using System.Linq;
using UnityEditor.Animations;
using AnimatorParameters = Strawhenge.Interactions.Unity.Sit.AnimatorParameters;

namespace Strawhenge.Interactions.Unity.Editor
{
    static class CreateSitLayer
    {
        const string LayerName = "Sit";

        static readonly LayerSetup<SitStateMachine> Setup = new(
            stateMachineName: "Sit",
            AnimatorParameters.Interrupt,
            AnimatorParameterDefinition.Trigger(AnimatorParameters.Sit),
            AnimatorParameterDefinition.Int(AnimatorParameters.SitTypeId),
            AnimatorParameterDefinition.Trigger(AnimatorParameters.Stand));

        public static bool Exists(AnimatorController animatorController) =>
            Setup.FindLayers(animatorController).Any();

        public static void CreateOrUpdate(AnimatorController animatorController)
        {
            if (Exists(animatorController))
                Setup.Update(animatorController);
            else
                Setup.Create(animatorController, LayerName);
        }
    }
}

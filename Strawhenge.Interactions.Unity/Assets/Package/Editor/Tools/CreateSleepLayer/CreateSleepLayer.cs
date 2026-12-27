using Strawhenge.Common.Unity.Editor.Helpers;
using Strawhenge.Interactions.Unity.Sleep;
using System.Linq;
using UnityEditor.Animations;
using AnimatorParameters = Strawhenge.Interactions.Unity.Sleep.AnimatorParameters;

namespace Strawhenge.Interactions.Unity.Editor
{
    static class CreateSleepLayer
    {
        const string LayerName = "Sleep";

        static readonly LayerSetup<SleepStateMachine> Setup = new(
            stateMachineName: "Sleep",
            AnimatorParameters.Interrupt,
            AnimatorParameterDefinition.Trigger(AnimatorParameters.Sleep),
            AnimatorParameterDefinition.Int(AnimatorParameters.SleepTypeId),
            AnimatorParameterDefinition.Trigger(AnimatorParameters.WakeUp));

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

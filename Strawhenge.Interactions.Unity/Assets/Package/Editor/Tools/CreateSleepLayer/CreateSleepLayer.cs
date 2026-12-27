using Strawhenge.Common.Unity.Editor.Helpers;
using Strawhenge.Interactions.Unity.Sleep;
using AnimatorParameters = Strawhenge.Interactions.Unity.Sleep.AnimatorParameters;

namespace Strawhenge.Interactions.Unity.Editor
{
    static class CreateSleepLayer
    {
        public const string LayerName = "Sleep";

        public static LayerSetup<SleepStateMachine> Setup { get; } = new(
            stateMachineName: "Sleep",
            AnimatorParameters.Interrupt,
            AnimatorParameterDefinition.Trigger(AnimatorParameters.Sleep),
            AnimatorParameterDefinition.Int(AnimatorParameters.SleepTypeId),
            AnimatorParameterDefinition.Trigger(AnimatorParameters.WakeUp));
    }
}

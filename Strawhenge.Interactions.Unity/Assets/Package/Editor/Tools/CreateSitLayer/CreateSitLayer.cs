using Strawhenge.Common.Unity.Editor.Helpers;
using Strawhenge.Interactions.Unity.Sit;
using AnimatorParameters = Strawhenge.Interactions.Unity.Sit.AnimatorParameters;

namespace Strawhenge.Interactions.Unity.Editor
{
    static class CreateSitLayer
    {
        public const string LayerName = "Sit";

        public static LayerSetup<SitStateMachine> Setup { get; } = new(
            stateMachineName: "Sit",
            AnimatorParameters.Interrupt,
            AnimatorParameterDefinition.Trigger(AnimatorParameters.Sit),
            AnimatorParameterDefinition.Int(AnimatorParameters.SitTypeId),
            AnimatorParameterDefinition.Trigger(AnimatorParameters.Stand));
    }
}

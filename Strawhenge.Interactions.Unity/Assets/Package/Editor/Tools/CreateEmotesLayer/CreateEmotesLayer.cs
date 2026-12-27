using Strawhenge.Common.Unity.Editor.Helpers;
using Strawhenge.Interactions.Unity.Emotes;

namespace Strawhenge.Interactions.Unity.Editor
{
    static class CreateEmotesLayer
    {
        public static LayerSetup<EmotesStateMachine> Setup { get; } = new(
            stateMachineName: "Emotes",
            AnimatorParameters.Interrupt,
            AnimatorParameterDefinition.Trigger(AnimatorParameters.BeginEmote),
            AnimatorParameterDefinition.Trigger(AnimatorParameters.EndEmote),
            AnimatorParameterDefinition.Int(AnimatorParameters.EmoteId));
    }
}

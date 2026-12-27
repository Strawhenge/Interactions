using Strawhenge.Common.Unity.Editor.Helpers;
using Strawhenge.Interactions.Unity.Emotes;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Interactions.Unity.Editor
{
    static class CreateEmotesLayer
    {
        static readonly LayerSetup<EmotesStateMachine> Setup = new(
            stateMachineName: "Emotes",
            AnimatorParameters.Interrupt,
            AnimatorParameterDefinition.Trigger(AnimatorParameters.BeginEmote),
            AnimatorParameterDefinition.Trigger(AnimatorParameters.EndEmote),
            AnimatorParameterDefinition.Int(AnimatorParameters.EmoteId));

        public static IReadOnlyList<string> GetExistingNames(AnimatorController animatorController) =>
            Setup.FindLayers(animatorController)
                .Select(layer => layer.name)
                .ToArray();

        public static void Create(
            AnimatorController animatorController,
            string layerName,
            AvatarMask avatarMask = null)
        {
            Setup.Create(animatorController, layerName, avatarMask);
        }

        public static void UpdateExisting(AnimatorController animatorController)
        {
            Setup.Update(animatorController);
        }
    }
}

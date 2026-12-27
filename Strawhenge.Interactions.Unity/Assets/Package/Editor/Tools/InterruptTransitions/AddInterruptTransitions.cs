using Strawhenge.Common.Unity.Animation;
using Strawhenge.Common.Unity.Editor.Helpers;
using Strawhenge.Interactions.Unity.Emotes;
using Strawhenge.Interactions.Unity.Sit;
using Strawhenge.Interactions.Unity.Sleep;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Interactions.Unity.Editor
{
    static class AddInterruptTransitions
    {
        public static void Add(AnimatorController animatorController)
        {
            AddToLayers<SitStateMachine>(animatorController, Sit.AnimatorParameters.Interrupt);
            AddToLayers<SleepStateMachine>(animatorController, Sleep.AnimatorParameters.Interrupt);
            AddToLayers<EmotesStateMachine>(animatorController, Emotes.AnimatorParameters.Interrupt);

            EditorUtility.SetDirty(animatorController);
            AssetDatabase.SaveAssets();
        }

        static void AddToLayers<TStateMachine>(AnimatorController animatorController, AnimatorParameter interrupt)
            where TStateMachine : StateMachineBehaviour
        {
            foreach (var layer in animatorController.GetLayersContaining<TStateMachine>())
            {
                var message = InterruptTransition.EnsureExists(animatorController, layer, interrupt)
                    ? $"Added interrupt transition to layer '{layer.name}'."
                    : $"Layer '{layer.name}' already has an interrupt transition.";

                Debug.Log(message, animatorController);
            }
        }
    }
}

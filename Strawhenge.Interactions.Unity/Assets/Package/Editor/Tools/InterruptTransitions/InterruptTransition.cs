using Strawhenge.Common.Unity.Animation;
using Strawhenge.Common.Unity.Editor.Helpers;
using System.Linq;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Interactions.Unity.Editor
{
    static class InterruptTransition
    {
        /// <summary>
        /// Adds a transition from Any State to the layer's default state, and its trigger, unless already there.
        /// </summary>
        /// <returns>True if the transition was added.</returns>
        public static bool EnsureExists(
            AnimatorController animatorController,
            AnimatorControllerLayer layer,
            AnimatorParameter interrupt)
        {
            animatorController.EnsureParametersExist(
                (interrupt, AnimatorControllerParameterType.Trigger));

            var stateMachine = layer.stateMachine;

            var alreadyExists = stateMachine.anyStateTransitions.Any(transition =>
                transition.destinationState == stateMachine.defaultState &&
                transition.conditions.Any(condition => condition.parameter == interrupt.Name));

            if (alreadyExists)
                return false;

            var interruptTransition = stateMachine.AddAnyStateTransition(stateMachine.defaultState);
            interruptTransition.hasExitTime = false;
            interruptTransition.duration = 0;
            interruptTransition.AddCondition(AnimatorConditionMode.If, 0, interrupt.Name);

            // So the trigger is always used up. Left set, it would interrupt the next animation as it begins.
            interruptTransition.canTransitionToSelf = true;

            return true;
        }
    }
}

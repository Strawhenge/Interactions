using Strawhenge.Common.Unity.Animation;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Animations;

namespace Strawhenge.Interactions.Unity.Editor
{
    /// <summary>
    /// The transition from Any State to a layer's default state, used to end an interaction immediately.
    /// </summary>
    static class InterruptTransition
    {
        /// <summary>
        /// Adds the transition, or corrects the existing one. Its duration is left as it is.
        /// </summary>
        /// <returns>Descriptions of the changes made.</returns>
        public static IEnumerable<string> EnsureCorrect(AnimatorStateMachine root, AnimatorParameter interrupt)
        {
            var transition = root.anyStateTransitions.FirstOrDefault(x =>
                x.destinationState == root.defaultState &&
                x.conditions.Any(condition => condition.parameter == interrupt.Name));

            if (transition == null)
            {
                transition = root.AddAnyStateTransition(root.defaultState);
                transition.AddCondition(AnimatorConditionMode.If, 0, interrupt.Name);
                transition.duration = 0;
                Correct(transition);

                return new[] { "added interrupt transition" };
            }

            return Correct(transition)
                ? new[] { "corrected interrupt transition" }
                : Enumerable.Empty<string>();
        }

        static bool Correct(AnimatorStateTransition transition)
        {
            if (!transition.hasExitTime && transition.canTransitionToSelf)
                return false;

            transition.hasExitTime = false;

            // So the trigger is always used up. Left set, it would interrupt the next animation as it begins.
            transition.canTransitionToSelf = true;

            return true;
        }
    }
}

using Strawhenge.Common.Unity.Animation;
using UnityEngine;

namespace Strawhenge.Interactions.Unity
{
    static class AnimatorInterrupt
    {
        /// <returns>False if the animator controller has no such parameter.</returns>
        public static bool TrySet(Animator animator, AnimatorParameter interrupt)
        {
            foreach (var parameter in animator.parameters)
            {
                if (parameter.nameHash != interrupt.Id)
                    continue;

                animator.SetTrigger(interrupt.Id);
                return true;
            }

            return false;
        }
    }
}

using UnityEngine;

namespace Strawhenge.Interactions.Unity
{
    static class AnimatorDefaultState
    {
        public const string Name = "Default";

        /// <returns>False if the layer has no state with the default name.</returns>
        public static bool TryPlay(Animator animator, int layerIndex)
        {
            var stateId = Animator.StringToHash($"{animator.GetLayerName(layerIndex)}.{Name}");

            if (!animator.HasState(layerIndex, stateId))
                return false;

            animator.Play(stateId, layerIndex, 0);
            return true;
        }
    }
}

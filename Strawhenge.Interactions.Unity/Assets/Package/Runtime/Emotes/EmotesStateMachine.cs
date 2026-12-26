using Strawhenge.Common.Unity.Animation;
using System;
using UnityEngine;

namespace Strawhenge.Interactions.Unity.Emotes
{
    public class EmotesStateMachine : StateMachineBehaviour, IHasDestroyedEvent
    {
        public event Action Destroyed;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            OnEntered(layerIndex);

            base.OnStateEnter(animator, stateInfo, layerIndex);
        }

        public override void OnStateMachineExit(Animator animator, int stateMachinePathHash) => OnEmoteEnded();

        internal Action<int> OnEntered = _ => { };

        internal Action OnEmoteEnded = () => { };

        void OnDestroy() => Destroyed?.Invoke();
    }
}
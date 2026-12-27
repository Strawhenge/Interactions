using Strawhenge.Common.Unity.Animation;
using Strawhenge.Common.Unity.Extensions;
using System;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Interactions.Unity.Emotes
{
    class EmoteAnimationHandler
    {
        readonly Animator _animator;
        readonly ILogger _logger;
        readonly StateMachineEvents<EmotesStateMachine> _stateMachineEvents;

        // Set once the animation begins. Until then, any end event is from an earlier one that was ended immediately.
        bool _hasEntered;

        public EmoteAnimationHandler(Animator animator, ILogger logger)
        {
            _animator = animator;
            _logger = logger;

            _stateMachineEvents = _animator.AddEvents<EmotesStateMachine>(
                stateMachine =>
                {
                    stateMachine.OnEntered = OnEntered;
                    stateMachine.OnEmoteEnded = OnEmoteEnded;
                    stateMachine.Destroyed += OnAnimationEnded;
                },
                stateMachine => stateMachine.Destroyed -= OnAnimationEnded);
        }

        public event Action AnimationEnded;

        public void Perform(int emoteId, bool useRootMotion)
        {
            if (!_animator.isActiveAndEnabled)
            {
                _logger.LogWarning("Animator is not active.");
                AnimationEnded?.Invoke();
                return;
            }

            _stateMachineEvents.PrepareIfRequired();
            _hasEntered = false;

            _animator.SetInteger(AnimatorParameters.EmoteId, emoteId);
            _animator.SetTrigger(AnimatorParameters.BeginEmote);
            _animator.applyRootMotion = useRootMotion;
        }

        public void End()
        {
            _stateMachineEvents.PrepareIfRequired();
            _animator.SetTrigger(AnimatorParameters.EndEmote);
        }

        /// <summary>
        /// Returns to the default animation. Does not raise <see cref="AnimationEnded"/>.
        /// </summary>
        public void EndImmediately()
        {
            var hasEntered = _hasEntered;
            ResetAnimator();

            // If the animation hasn't begun, resetting the triggers is enough to stop it.
            if (hasEntered &&
                _animator != null &&
                _animator.isActiveAndEnabled &&
                !AnimatorInterrupt.TrySet(_animator, AnimatorParameters.Interrupt))
            {
                _logger.LogWarning($"'{AnimatorParameters.Interrupt.Name}' parameter not found. Ending with animation.");
                _animator.SetTrigger(AnimatorParameters.EndEmote);
            }
        }

        void OnEntered() => _hasEntered = true;

        void OnEmoteEnded()
        {
            if (_hasEntered)
                OnAnimationEnded();
        }

        void OnAnimationEnded()
        {
            ResetAnimator();
            AnimationEnded?.Invoke();
        }

        void ResetAnimator()
        {
            _hasEntered = false;

            if (_animator == null)
                return;

            _animator.applyRootMotion = false;
            _animator.ResetTrigger(AnimatorParameters.BeginEmote);
            _animator.ResetTrigger(AnimatorParameters.EndEmote);
        }
    }
}
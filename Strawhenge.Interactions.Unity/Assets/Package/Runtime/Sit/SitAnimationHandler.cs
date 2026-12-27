using Strawhenge.Common.Unity.Animation;
using System;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Interactions.Unity.Sit
{
    class SitAnimationHandler
    {
        readonly Animator _animator;
        readonly StateMachineEvents<SitStateMachine> _stateMachineEvents;
        readonly ILogger _logger;

        // Set once the animation begins. Until then, any end event is from an earlier one that was ended immediately.
        bool _hasEntered;

        public event Action Sitting;

        public event Action Standing;

        public SitAnimationHandler(Animator animator, ILogger logger)
        {
            _animator = animator;

            _stateMachineEvents = animator.AddEvents<SitStateMachine>(
                subscribe: stateMachine =>
                {
                    stateMachine.OnEntered = OnEntered;
                    stateMachine.OnSitting = OnSitting;
                    stateMachine.OnStanding = OnStanding;
                    stateMachine.Destroyed += OnStateMachineDestroyed;
                },
                unsubscribe: stateMachine => stateMachine.Destroyed -= OnStateMachineDestroyed);

            _logger = logger;
        }

        public void Sit(SitTypeScriptableObject sitType)
        {
            if (!_animator.isActiveAndEnabled)
            {
                _logger.LogWarning("Animator is not active.");
                Standing?.Invoke();
                return;
            }

            _stateMachineEvents.PrepareIfRequired();
            _hasEntered = false;

            _animator.ResetTrigger(AnimatorParameters.Stand.Id);
            _animator.ResetTrigger(AnimatorParameters.Sit.Id);

            _animator.SetInteger(AnimatorParameters.SitTypeId.Id, sitType.Id);
            _animator.SetTrigger(AnimatorParameters.Sit.Id);
        }

        public void Stand()
        {
            _stateMachineEvents.PrepareIfRequired();

            _animator.ResetTrigger(AnimatorParameters.Stand.Id);
            _animator.SetTrigger(AnimatorParameters.Stand.Id);
        }

        /// <summary>
        /// Returns to the default animation. Does not raise <see cref="Standing"/>.
        /// </summary>
        public void EndImmediately()
        {
            if (_animator != null && _animator.isActiveAndEnabled)
            {
                _animator.ResetTrigger(AnimatorParameters.Sit.Id);
                _animator.ResetTrigger(AnimatorParameters.Stand.Id);

                // If the animation hasn't begun, resetting the triggers is enough to stop it.
                if (_hasEntered && !AnimatorInterrupt.TrySet(_animator, AnimatorParameters.Interrupt))
                {
                    _logger.LogWarning($"'{AnimatorParameters.Interrupt.Name}' parameter not found. Ending with animation.");
                    _animator.SetTrigger(AnimatorParameters.Stand.Id);
                }
            }

            _hasEntered = false;
        }

        void OnEntered() => _hasEntered = true;

        void OnStanding()
        {
            if (!_hasEntered)
                return;

            _hasEntered = false;
            Standing?.Invoke();
        }

        void OnSitting() => Sitting?.Invoke();

        void OnStateMachineDestroyed()
        {
            _logger.LogInformation($"'{nameof(SitStateMachine)}' destroyed.");

            _hasEntered = false;
            Standing?.Invoke();
        }
    }
}
using Strawhenge.Common.Unity.Animation;
using System;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Interactions.Unity.Sleep
{
    class SleepAnimationHandler
    {
        readonly Animator _animator;
        readonly StateMachineEvents<SleepStateMachine> _stateMachineEvents;
        readonly ILogger _logger;

        // Set once the animation begins. Until then, any end event is from an earlier one that was ended immediately.
        bool _hasEntered;

        public SleepAnimationHandler(Animator animator, ILogger logger)
        {
            _animator = animator;

            _stateMachineEvents = animator.AddEvents<SleepStateMachine>(
                subscribe: stateMachine =>
                {
                    stateMachine.OnEntered = OnEntered;
                    stateMachine.OnSleeping = OnSleeping;
                    stateMachine.OnWokenUp = OnWokenUp;
                    stateMachine.Destroyed += OnStateMachineDestroyed;
                },
                unsubscribe: stateMachine => stateMachine.Destroyed -= OnStateMachineDestroyed);

            _logger = logger;
        }

        public event Action Sleeping;

        public event Action WokenUp;

        public void GoToSleep(SleepTypeScriptableObject sleepType)
        {
            if (!_animator.isActiveAndEnabled)
            {
                _logger.LogWarning("Animator is not active.");
                WokenUp?.Invoke();
                return;
            }

            _stateMachineEvents.PrepareIfRequired();
            _hasEntered = false;

            _animator.SetInteger(AnimatorParameters.SleepTypeId.Id, sleepType.Id);
            _animator.SetTrigger(AnimatorParameters.Sleep.Id);
        }

        public void WakeUp()
        {
            _stateMachineEvents.PrepareIfRequired();

            _animator.SetTrigger(AnimatorParameters.WakeUp.Id);
        }

        /// <summary>
        /// Returns to the default animation. Does not raise <see cref="WokenUp"/>.
        /// </summary>
        public void EndImmediately()
        {
            if (_animator != null && _animator.isActiveAndEnabled)
            {
                _animator.ResetTrigger(AnimatorParameters.Sleep.Id);
                _animator.ResetTrigger(AnimatorParameters.WakeUp.Id);

                // If the animation hasn't begun, resetting the triggers is enough to stop it.
                if (_hasEntered && !AnimatorInterrupt.TrySet(_animator, AnimatorParameters.Interrupt))
                {
                    _logger.LogWarning($"'{AnimatorParameters.Interrupt.Name}' parameter not found. Ending with animation.");
                    _animator.SetTrigger(AnimatorParameters.WakeUp.Id);
                }
            }

            _hasEntered = false;
        }

        void OnEntered() => _hasEntered = true;

        void OnSleeping() => Sleeping?.Invoke();

        void OnWokenUp()
        {
            if (!_hasEntered)
                return;

            _hasEntered = false;
            WokenUp?.Invoke();
        }

        void OnStateMachineDestroyed()
        {
            _logger.LogInformation($"'{nameof(SleepStateMachine)}' destroyed.");

            _hasEntered = false;
            WokenUp?.Invoke();
        }
    }
}
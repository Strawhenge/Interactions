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
        int? _enteredLayer;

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
            _enteredLayer = null;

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

                // If the layer hasn't been entered, resetting the triggers is enough to stop it.
                if (_enteredLayer.HasValue && !AnimatorDefaultState.TryPlay(_animator, _enteredLayer.Value))
                {
                    _logger.LogWarning($"'{AnimatorDefaultState.Name}' state not found. Ending with animation.");
                    _animator.SetTrigger(AnimatorParameters.WakeUp.Id);
                }
            }

            _enteredLayer = null;
        }

        void OnEntered(int layerIndex) => _enteredLayer = layerIndex;

        void OnSleeping() => Sleeping?.Invoke();

        void OnWokenUp()
        {
            if (!_enteredLayer.HasValue)
                return;

            _enteredLayer = null;
            WokenUp?.Invoke();
        }

        void OnStateMachineDestroyed()
        {
            _logger.LogInformation($"'{nameof(SleepStateMachine)}' destroyed.");

            _enteredLayer = null;
            WokenUp?.Invoke();
        }
    }
}
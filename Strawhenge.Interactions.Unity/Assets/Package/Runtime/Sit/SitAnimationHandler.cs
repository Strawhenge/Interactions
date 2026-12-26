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
        int? _enteredLayer;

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
            _enteredLayer = null;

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

                // If the layer hasn't been entered, resetting the triggers is enough to stop it.
                if (_enteredLayer.HasValue && !AnimatorDefaultState.TryPlay(_animator, _enteredLayer.Value))
                {
                    _logger.LogWarning($"'{AnimatorDefaultState.Name}' state not found. Ending with animation.");
                    _animator.SetTrigger(AnimatorParameters.Stand.Id);
                }
            }

            _enteredLayer = null;
        }

        void OnEntered(int layerIndex) => _enteredLayer = layerIndex;

        void OnStanding()
        {
            if (!_enteredLayer.HasValue)
                return;

            _enteredLayer = null;
            Standing?.Invoke();
        }

        void OnSitting() => Sitting?.Invoke();

        void OnStateMachineDestroyed()
        {
            _logger.LogInformation($"'{nameof(SitStateMachine)}' destroyed.");

            _enteredLayer = null;
            Standing?.Invoke();
        }
    }
}
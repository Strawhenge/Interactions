using System;
using UnityEngine;

namespace Strawhenge.Interactions.Unity.PositionPlacement
{
    public class PositionPlacementController
    {
        readonly TransformLerpPosition _transformLerpPosition;
        readonly TransformSlerpTurn _transformSlerpTurn;

        float _timeout;
        float _positionBuffer;
        float _directionBuffer;
        Action _onCompleted;
        float _timePassed;

        public PositionPlacementController(Transform root)
        {
            _transformLerpPosition = new TransformLerpPosition(root);
            _transformSlerpTurn = new TransformSlerpTurn(root);
        }

        public event Action Began;

        public event Action Ended;

        public bool IsInProgress { get; private set; }

        public Vector3 Velocity => _transformLerpPosition.Velocity;

        public void PlaceAt(
            PositionPlacementInstruction placement,
            Action onCompleted = null)
        {
            if (IsInProgress)
                OnCompleted();

            _transformLerpPosition.SetPosition(placement.Position, placement.Args.MoveSpeed);
            _transformSlerpTurn.SetDirection(placement.Direction, placement.Args.TurnSpeed);

            _timePassed = 0;
            _timeout = placement.Args.TimeoutInSeconds;

            _positionBuffer = placement.Args.PositionBuffer;
            _directionBuffer = placement.Args.DirectionBuffer;

            _onCompleted = onCompleted;

            IsInProgress = true;
            Began?.Invoke();
        }

        /// <summary>
        /// Places at the position before returning, rather than moving there.
        /// </summary>
        public void PlaceImmediatelyAt(PositionPlacementInstruction placement)
        {
            Cancel();

            _transformLerpPosition.SetPosition(placement.Position, placement.Args.MoveSpeed);
            _transformSlerpTurn.SetDirection(placement.Direction, placement.Args.TurnSpeed);

            _transformLerpPosition.Complete();
            _transformSlerpTurn.Complete();
        }

        public void Cancel()
        {
            if (!IsInProgress) return;
            OnCompleted();
        }

        /// <summary>
        /// Stops where it is, the same as <see cref="Cancel"/>. The callback is invoked as usual.
        /// </summary>
        public void EndImmediately() => Cancel();

        internal void Update(float timePassedInSeconds)
        {
            if (!IsInProgress) return;

            _timePassed += timePassedInSeconds;

            _transformLerpPosition.Update(timePassedInSeconds);
            _transformSlerpTurn.Update(timePassedInSeconds);

            if (HasTimedOut() || IsComplete())
            {
                _transformLerpPosition.Complete();
                _transformSlerpTurn.Complete();

                OnCompleted();
            }
        }

        void OnCompleted()
        {
            var onCompleted = _onCompleted;
            _onCompleted = null;
            IsInProgress = false;

            Ended?.Invoke();
            onCompleted?.Invoke();
        }

        bool HasTimedOut() => _timePassed >= _timeout;

        bool IsComplete() =>
            _transformLerpPosition.RemainingDistance <= _positionBuffer &&
            _transformSlerpTurn.RemainingAngle <= _directionBuffer;
    }
}
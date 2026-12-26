using Strawhenge.Common.Logging;
using Strawhenge.Interactions.Furniture;
using Strawhenge.Interactions.Unity.PositionPlacement;
using Strawhenge.Interactions.Unity.Sleep;

namespace Strawhenge.Interactions.Unity
{
    public class Bed : Interactions.Furniture.Furniture
    {
        readonly PositionPlacementInstruction _startPosition;
        readonly PositionPlacementInstruction _sleepingPosition;
        readonly PositionPlacementInstruction _endPosition;
        readonly SleepTypeScriptableObject _sleepType;
        readonly ILogger _logger;

        PositionPlacementController _positionPlacementController;
        SleepController _sleepController;
        Stage _stage;
        bool _isEndingImmediately;

        public Bed(
            string name,
            PositionPlacementInstruction startPosition,
            PositionPlacementInstruction sleepingPosition,
            PositionPlacementInstruction endPosition,
            SleepTypeScriptableObject sleepType,
            ILogger logger) : base(logger)
        {
            _startPosition = startPosition;
            _sleepingPosition = sleepingPosition;
            _endPosition = endPosition;
            _sleepType = sleepType;
            _logger = logger;

            Name = name;
        }

        public override string Name { get; }

        protected override void OnUse(IFurnitureUserScope userScope)
        {
            if (!userScope.Get<PositionPlacementController>().HasSome(out _positionPlacementController))
            {
                _logger.LogWarning($"'{nameof(PositionPlacementController)}' not found in user scope.");
                Ended();
                return;
            }

            if (!userScope.Get<SleepController>().HasSome(out _sleepController))
            {
                _logger.LogWarning($"'{nameof(SleepController)}' not found in user scope.");
                Ended();
                return;
            }

            _stage = Stage.Approaching;
            _isEndingImmediately = false;

            _positionPlacementController.PlaceAt(_startPosition, onCompleted: OnApproached);
        }

        protected override void OnEndUse()
        {
            // Not sleeping yet, or already leaving, so there is no animation to wait for.
            if (_stage != Stage.Sleeping)
            {
                OnEndUseImmediately();
                return;
            }

            _positionPlacementController.PlaceAt(_endPosition);
            _sleepController.WakeUp();
        }

        protected override void OnEndUseImmediately()
        {
            // Placement callbacks are invoked when it's ended, and are not to continue on to the next stage.
            _isEndingImmediately = true;

            if (_stage == Stage.Approaching)
            {
                _positionPlacementController.EndImmediately();
            }
            else
            {
                _sleepController.WokenUp -= OnWokenUp;
                _sleepController.EndImmediately();

                _positionPlacementController.PlaceImmediatelyAt(_endPosition);
            }

            Finish();
        }

        void OnApproached()
        {
            if (_isEndingImmediately)
                return;

            _stage = Stage.Sleeping;

            // Before GoToSleep, which ends straight away if the animator is inactive.
            _positionPlacementController.PlaceAt(_sleepingPosition);

            _sleepController.WokenUp += OnWokenUp;
            _sleepController.GoToSleep(_sleepType);
        }

        void OnWokenUp()
        {
            _sleepController.WokenUp -= OnWokenUp;

            _stage = Stage.Leaving;
            _positionPlacementController.PlaceAt(_endPosition, onCompleted: OnLeft);
        }

        void OnLeft()
        {
            if (!_isEndingImmediately)
                Finish();
        }

        void Finish()
        {
            _positionPlacementController = null;
            _sleepController = null;

            Ended();
        }

        enum Stage
        {
            Approaching,
            Sleeping,
            Leaving
        }
    }
}
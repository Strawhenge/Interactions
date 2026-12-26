using Strawhenge.Interactions.Furniture;
using Strawhenge.Interactions.Unity.PositionPlacement;
using Strawhenge.Interactions.Unity.Sit;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Interactions.Unity
{
    public class Chair : Interactions.Furniture.Furniture
    {
        readonly PositionPlacementInstruction _startPosition;
        readonly PositionPlacementInstruction _sittingPosition;
        readonly PositionPlacementInstruction _endPosition;
        readonly SitTypeScriptableObject _sitType;
        readonly ILogger _logger;

        PositionPlacementController _positionPlacementController;
        SitController _sitController;
        Stage _stage;
        bool _isEndingImmediately;

        public Chair(
            string name,
            PositionPlacementInstruction startPosition,
            PositionPlacementInstruction sittingPosition,
            PositionPlacementInstruction endPosition,
            SitTypeScriptableObject sitType,
            ILogger logger) : base(logger)
        {
            _startPosition = startPosition;
            _sittingPosition = sittingPosition;
            _endPosition = endPosition;
            _sitType = sitType;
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

            if (!userScope.Get<SitController>().HasSome(out _sitController))
            {
                _logger.LogWarning($"'{nameof(SitController)}' not found in user scope.");
                Ended();
                return;
            }

            _stage = Stage.Approaching;
            _isEndingImmediately = false;

            _positionPlacementController.PlaceAt(_startPosition, onCompleted: OnApproached);
        }

        protected override void OnEndUse()
        {
            // Not sitting yet, or already leaving, so there is no animation to wait for.
            if (_stage != Stage.Sitting)
            {
                OnEndUseImmediately();
                return;
            }

            _positionPlacementController.PlaceAt(_endPosition);
            _sitController.Stand();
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
                _sitController.Standing -= OnStanding;
                _sitController.EndImmediately();

                _positionPlacementController.PlaceImmediatelyAt(_endPosition);
            }

            Finish();
        }

        void OnApproached()
        {
            if (_isEndingImmediately)
                return;

            _stage = Stage.Sitting;

            // Before Sit, which ends straight away if the animator is inactive.
            _positionPlacementController.PlaceAt(_sittingPosition);

            _sitController.Standing += OnStanding;
            _sitController.Sit(_sitType);
        }

        void OnStanding()
        {
            _sitController.Standing -= OnStanding;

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
            _sitController = null;

            Ended();
        }

        enum Stage
        {
            Approaching,
            Sitting,
            Leaving
        }
    }
}
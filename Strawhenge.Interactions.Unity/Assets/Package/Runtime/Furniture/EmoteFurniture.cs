using Strawhenge.Interactions.Furniture;
using Strawhenge.Interactions.Unity.Emotes;
using Strawhenge.Interactions.Unity.PositionPlacement;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Interactions.Unity.Furniture
{
    public class EmoteFurniture : Interactions.Furniture.Furniture
    {
        readonly EmoteScriptableObject _emote;
        readonly PositionPlacementInstruction _positionPlacement;
        readonly ILogger _logger;

        PositionPlacementController _positionPlacementController;
        EmoteController _emoteController;
        bool _hasBegunEmote;
        bool _isEndingImmediately;

        public EmoteFurniture(
            string name,
            EmoteScriptableObject emote,
            PositionPlacementInstruction positionPlacement,
            ILogger logger) : base(logger)
        {
            _emote = emote;
            _positionPlacement = positionPlacement;
            _logger = logger;

            Name = name;
        }

        public override string Name { get; }

        protected override void OnUse(IFurnitureUserScope userScope)
        {
            if (!userScope.Get<EmoteController>().HasSome(out _emoteController))
            {
                _logger.LogWarning($"'{nameof(EmoteController)}' not found in user scope.");
                Ended();
                return;
            }

            if (!userScope.Get<PositionPlacementController>().HasSome(out _positionPlacementController))
            {
                _logger.LogWarning($"'{nameof(PositionPlacementController)}' not found in user scope.");
                Ended();
                return;
            }

            _hasBegunEmote = false;
            _isEndingImmediately = false;

            _positionPlacementController.PlaceAt(_positionPlacement, onCompleted: OnPlaced);
        }

        protected override void OnEndUse()
        {
            // Not begun yet, so there is no animation to wait for.
            if (!_hasBegunEmote)
            {
                OnEndUseImmediately();
                return;
            }

            _emoteController.End();
        }

        protected override void OnEndUseImmediately()
        {
            // Both invoke their callbacks when ended.
            _isEndingImmediately = true;

            _positionPlacementController.EndImmediately();

            if (_hasBegunEmote)
                _emoteController.EndImmediately();

            Finish();
        }

        void OnPlaced()
        {
            if (_isEndingImmediately)
                return;

            _hasBegunEmote = true;
            _emoteController.Perform(_emote, OnEmoteEnded);
        }

        void OnEmoteEnded()
        {
            if (!_isEndingImmediately)
                Finish();
        }

        void Finish()
        {
            _positionPlacementController = null;
            _emoteController = null;

            Ended();
        }
    }
}
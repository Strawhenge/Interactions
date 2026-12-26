using FunctionalUtilities;
using Strawhenge.Inventory.Items;

namespace Strawhenge.Interactions.Unity.Emotes
{
    class Emote : OneAtATime
    {
        readonly EmoteAnimationHandler _animationHandler;
        readonly Maybe<BarkController> _barkController;
        readonly Maybe<Inventory.Inventory> _inventory;
        readonly EmoteScriptableObject _emote;

        InventoryItem _item;
        bool _hasEnded;
        bool _isStoppedImmediately;

        public Emote(EmoteAnimationHandler animationHandler,
            Maybe<BarkController> barkController,
            Maybe<Inventory.Inventory> inventory,
            EmoteScriptableObject emote)
        {
            _animationHandler = animationHandler;
            _barkController = barkController;
            _inventory = inventory;
            _emote = emote;
        }

        internal EmoteScriptableObject EmoteScriptableObject => _emote;

        protected override void OnStart()
        {
            _animationHandler.AnimationEnded += OnAnimationEnded;

            if (HasItem(out _item))
            {
                _item.HoldRightHand(BeginEmote);
                return;
            }

            BeginEmote();
        }

        protected override void OnStopRequested()
        {
            _animationHandler.End();
        }

        protected override void OnStopImmediately()
        {
            _hasEnded = true;
            _isStoppedImmediately = true;

            _animationHandler.AnimationEnded -= OnAnimationEnded;
            _animationHandler.EndImmediately();

            if (_item != null)
            {
                _item.ClearFromHands();

                // Completes drawing or putting away the item.
                _inventory.Do(inventory => inventory.Interrupt());
            }

            InvokeStopped();
        }

        void BeginEmote()
        {
            // Can end while the item is being drawn.
            if (_hasEnded)
                return;

            _animationHandler.Perform(_emote.Id, _emote.UseRootMotion);

            // Ends straight away if the animator is inactive.
            if (_hasEnded)
                return;

            _emote.Bark.Do(
                bark => _barkController.Do(
                    barkController => barkController.Play(bark)));
        }

        void OnAnimationEnded()
        {
            _hasEnded = true;
            _animationHandler.AnimationEnded -= OnAnimationEnded;

            if (_item != null)
            {
                _item.ClearFromHands(OnItemCleared);
                return;
            }

            InvokeStopped();
        }

        void OnItemCleared()
        {
            if (!_isStoppedImmediately)
                InvokeStopped();
        }

        bool HasItem(out InventoryItem item)
        {
            return _emote.Item
                .Map(i => _inventory
                    .Map(inventory => inventory.GetItemOrCreateTemporary(i.ToItem())))
                .Flatten()
                .HasSome(out item);
        }
    }
}
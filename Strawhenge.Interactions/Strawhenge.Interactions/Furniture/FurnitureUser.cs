using System;
using System.Collections.Generic;
using System.Linq;
using FunctionalUtilities;
using Strawhenge.Common.Extensions;
using Strawhenge.Common.Logging;

namespace Strawhenge.Interactions.Furniture
{
    public class FurnitureUser
    {
        readonly List<Action> _onEndedCallbacks = new List<Action>();
        readonly IFurnitureUserScope _scope;
        readonly ILogger _logger;

        bool _isEndingUse;

        public FurnitureUser(IFurnitureUserScope scope, ILogger logger)
        {
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public event Action<Furniture> BeganUsingFurniture;

        public event Action EndedUsingFurniture;

        public Maybe<Furniture> CurrentFurniture { get; private set; } = Maybe.None<Furniture>();

        public bool IsUsingFurniture => CurrentFurniture.HasSome();

        public void Use(Furniture furniture, Action onEnded = null)
        {
            if (furniture == null) throw new ArgumentNullException(nameof(furniture));

            if (CurrentFurniture.HasSome())
            {
                _logger.LogWarning($"User already using furniture '{furniture.Name}'.");
                onEnded?.Invoke();
                return;
            }

            if (furniture.CurrentUser.HasSome())
            {
                _logger.LogWarning($"Furniture '{furniture.Name}' is already being used.");
                onEnded?.Invoke();
                return;
            }

            if (furniture.IsDeactivated)
            {
                _logger.LogWarning($"Furniture '{furniture.Name}' is deactivated.");
                onEnded?.Invoke();
                return;
            }

            CurrentFurniture = furniture;
            BeganUsingFurniture?.Invoke(furniture);

            if (onEnded != null)
                _onEndedCallbacks.Add(onEnded);

            furniture.SetUser(this, _scope);

            _logger.LogInformation($"Using furniture '{furniture.Name}'.");
        }

        public void EndUse(Action onEnded = null)
        {
            if (!CurrentFurniture.HasSome(out var furniture))
            {
                _logger.LogInformation("User is not using furniture.");
                onEnded?.Invoke();
                return;
            }

            if (onEnded != null)
                _onEndedCallbacks.Add(onEnded);

            if (_isEndingUse)
            {
                _logger.LogInformation("Already ending use.");
                return;
            }

            _logger.LogInformation($"Ending use of furniture '{furniture.Name}'.");
            _isEndingUse = true;

            furniture.EndUse();
        }

        /// <summary>
        /// Ends use of the furniture before returning, including when it is already ending.
        /// Callbacks are invoked as usual.
        /// </summary>
        public void EndUseImmediately()
        {
            if (!CurrentFurniture.HasSome(out var furniture))
                return;

            _logger.LogInformation($"Immediately ending use of furniture '{furniture.Name}'.");
            _isEndingUse = true;

            furniture.EndUseImmediately();
        }

        internal void OnFurnitureEnded()
        {
            _logger.LogInformation("Furniture use ended.");

            CurrentFurniture = Maybe.None<Furniture>();
            _isEndingUse = false;

            EndedUsingFurniture?.Invoke();
            if (_onEndedCallbacks.Any())
            {
                var callbacks = _onEndedCallbacks.ToArray();
                _onEndedCallbacks.Clear();
                callbacks.ForEach(callback =>
                {
                    try
                    {
                        callback.Invoke();
                    }
                    catch (Exception exception)
                    {
                        _logger.LogException(exception);
                    }
                });
            }
        }
    }
}
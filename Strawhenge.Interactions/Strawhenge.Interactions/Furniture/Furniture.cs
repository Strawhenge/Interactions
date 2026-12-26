using System;
using FunctionalUtilities;
using Strawhenge.Common.Logging;

namespace Strawhenge.Interactions.Furniture
{
    public abstract class Furniture
    {
        readonly ILogger _logger;
        bool _isDeactivated;
        bool _isEndUseRequested;

        protected Furniture(ILogger logger)
        {
            _logger = logger;
        }

        public event Action DeactivatedStateChanged;

        public abstract string Name { get; }

        public Maybe<FurnitureUser> CurrentUser { get; protected set; } =
            Maybe.None<FurnitureUser>();

        public bool IsAvailable => !IsDeactivated && !CurrentUser.HasSome();

        public bool IsDeactivated
        {
            get => _isDeactivated;
            protected set
            {
                if (_isDeactivated == value) return;

                _isDeactivated = value;
                CurrentUser.Do(user => user.EndUse());
                DeactivatedStateChanged?.Invoke();
            }
        }

        internal void SetUser(FurnitureUser user, IFurnitureUserScope userScope)
        {
            CurrentUser = user;
            _isEndUseRequested = false;

            try
            {
                OnUse(userScope);
            }
            catch (Exception exception)
            {
                _logger.LogException(exception);
            }
        }

        internal void EndUse()
        {
            _isEndUseRequested = true;

            try
            {
                OnEndUse();
            }
            catch (Exception exception)
            {
                _logger.LogException(exception);
            }
        }

        internal void EndUseImmediately()
        {
            try
            {
                OnEndUseImmediately();
            }
            catch (Exception exception)
            {
                _logger.LogException(exception);
            }

            if (CurrentUser.HasSome())
                Ended();
        }

        internal void NotifyUserInvalidated()
        {
            CurrentUser = Maybe.None<FurnitureUser>();
            OnUserInvalidated();
        }

        protected abstract void OnUse(IFurnitureUserScope userScope);

        protected abstract void OnEndUse();

        /// <summary>
        /// Override if ending use takes time. It should stop anything in progress, so that <see cref="Ended"/> isn't
        /// called later on, when someone else may be using the furniture. It can be called after <see cref="OnEndUse"/>.
        /// </summary>
        protected virtual void OnEndUseImmediately()
        {
            if (!_isEndUseRequested)
                OnEndUse();
        }

        protected void Ended()
        {
            CurrentUser.Do(user => user.OnFurnitureEnded());
            CurrentUser = Maybe.None<FurnitureUser>();
        }

        protected virtual void OnUserInvalidated()
        {
        }
    }
}
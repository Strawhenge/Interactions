using System;

namespace Strawhenge.Interactions
{
    public abstract class OneAtATime
    {
        bool _isStopRequested;

        internal event Action Stopped;

        internal void Start()
        {
            OnStart();
        }

        internal void Stop()
        {
            _isStopRequested = true;
            OnStopRequested();
        }

        internal void StopImmediately()
        {
            OnStopImmediately();
        }

        protected abstract void OnStart();

        protected abstract void OnStopRequested();

        /// <summary>
        /// Override if stopping takes time, to stop anything in progress. It can be called after
        /// <see cref="OnStopRequested"/>.
        /// </summary>
        protected virtual void OnStopImmediately()
        {
            if (!_isStopRequested)
                OnStopRequested();
        }

        protected void InvokeStopped() => Stopped?.Invoke();
    }
}
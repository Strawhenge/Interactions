using System;
using System.Collections.Generic;
using FunctionalUtilities;
using Strawhenge.Common.Extensions;

namespace Strawhenge.Interactions
{
    public class OneAtATimeManager<T> where T : OneAtATime
    {
        readonly Queue<Action> _skippedCallbacks = new Queue<Action>();

        T _current;
        Action _currentCallback;

        T _next;
        Action _nextCallback;

        public event Action Started;

        public event Action Stopped;

        public Maybe<T> Current => Maybe.NotNull(_current);

        public void Start(T oneAtATime, Action callback = null)
        {
            if (_current == null)
                SetCurrent(oneAtATime, callback);
            else
            {
                SkipNext();

                _next = oneAtATime;
                _nextCallback = callback;
                _current.Stop();
            }
        }

        public void Stop()
        {
            _current?.Stop();
        }

        /// <summary>
        /// Stops the current one before returning, including when it is already stopping. Pending ones are not started.
        /// All callbacks are invoked as usual.
        /// </summary>
        public void StopImmediately()
        {
            SkipNext();

            var current = _current;
            if (current == null)
            {
                InvokeSkippedCallbacks();
                return;
            }

            try
            {
                current.StopImmediately();
            }
            finally
            {
                // A callback may have already started another.
                if (_current == current)
                    OnCurrentStopped();
            }
        }

        void SetCurrent(T oneAtATime, Action callback)
        {
            _current = oneAtATime;
            _current.Stopped += OnCurrentStopped;
            _currentCallback = callback;

            Started?.Invoke();
            _current.Start();
        }

        void SkipNext()
        {
            if (_nextCallback != null)
                _skippedCallbacks.Enqueue(_nextCallback);

            _next = null;
            _nextCallback = null;
        }

        void InvokeSkippedCallbacks()
        {
            foreach (var skippedCallback in _skippedCallbacks.DequeueAll())
                skippedCallback.Invoke();
        }

        void OnCurrentStopped()
        {
            _current.Stopped -= OnCurrentStopped;
            _current = null;

            var callback = _currentCallback;
            _currentCallback = null;

            Stopped?.Invoke();

            callback?.Invoke();

            InvokeSkippedCallbacks();

            if (_next != null)
            {
                var next = _next;
                var nextCallback = _nextCallback;
                _next = null;
                _nextCallback = null;

                SetCurrent(next, nextCallback);
            }
        }
    }
}
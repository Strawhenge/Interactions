using Strawhenge.Common.Logging;

namespace Strawhenge.Interactions.Tests;

class ImmediateChair : Chair
{
    readonly Action? _onEndUseImmediately;

    int _onEndUseImmediatelyInvoked;

    public ImmediateChair(ILogger logger, Action? onEndUseImmediately = null) : base(logger)
    {
        _onEndUseImmediately = onEndUseImmediately;
    }

    protected override void OnEndUseImmediately()
    {
        _onEndUseImmediatelyInvoked++;
        _onEndUseImmediately?.Invoke();
        Ended();
    }

    public void VerifyOnEndUseImmediatelyInvokedOnce() => Assert.Equal(1, _onEndUseImmediatelyInvoked);
}

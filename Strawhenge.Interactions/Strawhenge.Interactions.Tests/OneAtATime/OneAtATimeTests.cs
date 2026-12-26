namespace Strawhenge.Interactions.Tests;

public partial class OneAtATimeTests
{
    readonly OneAtATimeManager<Emote> _oneAtATimeManager = new();

    [Fact]
    public void Start_should_start_emote()
    {
        var emote = new Emote();

        _oneAtATimeManager.Start(emote);

        Assert.True(emote.HasCalledOnStart);
    }

    [Fact]
    public void Stop_should_request_stop_emote()
    {
        var emote = new Emote();

        _oneAtATimeManager.Start(emote);
        _oneAtATimeManager.Stop();

        Assert.True(emote.HasCalledOnStopRequested);
    }

    [Fact]
    public void Callback_should_invoke_when_emote_stopped()
    {
        var emote = new Emote();
        var callbackInvoked = false;

        _oneAtATimeManager.Start(emote, callback: () => callbackInvoked = true);
        Assert.False(callbackInvoked);

        _oneAtATimeManager.Stop();
        Assert.False(callbackInvoked);

        emote.InvokeStopped();
        Assert.True(callbackInvoked);
    }

    [Fact]
    public void Start_should_stop_previous_emote()
    {
        var previousEmote = new Emote();
        _oneAtATimeManager.Start(previousEmote);

        var emote = new Emote();
        _oneAtATimeManager.Start(emote);

        Assert.True(previousEmote.HasCalledOnStopRequested);
    }

    [Fact]
    public void Start_should_start_emote_when_previous_emote_stopped()
    {
        var previousEmote = new Emote();
        _oneAtATimeManager.Start(previousEmote);

        var emote = new Emote();
        _oneAtATimeManager.Start(emote);
        Assert.False(emote.HasCalledOnStart);

        previousEmote.InvokeStopped();
        Assert.True(emote.HasCalledOnStart);
    }

    [Fact]
    public void Only_most_recent_emote_should_start_when_previous_emote_stopped()
    {
        var previousEmote = new Emote();
        _oneAtATimeManager.Start(previousEmote);

        var emotes = Enumerable.Range(0, 5)
            .Select(_ => new Emote())
            .ToArray();

        foreach (var emote in emotes)
            _oneAtATimeManager.Start(emote);

        previousEmote.InvokeStopped();

        var mostRecentEmote = emotes.Last();
        Assert.True(mostRecentEmote.HasCalledOnStart);

        foreach (var skippedEmote in emotes.SkipLast(1))
            Assert.False(skippedEmote.HasCalledOnStart);
    }

    [Fact]
    public void Skipped_emotes_should_have_callback_invoked_when_previous_emote_stopped()
    {
        var previousEmote = new Emote();
        _oneAtATimeManager.Start(previousEmote);

        var emotes = Enumerable.Range(0, 5)
            .Select(_ => new Emote())
            .ToArray();

        int callbacksInvoked = 0;
        foreach (var emote in emotes)
            _oneAtATimeManager.Start(emote, () => callbacksInvoked++);

        previousEmote.InvokeStopped();

        var expectedCallbacksInvoked = emotes.Length - 1;
        Assert.Equal(expectedCallbacksInvoked, callbacksInvoked);
    }

    [Fact]
    public void Started_event_should_invoke_when_emote_started()
    {
        var emote = new Emote();
        var eventInvocation = new VerifiableCallback();

        _oneAtATimeManager.Started += eventInvocation;
        
        _oneAtATimeManager.Start(emote);
        eventInvocation.VerifyInvokedOnce();
    }

    [Fact]
    public void Stopped_event_should_invoke_when_emote_stopped()
    {
        var emote = new Emote();
        var eventInvocation = new VerifiableCallback();

        _oneAtATimeManager.Stopped += eventInvocation;
        
        _oneAtATimeManager.Start(emote);
        eventInvocation.VerifyInvokedNever();
        
        _oneAtATimeManager.Stop();
        eventInvocation.VerifyInvokedNever();
        
        emote.InvokeStopped();
        eventInvocation.VerifyInvokedOnce();
    }

    [Fact]
    public void Stop_immediately_should_stop_emote()
    {
        var emote = new ImmediateEmote();
        var callback = new VerifiableCallback();
        var eventInvocation = new VerifiableCallback();
        _oneAtATimeManager.Stopped += eventInvocation;
        _oneAtATimeManager.Start(emote, callback);

        _oneAtATimeManager.StopImmediately();

        _oneAtATimeManager.Current.VerifyIsNone();
        Assert.Equal(1, emote.OnStopImmediatelyCount);
        Assert.False(emote.HasCalledOnStopRequested);
        callback.VerifyInvokedOnce();
        eventInvocation.VerifyInvokedOnce();
    }

    [Fact]
    public void Stop_immediately_should_stop_emote_when_already_stopping()
    {
        var emote = new ImmediateEmote();
        var callback = new VerifiableCallback();
        _oneAtATimeManager.Start(emote, callback);
        _oneAtATimeManager.Stop();

        _oneAtATimeManager.StopImmediately();

        _oneAtATimeManager.Current.VerifyIsNone();
        callback.VerifyInvokedOnce();
    }

    [Fact]
    public void Stop_immediately_should_do_nothing_when_no_emote()
    {
        var eventInvocation = new VerifiableCallback();
        _oneAtATimeManager.Stopped += eventInvocation;

        _oneAtATimeManager.StopImmediately();

        eventInvocation.VerifyInvokedNever();
    }

    [Fact]
    public void Stop_immediately_should_not_start_pending_emotes_but_invoke_their_callbacks()
    {
        var skippedEmote = new Emote();
        var nextEmote = new Emote();
        var skippedCallback = new VerifiableCallback();
        var nextCallback = new VerifiableCallback();
        _oneAtATimeManager.Start(new ImmediateEmote());
        _oneAtATimeManager.Start(skippedEmote, skippedCallback);
        _oneAtATimeManager.Start(nextEmote, nextCallback);

        _oneAtATimeManager.StopImmediately();

        _oneAtATimeManager.Current.VerifyIsNone();
        Assert.False(skippedEmote.HasCalledOnStart);
        Assert.False(nextEmote.HasCalledOnStart);
        skippedCallback.VerifyInvokedOnce();
        nextCallback.VerifyInvokedOnce();
    }

    [Fact]
    public void Stop_immediately_should_stop_emote_when_it_does_not_invoke_stopped()
    {
        var emote = new Emote();
        var callback = new VerifiableCallback();
        _oneAtATimeManager.Start(emote, callback);

        _oneAtATimeManager.StopImmediately();

        Assert.True(emote.HasCalledOnStopRequested);
        _oneAtATimeManager.Current.VerifyIsNone();
        callback.VerifyInvokedOnce();
    }

    [Fact]
    public void Late_stopped_should_be_ignored_after_stop_immediately()
    {
        var emote = new Emote();
        var callback = new VerifiableCallback();
        _oneAtATimeManager.Start(emote, callback);
        _oneAtATimeManager.StopImmediately();

        var newEmote = new Emote();
        _oneAtATimeManager.Start(newEmote);
        emote.InvokeStopped();

        _oneAtATimeManager.Current.VerifyIsSome(newEmote);
        callback.VerifyInvokedOnce();
    }

    [Fact]
    public void Stop_immediately_should_keep_emote_started_from_callback()
    {
        var newEmote = new Emote();
        _oneAtATimeManager.Start(new ImmediateEmote(), () => _oneAtATimeManager.Start(newEmote));

        _oneAtATimeManager.StopImmediately();

        _oneAtATimeManager.Current.VerifyIsSome(newEmote);
        Assert.False(newEmote.HasCalledOnStopRequested);
    }

    [Fact]
    public void Stop_immediately_from_callback_should_not_start_pending_emote()
    {
        var emote = new Emote();
        var nextEmote = new Emote();
        var nextCallback = new VerifiableCallback();
        _oneAtATimeManager.Start(emote, () => _oneAtATimeManager.StopImmediately());
        _oneAtATimeManager.Start(nextEmote, nextCallback);

        emote.InvokeStopped();

        _oneAtATimeManager.Current.VerifyIsNone();
        Assert.False(nextEmote.HasCalledOnStart);
        nextCallback.VerifyInvokedOnce();
    }
}
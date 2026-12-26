namespace Strawhenge.Interactions.Tests;

public partial class OneAtATimeTests
{
    class ImmediateEmote : Emote
    {
        public int OnStopImmediatelyCount { get; private set; }

        protected override void OnStopImmediately()
        {
            OnStopImmediatelyCount++;
            InvokeStopped();
        }
    }
}

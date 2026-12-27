using Strawhenge.Common.Unity.Animation;

namespace Strawhenge.Interactions.Unity.Sit
{
    static class AnimatorParameters
    {
        public static AnimatorParameter Sit { get; } = new("Sit");

        public static AnimatorParameter SitTypeId { get; } = new("Sit Type Id");

        public static AnimatorParameter Stand { get; } = new("Stand");

        public static AnimatorParameter Interrupt { get; } = new("Interrupt Sit");
    }
}
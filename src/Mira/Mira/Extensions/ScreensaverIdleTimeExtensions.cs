using Mira.Models.Enums;

namespace Mira.Extensions
{
    public static class ScreensaverIdleTimeExtensions
    {
        public static uint ToMilliseconds(this ScreensaverIdleTime idleTime)
        {
            return (uint)idleTime * 60 * 1000;
        }
    }
}

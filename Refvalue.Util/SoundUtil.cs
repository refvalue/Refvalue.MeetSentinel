using System;
using System.Threading.Tasks;

namespace Refvalue.Util
{
    /// <summary>
    /// Utilities for making sounds.
    /// </summary>
    public static class SoundUtil
    {
        /// <summary>
        /// Creates a beep sound.
        /// </summary>
        /// <param name="count">The beep count within a duration</param>
        /// <param name="duration">The duration of the sound</param>
        /// <param name="frequency">The frequency of the sound</param>
        /// <returns>The async task</returns>
        public static async Task BeepAsync(int count, int duration, int frequency)
        {
            var interval = duration / count;

            for (int i = 0; i < count; i++)
            {
                await Task.Run(() => Console.Beep(frequency, 40));
                await Task.Delay(interval);
            }
        }
    }
}

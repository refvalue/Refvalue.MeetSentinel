using System.Collections.Generic;

namespace Refvalue.MeetSentinel.Configuration
{
    /// <summary>
    /// The application settings.
    /// </summary>
    public class AppSettings
    {
        public List<CalendarSetting> Calendars { get; set; }

        /// <summary>
        /// Creates an instance.
        /// </summary>
        public AppSettings()
        {
            Calendars = new List<CalendarSetting>();
        }
    }
}

using Refvalue.Extensions.MeetingCalendar.Models;

namespace Refvalue.MeetSentinel.Models
{
    internal class CalendarEventState
    {
        public CalendarEventInfo? Event { get; set; }

        public string? Hash { get; set; }
        
        public bool Joined { get; set; }

        public bool Dismissed { get; set; }
    }
}

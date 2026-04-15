using System.Collections.Generic;
using Refvalue.Extensions.MeetingCalendar;
using Refvalue.Util;

namespace Refvalue.MeetSentinel.Configuration
{
    public class CalendarSetting
    {
        public required string Account { get; set; }

        public AccountType Type { get; set; }

        public required string IcsUri { get; set; }

        public required string CalendarUri { get; set; }

        public List<CookieItem> Cookies { get; set; }

        public CalendarSetting()
        {
            Cookies = new List<CookieItem>();
        }
    }
}

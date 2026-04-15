namespace Refvalue.Extensions.MeetingCalendar
{
    public class CalendarUriInfo
    {
        public string Account { get; set; }

        public Uri IcsUri { get; set; }

        public Uri CalendarUri { get; set; }

        public CalendarUriInfo(string account, Uri icsUri, Uri calendarUri)
        {
            Account = string.IsNullOrEmpty(account) ? throw new ArgumentNullException(nameof(account)) : account;
            IcsUri = icsUri ?? throw new ArgumentNullException(nameof(icsUri));
            CalendarUri = calendarUri ?? throw new ArgumentNullException(nameof(calendarUri));
        }
    }
}

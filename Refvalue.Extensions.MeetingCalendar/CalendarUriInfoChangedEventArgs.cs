namespace Refvalue.Extensions.MeetingCalendar
{
    public class CalendarUriInfoChangedEventArgs : EventArgs
    {
        public CalendarUriInfo NewValue { get; }

        public CalendarUriInfoChangedEventArgs(CalendarUriInfo newValue)
        {
            NewValue = newValue ?? throw new ArgumentNullException(nameof(newValue));
        }
    }
}

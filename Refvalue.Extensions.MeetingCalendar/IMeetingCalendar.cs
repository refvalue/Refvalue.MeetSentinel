using Refvalue.Extensions.MeetingCalendar.Models;
using Refvalue.Util;

namespace Refvalue.Extensions.MeetingCalendar
{
    /// <summary>
    /// An online calendar showing meeting events.
    /// </summary>
    public interface IMeetingCalendar
    {
        /// <summary>
        /// Occurs when the uri data changed.
        /// </summary>
        event EventHandler<CalendarUriInfoChangedEventArgs>? UriDataChanged;

        /// <summary>
        /// The shared ICS URI, calendar URI and the account name.
        /// </summary>
        CalendarUriInfo? UriData { get; set; }

        /// <summary>
        /// Shows a login dialog.
        /// </summary>
        /// <returns>The cookie items</returns>
        ValueTask<IList<CookieItem>> LoginAsync();

        /// <summary>
        /// Parses the URI data.
        /// </summary>
        /// <returns>The async task</returns>
        ValueTask ParseUriDataAsync();

        /// <summary>
        /// Retrieves all available events.
        /// </summary>
        /// <returns>The calendar events</returns>
        ValueTask<IList<CalendarEventInfo>> GetEventsAsync();

        /// <summary>
        /// Retrieves events in N minutes.
        /// </summary>
        /// <param name="remainingMinutes">The remianing minutes of the event</param>
        /// <returns>The calendar events</returns>
        ValueTask<IList<CalendarEventInfo>> GetEventsAsync(int remainingMinutes);
    }
}

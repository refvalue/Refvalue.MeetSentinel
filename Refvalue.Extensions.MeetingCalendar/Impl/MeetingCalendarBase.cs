using Ical.Net;
using Refvalue.Extensions.MeetingCalendar.Models;
using Refvalue.Util;

namespace Refvalue.Extensions.MeetingCalendar.Impl
{
    internal abstract class MeetingCalendarBase : IMeetingCalendar
    {
        public event EventHandler<CalendarUriInfoChangedEventArgs>? UriDataChanged;

        public CalendarUriInfo? UriData { get; set; }

        public abstract ValueTask<IList<CookieItem>> LoginAsync();

        public abstract ValueTask ParseUriDataAsync();

        public ValueTask<IList<CalendarEventInfo>> GetEventsAsync() => GetEventsAsync(int.MaxValue);

        public async ValueTask<IList<CalendarEventInfo>> GetEventsAsync(int remainingMinutes)
        {
            if (UriData is null || string.IsNullOrEmpty(UriData?.Account) || UriData?.IcsUri is null)
            {
                return Array.Empty<CalendarEventInfo>();
            }

            try
            {
                using var client = new HttpClient();
                var stream = await client.GetStreamAsync(UriData.IcsUri);
                var events = (Calendar.Load(stream)?.Events ?? throw new InvalidDataException($"Cannot parse calendar data."))
                    .Where(a => a.Start is not null && a.Start.AsUtc > DateTime.UtcNow && a.Start.AsUtc <= DateTime.UtcNow + TimeSpan.FromMinutes(remainingMinutes));

                return await Task.Run(() => CalendarEventInfo.FromICalEvents(UriData?.Account ?? string.Empty, events).ToArray());
            }
            catch
            {
                return Array.Empty<CalendarEventInfo>();
            }
        }

        protected void OnUriDataChanged(CalendarUriInfoChangedEventArgs e) => UriDataChanged?.Invoke(this, e);
    }
}

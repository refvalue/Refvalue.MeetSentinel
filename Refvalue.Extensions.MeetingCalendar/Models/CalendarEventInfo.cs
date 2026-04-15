using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Ical.Net.CalendarComponents;

namespace Refvalue.Extensions.MeetingCalendar.Models
{
    /// <summary>
    /// An event item in the calendar.
    /// </summary>
    public class CalendarEventInfo
    {
        private static readonly ValueTuple<string, string>[] _applicationUriMapping = [
            ("https://teams", "msteams://teams"),
            ("https://zoom", "zoommtg://zoom")
        ];

        private static readonly Regex _meetingUriPattern = new Regex(@"(https://meet\.google\.com/[^\s<>\""\(\)\\]+|https://zoom\.us/[^\s<>\""\(\)\\]+|https://teams\.live\.com/meet/[^\s<>\""\(\)\\]+)\b", RegexOptions.ECMAScript | RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public string? Account { get; set; }

        public string? Subject { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string? Description { get; set; }

        public Uri? MeetingUri { get; set; }

        public IList<string> Attendees { get; } = new List<string>();

        public CalenderInterviewInfo? Interview { get; set; }

        public async ValueTask<string> ToHashAsync()
        {
            using var writer = new StreamWriter(new MemoryStream(), Encoding.UTF8);

            await writer.WriteAsync(Subject);
            await writer.WriteAsync(StartTime.Ticks.ToString());
            await writer.WriteAsync(EndTime.Ticks.ToString());
            await writer.WriteAsync(Description);
            await writer.WriteAsync(MeetingUri?.ToString());
            await writer.WriteAsync(string.Concat(Attendees));
            await writer.WriteAsync(Interview?.Company);
            await writer.WriteAsync(Interview?.Interviewer);
            await writer.WriteAsync(Interview?.Position);
            await writer.FlushAsync();

            writer.BaseStream.Seek(0, SeekOrigin.Begin);

            return Convert.ToHexString(await SHA3_512.HashDataAsync(writer.BaseStream));
        }

        internal static IEnumerable<CalendarEventInfo> FromICalEvents(string account, IEnumerable<CalendarEvent> events)
        {
            if (account is null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            if (events is null)
            {
                throw new ArgumentNullException(nameof(events));
            }

            Uri toApplicationUri(string uri)
            {
                foreach (var (key, value) in _applicationUriMapping)
                {
                    uri = uri.Replace(key, value, StringComparison.OrdinalIgnoreCase);
                }

                return new Uri(uri);
            }

            return events
                .Where(a => a is { Start: not null, End: not null })
                .Select(a =>
                {
                    var info = new CalendarEventInfo()
                    {
                        Account = account,
                        Subject = a.Summary,
                        StartTime = a.Start!.AsUtc,
                        EndTime = a.End!.AsUtc,
                        Description = a.Description,
                        MeetingUri = _meetingUriPattern.Match(a.Description ?? string.Empty) switch
                        {
                            Match match when match.Success => toApplicationUri(match.Groups[0].Value),
                            _ => default
                        },
                        Interview = ParseInterviewInfo(a).Result
                    };

                    foreach (var item in a.Attendees.Select(a => a.CommonName ?? string.Empty))
                    {
                        info.Attendees.Add(item);
                    }

                    return info;
                });
        }

        private static async ValueTask<CalenderInterviewInfo?> ParseInterviewInfo(CalendarEvent item)
        {
            return null;
        }
    }
}

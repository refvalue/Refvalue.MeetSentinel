using System.Text;
using System.Text.RegularExpressions;
using Refvalue.Util;

namespace Refvalue.Extensions.MeetingCalendar.Impl
{
    internal class GoogleMeetingCalendar : MeetingCalendarBase, IGoogleMeetingCalendar
    {
        private static readonly IHtmlPageParser _parser = InternalResources.Current.HtmlParser;
        private static readonly Regex _sharedUriPattern = new Regex(@"https://calendar\.google\.com/calendar/ical\/[^""]+?/private-[a-zA-Z0-9]+?/basic\.ics", RegexOptions.ECMAScript | RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public override ValueTask<IList<CookieItem>> LoginAsync() => _parser.ShowHtmlDialogAsync("Google Account Login", new Uri("https://accounts.google.com/"), ["https://myaccount.google.com"]);
       
        public override async ValueTask ParseUriDataAsync()
        {
            await _parser.NavigateAsync(new Uri("https://calendar.google.com/"));

            // Retrieves the Google email address.
            var account = await _parser.ExecuteAsync<string>(@"document.querySelector('#xUserEmail').textContent;");

            if (string.IsNullOrEmpty(account))
            {
                throw new ArgumentException(nameof(account));
            }

            // Retrieves the private sharing link.
            var encodedAccount = Convert.ToBase64String(Encoding.UTF8.GetBytes(account)).TrimEnd('=');
            var calendarSettingsUri = new Uri($"https://calendar.google.com/calendar/u/0/r/settings/calendar/{encodedAccount}");

            await _parser.NavigateAsync(calendarSettingsUri, true, """
try {
    document.querySelector('i[aria-label="Toggle visibility"]').click();
    document.querySelector('div[role="alertdialog"] button').click();
}
catch (e) {
    window.chrome.webview.postMessage(e.toString());
}
finally {
    setTimeout(() => postSuccessMessage(), 1000);
}
""");

            var icsUri = _sharedUriPattern.Match(_parser.Content ?? string.Empty) switch
            {
                Match match when match.Success => match.Groups[0].Value,
                _ => throw new ArgumentException("icsUri")
            };

            UriData = new CalendarUriInfo(account, new Uri(icsUri), new Uri($"https://calendar.google.com/calendar/u/0/embed?src={account}"));
            OnUriDataChanged(new CalendarUriInfoChangedEventArgs(UriData));
        }
    }
}

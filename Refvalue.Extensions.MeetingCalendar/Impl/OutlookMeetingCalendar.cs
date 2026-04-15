using System.Text.RegularExpressions;
using Refvalue.Util;

namespace Refvalue.Extensions.MeetingCalendar.Impl
{
    internal class OutlookMeetingCalendar : MeetingCalendarBase, IOutlookMeetingCalendar
    {
        private static readonly IHtmlPageParser _parser = InternalResources.Current.HtmlParser;
        private static readonly Uri _portalUri = new Uri("https://www.office.com/");
        private static readonly Uri _calendarSettingsUri = new Uri("https://outlook.live.com/calendar/0/options/calendar/SharedCalendars");
        private static readonly Regex _sharedUriPattern = new Regex(@"https://outlook.live.com/owa/calendar/[^""]+?/calendar.ics", RegexOptions.ECMAScript | RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex _calendarUriPattern = new Regex(@"https://outlook.live.com/owa/calendar/[^""]+?/index.html", RegexOptions.ECMAScript | RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // https://login.live.com/ppsecure/InlineLogin.srf?id=80604&Platform=Windows10&cxh=0
        // https://login.live.com/ppsecure/post.srf
        public override ValueTask<IList<CookieItem>> LoginAsync() => _parser.ShowHtmlDialogAsync("Microsoft Account Login", new Uri("https://login.microsoftonline.com/"), ["https://www.office.com", "https://m365.cloud"]);

        public override async ValueTask ParseUriDataAsync()
        {
            await _parser.NavigateAsync(_portalUri);

            // Retrieves the user email.
            var account = await _parser.ExecuteAsync<string>(@"JSON.parse(document.querySelector('#identity').textContent).userPrincipalName;");

            if (string.IsNullOrEmpty(account))
            {
                throw new ArgumentException(nameof(account));
            }

            // Retrieves the private sharing link.
            await _parser.NavigateAsync(_calendarSettingsUri, true, """
const wait = ms => new Promise(resolve => setTimeout(resolve, ms));

const handler = async () => {
    try {
        const getDropDown = () => document.querySelectorAll('button[role="combobox"] i');
        const getList = () => document.querySelector('[id^="fluent-listbox"]').querySelectorAll('div[role="option"]');

        getDropDown()[1].click();
        await wait(1000);
        getList()[0].click();
        await wait(1000);

        getDropDown()[2].click();
        await wait(1000);
        getList()[1].click();
        await wait(1000);

        [...document.querySelectorAll('button')]
            .find(a => /Publish|发布/.test(a.textContent.trim()))
            ?.click();

        await wait(5000);
        postSuccessMessage();
    } catch (e) {
        window.chrome.webview.postMessage(e.toString());
        postSuccessMessage();
    }
};

setTimeout(handler, 5000);
""");

            await Task.Delay(2000);

            var icsUri = _sharedUriPattern.Match(_parser.Content ?? string.Empty) switch
            {
                Match match when match.Success => match.Groups[0].Value,
                _ => throw new ArgumentException("icsUri")
            };

            var calendarUri = _calendarUriPattern.Match(_parser.Content ?? string.Empty) switch
            {
                Match match when match.Success => match.Groups[0].Value,
                _ => throw new ArgumentException("calendarUri")
            };

            UriData = new CalendarUriInfo(account, new Uri(icsUri), new Uri(calendarUri));
            OnUriDataChanged(new CalendarUriInfoChangedEventArgs(UriData));
        }
    }
}

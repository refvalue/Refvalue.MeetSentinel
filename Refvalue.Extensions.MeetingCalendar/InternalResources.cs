using Refvalue.Util;

namespace Refvalue.Extensions.MeetingCalendar
{
    internal class InternalResources : Singleton<InternalResources>
    {
        private IHtmlPageParser? _htmlParser;

        public IHtmlPageParser HtmlParser
        {
            get => _htmlParser ?? throw new ArgumentNullException(nameof(HtmlParser));
            set => _htmlParser = value;
        }
    }
}

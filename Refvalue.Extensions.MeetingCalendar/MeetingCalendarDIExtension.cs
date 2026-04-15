using Microsoft.Extensions.DependencyInjection;
using Refvalue.Extensions.MeetingCalendar;
using Refvalue.Extensions.MeetingCalendar.Impl;
using Refvalue.Util;

namespace Refvalue.Extensions.Traffic
{
    /// <summary>
    /// The MSDI extension.
    /// </summary>
    public class MeetingCalendarDIExtension : IDIServiceExtension
    {
        /// <summary>
        /// Configures additional services.
        /// </summary>
        /// <param name="services">The hosted service collection</param>
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IGoogleMeetingCalendar, GoogleMeetingCalendar>();
            services.AddTransient<IOutlookMeetingCalendar, OutlookMeetingCalendar>();
        }

        /// <summary>
        /// Invoked when the DI host starts.
        /// </summary>
        /// <param name="provider">The service provider</param>
        public void OnStartup(IServiceProvider provider)
        {
            InternalResources.Current.HtmlParser = provider.GetRequiredService<IHtmlPageParser>();
        }
    }
}

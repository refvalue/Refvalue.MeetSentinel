using Microsoft.Extensions.DependencyInjection;
using Refvalue.Extensions.Traffic.Impl;
using Refvalue.Util;

namespace Refvalue.Extensions.Traffic
{
    /// <summary>
    /// The MSDI extension.
    /// </summary>
    public class TrafficDIExtension : IDIServiceExtension
    {
        /// <summary>
        /// Configures additional services.
        /// </summary>
        /// <param name="services">The hosted service collection</param>
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IApplicationTrafficDetector, ApplicationTrafficDetector>();
        }

        /// <summary>
        /// Invoked when the DI host starts.
        /// </summary>
        /// <param name="provider">The service provider</param>
        public void OnStartup(IServiceProvider provider)
        {
            _ = provider.GetRequiredService<IApplicationTrafficDetector>();
        }
    }
}

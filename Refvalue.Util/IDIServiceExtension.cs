using System;
using Microsoft.Extensions.DependencyInjection;

namespace Refvalue.Util
{
    /// <summary>
    /// An extension for MSDI to provide additional services.
    /// </summary>
    public interface IDIServiceExtension
    {
        /// <summary>
        /// Configures additional services.
        /// </summary>
        /// <param name="services">The hosted service collection</param>
        void ConfigureServices(IServiceCollection services);

        /// <summary>
        /// Invoked when the DI host starts.
        /// </summary>
        /// <param name="provider">The service provider</param>
        void OnStartup(IServiceProvider provider);
    }
}

using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;

namespace Refvalue.Util
{
    /// <summary>
    /// Extension methods for MSDI IHost.
    /// </summary>
    public static class IServiceProviderExtensions
    {
        /// <summary>
        /// Starts all registered MSDI extensions.
        /// </summary>
        /// <param name="provider">The service provider</param>
        public static void StartExtensions(this IServiceProvider provider)
        {
            if (provider is null)
            {
                throw new ArgumentNullException(nameof(provider));
            }

            var extensions = provider.GetRequiredService<IList<IDIServiceExtension>>();

            foreach (var item in extensions)
            {
                item.OnStartup(provider);
            }
        }
    }
}

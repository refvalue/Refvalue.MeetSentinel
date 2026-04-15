using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;

namespace Refvalue.Util
{
    /// <summary>
    /// Extension methods for MSDI IServiceCollection.
    /// </summary>
    public static class IServiceCollectionExtensions
    {
        /// <summary>
        /// Sets extensions to register extra services.
        /// </summary>
        /// <typeparam name="TExtension">The type of the extension</typeparam>
        /// <param name="services">The service collection</param>
        /// <param name="types">The types of extensions</param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void SetExtensions(this IServiceCollection services, params Type[] types)
        {
            if (services is null)
            {
                throw new ArgumentNullException(nameof(services));
            }

            if (types is null)
            {
                throw new ArgumentNullException(nameof(types));
            }

            var extensions = types
                .Select(Activator.CreateInstance)
                .OfType<IDIServiceExtension>()
                .Select(a=>
                {
                    a.ConfigureServices(services);

                    return a;
                })
                .ToArray();

            services.AddSingleton<IList<IDIServiceExtension>>(extensions);
        }
    }
}

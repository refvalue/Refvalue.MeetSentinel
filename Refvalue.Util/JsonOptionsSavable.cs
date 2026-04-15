using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Refvalue.Util
{
    /// <summary>
    /// An IOptionsSavable implementation for JSON serialization.
    /// </summary>
    /// <typeparam name="TOptions">The options type</typeparam>
    public class JsonOptionsSavable<TOptions> : IOptionsSavable<TOptions> where TOptions : class, new()
    {
        private readonly TOptions _options;

        public string FilePath { get; }

        public TOptions Value => _options;

        /// <summary>
        /// Creates an instance.
        /// </summary>
        /// <param name="options">The original options</param>
        /// <param name="filePath">The file path</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public JsonOptionsSavable(IConfiguration config, string filePath)
        {
            if (config is null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentException($"{nameof(filePath)} cannot be null or empty.", nameof(filePath));
            }

            _options = new TOptions();
            config.Bind(_options);
            FilePath = filePath;
        }

        public async ValueTask SaveAsync()
        {
            using var stream = new FileStream(FilePath, FileMode.Create, FileAccess.Write);

            await JsonSerializer.SerializeAsync(stream, Value, new JsonSerializerOptions() { WriteIndented = true });
        }
    }
}

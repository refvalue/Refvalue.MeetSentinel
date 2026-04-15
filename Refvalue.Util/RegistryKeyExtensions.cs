using System;
using Microsoft.Win32;

namespace Refvalue.Util
{
    /// <summary>
    /// Extension methods for manipulating the registry.
    /// </summary>
    public static class RegistryKeyExtensions
    {
        /// <summary>
        /// Creates a sub-key, sets the default value and finally disposes the resource.
        /// </summary>
        /// <param name="key">The key</param>
        /// <param name="path">The sub-key path</param>
        /// <param name="value">The value</param>
        /// <returns>The sub-key</returns>
        public static void SetSubKeyDefaultValue(this RegistryKey key, string path, object value) => key.SetSubKeyValue(path, null, value);

        /// <summary>
        /// Creates a sub-key, sets the value and finally disposes the resource.
        /// </summary>
        /// <param name="key">The key</param>
        /// <param name="path">The sub-key path</param>
        /// <param name="name">The name</param>
        /// <param name="value">The value</param>
        public static void SetSubKeyValue(this RegistryKey key, string path, string? name, object value)
        {
            if (key is null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            using (var subKey = key.CreateSubKey(path))
            {
                subKey.SetValue(name, value);
            }
        }
    }
}

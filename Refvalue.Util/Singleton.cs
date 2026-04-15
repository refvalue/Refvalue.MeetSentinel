using System;
using System.Diagnostics.CodeAnalysis;

namespace Refvalue.Util
{
    /// <summary>
    /// Implements the singleton pattern.
    /// </summary>
    /// <typeparam name="T">The type to be a singleton</typeparam>
    public abstract class Singleton<T> where T : class
    {
        private static readonly Lazy<T> _initializer = new Lazy<T>(() => Activator.CreateInstance(typeof(T), true) as T ?? throw new ArgumentNullException(), true);


        /// <summary>
        /// Gets the current instance.
        /// </summary>
        [SuppressMessage("Design", "CA1000")]
        public static T Current => _initializer.Value;
    }
}

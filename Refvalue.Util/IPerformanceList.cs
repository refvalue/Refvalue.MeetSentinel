using System.Collections.Generic;

namespace Refvalue.Util
{
    /// <summary>
    /// A System.Collections.Generic.IList`1 that supports range-based additions.
    /// </summary>
    /// <typeparam name="T">The type of an element</typeparam>
    public interface IPerformanceList<T> : IList<T>
    {
        /// <inheritdoc cref="System.Collections.Generic.List{T}.AddRange(IEnumerable{T})"/>
        void AddRange(IEnumerable<T> collection);
    }
}

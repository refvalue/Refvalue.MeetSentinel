using System;

namespace Refvalue.Util
{
    /// <summary>
    /// A key combined with two values.
    /// </summary>
    /// <typeparam name="T1">The type of the first value</typeparam>
    /// <typeparam name="T2">The type of the second value</typeparam>
    public class CombinedKey<T1, T2>
        where T1 : notnull
        where T2 : notnull
    {
        /// <summary>
        /// The first value.
        /// </summary>
        public T1 First { get; }

        /// <summary>
        /// The second value.
        /// </summary>
        public T2 Second { get; }

        /// <summary>
        /// Creates an instance.
        /// </summary>
        /// <param name="first">The first value</param>
        /// <param name="second">The second value</param>
        public CombinedKey(T1 first, T2 second) => (First, Second) = (first, second);
        
        public override bool Equals(object? obj) => obj is CombinedKey<T1, T2> other && First.Equals(other.First) && Second.Equals(other.Second);

        public override int GetHashCode() => HashCode.Combine(First, Second);
    }
}

using System.Collections.Generic;

namespace Refvalue.Util
{
    /// <summary>
    /// Supports converting the object to a string array.
    /// </summary>
    public interface IConvertibleToStringEnumerable
    {
        /// <summary>
        /// Converts the object to a string array.
        /// </summary>
        /// <returns>The string enumerable</returns>
        IEnumerable<string> ToStringEnumerable();
    }
}

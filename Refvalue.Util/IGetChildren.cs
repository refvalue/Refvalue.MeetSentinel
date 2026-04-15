using System.Collections.Generic;

namespace Refvalue.Util
{
    /// <summary>
    /// Supports getting a list of children of the derived object.
    /// </summary>
    /// <typeparam name="T">The child type</typeparam>
    public interface IGetChildren<T>
    {
        /// <summary>
        /// Gets the children of the object.
        /// </summary>
        /// <returns>The children</returns>
        IList<T> GetChildren();
    }
}

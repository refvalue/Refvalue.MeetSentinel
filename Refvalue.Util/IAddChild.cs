namespace Refvalue.Util
{
    /// <summary>
    /// Supports adding a child to the derived object.
    /// </summary>
    /// <typeparam name="T">The child type</typeparam>
    public interface IAddChild<T>
    {
        /// <summary>
        /// Adds a child.
        /// </summary>
        /// <param name="item">The child</param>
        void AddChild(T item);
    }
}

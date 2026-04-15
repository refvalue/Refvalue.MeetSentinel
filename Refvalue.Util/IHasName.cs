namespace Refvalue.Util
{
    /// <summary>
    /// Supports retrieving a name.
    /// </summary>
    public interface IHasName
    {
        /// <summary>
        /// The name of the object.
        /// </summary>
        string? Name { get; set; }
    }
}

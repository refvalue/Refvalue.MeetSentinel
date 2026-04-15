namespace Refvalue.Util
{
    /// <summary>
    /// Defines well-known names of operations.
    /// </summary>
    public static class FileAssociationWellKnownOperationName
    {
        /// <summary>
        /// Operation open.
        /// </summary>
        public const string Open = "open";

        /// <summary>
        /// Operation edit.
        /// </summary>
        public const string Edit = "edit";
    }

    /// <summary>
    /// Describles an operation of a file association.
    /// </summary>
    public class FileAssociationOperation
    {
        /// <summary>
        /// Indicates the operation name.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Indicates the command of the operation.
        /// </summary>
        public string? Command { get; set; }

        /// <summary>
        /// Indicates the display icon.
        /// </summary>
        public FileAssociationIcon? Icon { get; set; }

        /// <summary>
        /// Indicates whether the object is empty.
        /// </summary>
        public bool Empty => string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(Command);
    }
}

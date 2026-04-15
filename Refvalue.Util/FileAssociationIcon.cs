namespace Refvalue.Util
{
    /// <summary>
    /// Describles an icon.
    /// </summary>
    public class FileAssociationIcon
    {
        /// <summary>
        /// Indicates the executable or .ico file path that contains the icon.
        /// </summary>
        public string? FilePath { get; set; }

        /// <summary>
        /// Indicates the resource index within the executable file.
        /// </summary>
        public int? Index { get; set; }

        /// <summary>
        /// Gets the display string.
        /// </summary>
        /// <returns>The display string</returns>
        public override string ToString()
        {
            return Index.HasValue ? $"{FilePath},{Index.Value}" : FilePath ?? string.Empty;
        }
    }
}

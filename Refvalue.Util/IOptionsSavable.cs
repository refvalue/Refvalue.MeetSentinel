using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace Refvalue.Util
{
    /// <summary>
    /// An IOption extension for saving changes to the disk.
    /// </summary>
    public interface IOptionsSavable<out TOptions> : IOptions<TOptions> where TOptions : class
    {
        /// <summary>
        /// The file path.
        /// </summary>
        string FilePath { get; }

        /// <summary>
        /// Saves the data to the disk.
        /// </summary>
        /// <returns>The async task</returns>
        ValueTask SaveAsync();
    }
}

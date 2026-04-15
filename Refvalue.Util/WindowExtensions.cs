using System;
using System.Threading.Tasks;
using System.Windows;

namespace Refvalue.Util
{
    /// <summary>
    /// Extension methods for WPF windows.
    /// </summary>
    public static class WindowExtensions
    {
        /// <summary>
        /// Opens a window and returns only when the newly opened window is closed.
        /// </summary>
        /// <param name="window">The window</param>
        /// <returns>
        /// A System.Nullable`1 value of type System.Boolean that specifies whether
        /// the activity was accepted (true) or canceled (false). The return value is
        /// the value of the System.Windows.Window.DialogResult property before a window closes.
        /// </returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static Task<bool?> ShowDialogAsync(this Window window)
        {
            if (window is null)
            {
                throw new ArgumentNullException(nameof(window));
            }

            var tcs = new TaskCompletionSource<bool?>();

            window.Closed += (_, _) => tcs.SetResult(window.DialogResult);
            window.ShowDialog();

            return tcs.Task;
        }
    }
}

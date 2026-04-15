using Refvalue.Util;

namespace Refvalue.Extensions.MeetingCalendar
{
    /// <summary>
    /// A HTML page parser that can load dynamic contents.
    /// </summary>
    public interface IHtmlPageParser
    {
        /// <summary>
        /// The page title.
        /// </summary>
        string? Title { get; }

        /// <summary>
        /// The final content loaded.
        /// </summary>
        string? Content { get; }

        /// <summary>
        /// Deletes browsing data of the current profile.
        /// </summary>
        /// <return>The async task</return>
        ValueTask DeleteAllBrowsingDataAsync();

        /// <summary>
        /// Navigates to a new page.
        /// </summary>
        /// <param name="uri">The URI</param>
        /// <param name="script">The script to run when loaded</param>
        /// <returns>The async task</returns>
        ValueTask NavigateAsync(Uri uri, string? script = default);

        /// <summary>
        /// Navigates to a new page.
        /// </summary>
        /// <param name="uri">The URI</param>
        /// <param name="script">The script to run when loaded</param>
        /// <param name="manualSuccess">Whether to manually post a successful message included in the script</param>
        /// <returns>The async task</returns>
        ValueTask NavigateAsync(Uri uri, bool manualSuccess, string? script = default);

        /// <summary>
        /// Executes a script.
        /// </summary>
        /// <typeparam name="T">The result type</typeparam>
        /// <param name="script">The script</param>
        /// <returns>The result</returns>
        ValueTask<T?> ExecuteAsync<T>(string script);

        /// <summary>
        /// Shows a HTML dialog and closes the dialog when a URI prefix is matched.
        /// </summary>
        /// <param name="title">The dialog title</param>
        /// <param name="uri">The URI</param>
        /// <param name="successUriPrefixes">The URI prefixes</param>
        /// <returns>The cookies</returns>
        ValueTask<IList<CookieItem>> ShowHtmlDialogAsync(string title, Uri uri, IList<string>? successUriPrefixes = default);
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using Prism.Commands;
using Prism.Mvvm;
using Refvalue.Util;

namespace Refvalue.MeetSentinel.ViewModels
{
    /// <summary>
    /// The view model bound to a WebView2 dialog.
    /// </summary>
    public class WebView2DialogViewModel : BindableBase
    {
        private string? _title;
        private Uri? _source;
        private bool? _dialogSuccess;
        private IList<string>? _successUriPrefixes;

        /// <summary>
        /// Invoked when the NavigationCompleted event occurs.
        /// </summary>
        public ICommand CommandNavigationCompleted { get; }

        /// <summary>
        /// Indicates the dialog title.
        /// </summary>
        public string? Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        /// <summary>
        /// Indicates the source URI.
        /// </summary>
        public Uri? Source
        {
            get => _source;
            set => SetProperty(ref _source, value);
        }

        /// <summary>
        /// Indicates whether the dialog result is a success.
        /// </summary>
        public bool? DialogSuccess
        {
            get => _dialogSuccess;
            set => SetProperty(ref _dialogSuccess, value);
        }

        /// <summary>
        /// Speficies several URI prefixes that indicates a dialog success.
        /// </summary>
        [AllowNull]
        public IList<string> SuccessUriPrefixes
        {
            get => _successUriPrefixes ?? Array.Empty<string>();
            set => SetProperty(ref _successUriPrefixes, value);
        }

        /// <summary>
        /// The cookies that returns from the result.
        /// </summary>
        public IList<CookieItem> Cookies { get; }

        /// <summary>
        /// Creates an instance.
        /// </summary>
        public WebView2DialogViewModel()
        {
            CommandNavigationCompleted = new AsyncDelegateCommand<ContextualEventArgs>(OnNavigationCompleted);
            Cookies = new List<CookieItem>();
        }

        private async Task OnNavigationCompleted(ContextualEventArgs e)
        {
            var source = Source?.ToString() ?? string.Empty;

            if (e.Args is CoreWebView2NavigationCompletedEventArgs args &&
                e.Context is WebView2 webView2 &&
                args.IsSuccess &&
                args.HttpStatusCode == 200 &&
                SuccessUriPrefixes.Any(a => source.StartsWith(a, StringComparison.OrdinalIgnoreCase)))
            {

                var cookies = (await webView2.CoreWebView2.CookieManager.GetCookiesAsync(default))
                    .Select(a => new CookieItem()
                    {
                        Name = a.Name,
                        Value = a.Value,
                        Domain = a.Domain,
                        Path = a.Path,
                        Expires = a.Expires
                    });

                Cookies.Clear();

                foreach (var item in cookies)
                {
                    Cookies.Add(item);
                }

                if (webView2.IsVisible)
                {
                    DialogSuccess = true;
                }
            }
        }
    }
}

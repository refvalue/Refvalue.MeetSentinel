using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Refvalue.Extensions.MeetingCalendar;
using Refvalue.MeetSentinel.ViewModels;
using Refvalue.MeetSentinel.Views;
using Refvalue.Util;

namespace Refvalue.MeetSentinel.Services
{
    internal class WebView2HtmlPageParser : IHtmlPageParser
    {
        private string? _script;
        private Action? _notifier;
        private bool _manualSuccess;
        private CoreWebView2Environment? _webView2Env;
        private CoreWebView2Controller? _webView2Controller;
        private CoreWebView2? _webView2;

        public string? Title { get; private set; }

        public string? Content { get; private set; }

        public async ValueTask DeleteAllBrowsingDataAsync() => await (await EnsureWebView2Async()).Profile.ClearBrowsingDataAsync();

        public ValueTask NavigateAsync(Uri uri, string? script = default) => NavigateAsync(uri, false, script);

        public async ValueTask NavigateAsync(Uri uri, bool manualSuccess, string? script)
        {
            if (uri is null)
            {
                throw new ArgumentNullException(nameof(uri));
            }

            _script = script;
            _manualSuccess = manualSuccess;

            var webView2 = await EnsureWebView2Async();
            var notifier = WaitForNotification();

            webView2.Navigate(uri.ToString());

            await notifier;
        }

        public async ValueTask<T?> ExecuteAsync<T>(string script)
        {
            if (script is null)
            {
                throw new ArgumentNullException(nameof(script));
            }

            var webView2 = await EnsureWebView2Async();
            var json = (await webView2.ExecuteScriptWithResultAsync(script)).ResultAsJson;

            return JsonSerializer.Deserialize<T>(json);
        }

        public async ValueTask<IList<CookieItem>> ShowHtmlDialogAsync(string title, Uri uri, IList<string>? successUriPrefixes = default)
        {
            if (title is null)
            {
                throw new ArgumentNullException(nameof(title));
            }

            if (uri is null)
            {
                throw new ArgumentNullException(nameof(uri));
            }

            var dialog = new WebView2Dialog()
            {
                DataContext = new WebView2DialogViewModel()
                {
                    Title = title,
                    Source = uri,
                    SuccessUriPrefixes = successUriPrefixes
                },
                Topmost = true
            };

            await dialog.ShowDialogAsync();

            return ((WebView2DialogViewModel)dialog.DataContext).Cookies;
        }

        private async Task WaitForNotification()
        {
            var source = new TaskCompletionSource<bool>();
            void setResult() => source.SetResult(true);

            _notifier += setResult;

            try
            {
                await source.Task;
            }
            finally
            {
                _notifier -= setResult;
            }
        }

        private async void OnNavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (sender is CoreWebView2 webView2)
            {
                if (e.IsSuccess && e.HttpStatusCode == 200)
                {
                    if (!string.IsNullOrEmpty(_script))
                    {
                        await webView2.ExecuteScriptAsync(_script);
                    }

                    if (string.IsNullOrEmpty(_script) || !_manualSuccess)
                    {
                        await webView2.ExecuteScriptAsync(@"postSuccessMessage();");
                    }
                }
            }
        }

        private async ValueTask<CoreWebView2> EnsureWebView2Async()
        {
            if (_webView2 is null)
            {
                _webView2Env = await CoreWebView2Environment.CreateAsync();
                _webView2Controller = await _webView2Env.CreateCoreWebView2ControllerAsync(new IntPtr(-3));
                _webView2 = _webView2Controller.CoreWebView2;
                _webView2.NavigationCompleted += OnNavigationCompleted;
                _webView2.WebMessageReceived += OnWebMessageReceived;
                _webView2.Settings.UserAgent = @"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.7339.124 Safari/537.36 Edg/140.0.7339.124";

                // Added postSuccessMessage() to be used in NavigateAsync.
                await _webView2.AddScriptToExecuteOnDocumentCreatedAsync(@"function postSuccessMessage() { window.chrome.webview.postMessage('SUCCESS'); }");
            }

            return _webView2;
        }

        private async void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            if (sender is CoreWebView2 webView2 && (e.TryGetWebMessageAsString()?.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase)).GetValueOrDefault())
            {
                Title = webView2.DocumentTitle;
                Content = await ExecuteAsync<string>(@"document.documentElement.outerHTML;");
                _notifier?.Invoke();
            }
        }
    }
}

using System.Linq;
using System.Windows.Controls;
using MahApps.Metro.Controls;
using Microsoft.Web.WebView2.Core;
using Refvalue.MeetSentinel.ViewModels;

namespace Refvalue.MeetSentinel.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        public MainWindow(MainWindowViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            Loaded += async (_, _) =>
            {
                await webView2.EnsureCoreWebView2Async();

                if (webView2.CoreWebView2 is CoreWebView2 core)
                {
                    core.Settings.AreBrowserAcceleratorKeysEnabled = false;
                    core.Settings.AreDefaultContextMenusEnabled = false;
                    core.Settings.AreDevToolsEnabled = false;
                }
            };

            viewModel.CookieChanged += (_, e) =>
            {
                if (webView2.CoreWebView2?.CookieManager is CoreWebView2CookieManager manager)
                {
                    var cookies = e.Cookies
                        .Select(a =>
                        {
                            var cookie = manager.CreateCookie(a.Name, a.Value, a.Domain, a.Path);

                            if (a.Expires.HasValue)
                            {
                                cookie.Expires = a.Expires.Value;
                            }

                            return cookie;
                        });

                    manager.DeleteAllCookies();

                    foreach (var item in cookies)
                    {
                        manager.AddOrUpdateCookie(item);
                    }
                }
            };
        }
    }
}

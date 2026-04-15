using Microsoft.Web.WebView2.Core;
using Refvalue.MeetSentinel.Controls;

namespace Refvalue.MeetSentinel.Views
{
    /// <summary>
    /// MessageDialog.xaml 的交互逻辑
    /// </summary>
    public partial class WebView2Dialog : MetroDialog
    {
        public WebView2Dialog()
        {
            InitializeComponent();

            Loaded += async (_, _) =>
            {
                await webView2.EnsureCoreWebView2Async();

                if (webView2.CoreWebView2 is CoreWebView2 core)
                {
                    core.Settings.AreBrowserAcceleratorKeysEnabled = false;
                    core.Settings.AreDefaultContextMenusEnabled = false;
                    core.Settings.AreDevToolsEnabled = false;

                    core.CookieManager.DeleteAllCookies();
                }
            };
        }
    }
}

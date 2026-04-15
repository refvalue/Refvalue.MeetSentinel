using System;
using System.Drawing;
using System.Windows.Forms;

namespace Refvalue.MeetSentinel.Services
{
    internal class TrayService : ITrayService
    {
        private readonly NotifyIcon _notifyIcon;

        public event EventHandler? ConfigureClicked;

        public event EventHandler? ExitClicked;

        public TrayService()
        {
            var menu = new ContextMenuStrip();

            menu.Items.Add("Configure", default, (_, e) => ConfigureClicked?.Invoke(this, e));
            menu.Items.Add("Exit", default, (_, e) => ExitClicked?.Invoke(this, e));

            _notifyIcon = new NotifyIcon()
            {
                Icon = new Icon(System.Windows.Application.GetResourceStream(new Uri("Resources/app.ico", UriKind.Relative)).Stream),
                Text = "Refvalue Meeting Sentinel",
                ContextMenuStrip = menu,
                Visible = true
            };
        }
    }
}

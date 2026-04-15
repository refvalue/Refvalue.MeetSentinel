using System;
using System.IO;
using System.Threading;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Refvalue.Extensions.MeetingCalendar;
using Refvalue.Extensions.Traffic;
using Refvalue.MeetSentinel.Configuration;
using Refvalue.MeetSentinel.Services;
using Refvalue.MeetSentinel.ViewModels;
using Refvalue.MeetSentinel.Views;
using Refvalue.Util;

namespace Refvalue.MeetSentinel
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IHost? _host;
        private readonly Mutex _mutex;
        private readonly bool _createdNew;

        private IHost Host
        {
            get => _host ?? throw new ArgumentNullException(nameof(Host));
            set => _host = value;
        }

        public string ConfigPath => "appSettings.json";

        public IServiceProvider Services => Host.Services;

        public App()
        {
            _mutex = new Mutex(true, "{09E8C57D-4A5E-4FFC-961E-1A8327AF721E}", out _createdNew);
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            if (!_createdNew)
            {
                Environment.Exit(0);
            }

            try
            {
                Host = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, builder) =>
                {
                    builder.SetBasePath(context.HostingEnvironment.ContentRootPath);
                    builder.AddJsonFile(ConfigPath, false);
                })
                .ConfigureServices(ConfigureServices)
                .Build();

                Host.Services.StartExtensions();
            }
            catch (Exception ex)
            {
                CommonDialog.ShowMessage(StringResource.MessageDialogTitleError, ex.Message);
            }

            var mainWindow = Host.Services.GetRequiredService<MainWindow>();

            MainWindow = mainWindow;
            mainWindow.Show();
        }

        private void ConfigureServices(HostBuilderContext context, IServiceCollection services)
        {
            services.AddSingleton<IOptionsSavable<AppSettings>>(new JsonOptionsSavable<AppSettings>(context.Configuration, Path.Combine(context.HostingEnvironment.ContentRootPath, ConfigPath)));
            services.AddSingleton<MainWindow>();
            services.AddSingleton<MainWindowViewModel>();
            services.AddSingleton<AccountManagementDialog>();
            services.AddSingleton<AccountManagementDialogViewModel>();
            services.AddSingleton<IHtmlPageParser, WebView2HtmlPageParser>();
            services.AddSingleton<ITrayService, TrayService>();
            services.SetExtensions(typeof(MeetingCalendarDIExtension));
        }
    }
}

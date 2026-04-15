using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Prism.Commands;
using Prism.Mvvm;
using Refvalue.Extensions.MeetingCalendar;
using Refvalue.MeetSentinel.Configuration;
using Refvalue.Util;

namespace Refvalue.MeetSentinel.ViewModels
{
    /// <summary>
    /// The view model bound to a AccountManagementDialog.
    /// </summary>
    public class AccountManagementDialogViewModel : BindableBase
    {
        private IGoogleMeetingCalendar _googleCalendar;
        private IOutlookMeetingCalendar _outlookCalendar;
        private IOptionsSavable<AppSettings> _options;

        public ICommand CommandAddGoogle { get; }

        public ICommand CommandAddOutlook { get; }

        /// <summary>
        /// The added accounts.
        /// </summary>
        public PerformanceObservableCollection<AccountItem> Accounts { get; }

        /// <summary>
        /// Creates an instance.
        /// </summary>
        public AccountManagementDialogViewModel(IOptionsSavable<AppSettings> options, IGoogleMeetingCalendar googleCalendar, IOutlookMeetingCalendar outlookCalendar)
        {
            _options = options;
            _googleCalendar = googleCalendar;
            _outlookCalendar = outlookCalendar;
            Accounts = new PerformanceObservableCollection<AccountItem>();
            CommandAddGoogle = new AsyncDelegateCommand(OnAddGoogleAsync);
            CommandAddOutlook = new AsyncDelegateCommand(OnAddOutlookAsync);
        }

        public void InitAccounts()
        {
            var accounts = _options.Value.Calendars
                .Select(a =>
                {
                    var item = new AccountItem(a.Type) { Account = a.Account };

                    item.Removing += async (_, _) => await RemoveAccountAsync(a, item);

                    return item;
                });

            Accounts.Clear();
            Accounts.AddRange(accounts);
        }

        private Task OnAddGoogleAsync() => AddAccountAsync(_googleCalendar);

        private Task OnAddOutlookAsync() => AddAccountAsync(_outlookCalendar);

        private async ValueTask RemoveAccountAsync(CalendarSetting setting, AccountItem item)
        {
            _options.Value.Calendars.Remove(setting);
            await _options.SaveAsync();
            Accounts.Remove(item);
        }

        private async Task AddAccountAsync(IMeetingCalendar calendar)
        {
            try
            {
                var cookies = await calendar.LoginAsync();
                DialogUtil.ShowProgress("Login", handler =>
                {
                    handler.Invoke("Reading the calendar settings...");

                    Application.Current.Dispatcher.Invoke(async () =>
                    {
                        await calendar.ParseUriDataAsync();

                        if (calendar.UriData is CalendarUriInfo info)
                        {
                            var setting = new CalendarSetting()
                            {
                                Account = info.Account,
                                Type = calendar is IGoogleMeetingCalendar ? AccountType.Google : AccountType.Outlook,
                                IcsUri = info.IcsUri.ToString(),
                                CalendarUri = info.CalendarUri.ToString(),
                                Cookies = new List<CookieItem>(cookies)
                            };

                            var item = new AccountItem(setting.Type) { Account = info.Account };

                            item.Removing += async (_, _) => await RemoveAccountAsync(setting, item);

                            _options.Value.Calendars.Add(setting);
                            await _options.SaveAsync();
                            Accounts.Add(item);
                        }
                    }).Wait();
                }, true);
            }
            catch (Exception ex)
            {
                CommonDialog.ShowMessage("Error", $"An error ocurred when adding an account:{Environment.NewLine}{ex.Message}");
            }
        }
    }
}

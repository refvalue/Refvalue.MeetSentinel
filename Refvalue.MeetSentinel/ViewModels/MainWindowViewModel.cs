using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Extensions.Options;
using Prism.Commands;
using Prism.Mvvm;
using Refvalue.Extensions.MeetingCalendar;
using Refvalue.Extensions.MeetingCalendar.Models;
using Refvalue.MeetSentinel.Configuration;
using Refvalue.MeetSentinel.Models;
using Refvalue.MeetSentinel.Services;
using Refvalue.MeetSentinel.Views;
using Refvalue.Util;

namespace Refvalue.MeetSentinel.ViewModels
{
    /// <summary>
    /// The view model bound to the main window.
    /// </summary>
    public class MainWindowViewModel : BindableBase
    {
        private static readonly Regex _uriPattern = new Regex(@"\b(?:https?|ftp|file):\/\/(?:[a-zA-Z0-9.-]+)(?::\d+)?(?:\/[^\s]*)?\b", RegexOptions.ECMAScript | RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private readonly IOptions<AppSettings> _options;
        private readonly ITrayService _trayService;
        private readonly IGoogleMeetingCalendar _googleCalendar;
        private readonly IOutlookMeetingCalendar _outlookCalendar;
        private readonly AccountManagementDialog _accountManagementDialog;

        private readonly Timer _syncTimer;
        private readonly Timer _tickingTimer;

        private readonly Dictionary<string, CalendarEventInfo> _eventCache;
        private readonly Dictionary<string, CalendarEventState> _eventStates;
        private readonly Dictionary<string, ValueTuple<CalendarSetting, CalendarUriInfo>> _calendarMetadataMapping;

        private string? _account;
        private string? _subject;
        private string? _period;
        private string? _attendees;
        private string? _company;
        private string? _interviewer;
        private string? _position;
        private string? _time;

        private Uri? _calendarUri;
        private FlowDocument? _detailDocument;
        private bool _isWindowVisible;
        private bool _isDetailVisible;
        private bool _isInterviewVisible;
        private int _secondsBeforeDismissing;
        private CalendarEventState? _currentState;

        private long RemainingSeconds => _currentState?.Event?.StartTime switch
        {
            DateTime startTime when startTime >= DateTime.UtcNow => (long)(startTime - DateTime.UtcNow).TotalSeconds,
            _ => default
        };

        public event EventHandler<CookieChangedEventArgs>? CookieChanged;

        public string? Account
        {
            get => _account;
            set => SetProperty(ref _account, value);
        }

        public string? Subject
        {
            get => _subject;
            set => SetProperty(ref _subject, value);
        }

        public string? Period
        {
            get => _period;
            set => SetProperty(ref _period, value);
        }

        public string? Attendees
        {
            get => _attendees;
            set => SetProperty(ref _attendees, value);
        }

        public string? Company
        {
            get => _company;
            set => SetProperty(ref _company, value);
        }

        public string? Interviewer
        {
            get => _interviewer;
            set => SetProperty(ref _interviewer, value);
        }

        public string? Position
        {
            get => _position;
            set => SetProperty(ref _position, value);
        }

        public string? Time
        {
            get => _time;
            set => SetProperty(ref _time, value);
        }

        public Uri? CalendarUri
        {
            get => _calendarUri;
            set => SetProperty(ref _calendarUri, value);
        }

        public FlowDocument? DetailDocument
        {
            get => _detailDocument;
            set => SetProperty(ref _detailDocument, value);
        }

        public bool IsWindowVisible
        {
            get => _isWindowVisible;
            set => SetProperty(ref _isWindowVisible, value);
        }

        public bool IsDetailVisible
        {
            get => _isDetailVisible;
            set => SetProperty(ref _isDetailVisible, value);
        }

        public bool IsInterviewVisible
        {
            get => _isInterviewVisible;
            set => SetProperty(ref _isInterviewVisible, value);
        }

        public int SecondsBeforeDismissing
        {
            get => _secondsBeforeDismissing;
            set => SetProperty(ref _secondsBeforeDismissing, value);
        }

        public ICommand CommandContentRendered { get; }

        public ICommand CommandPreviewKeyDown { get; }

        public ICommand CommandJoinNow { get; }

        public ICommand CommandViewDetail { get; }

        public DelegateCommandBase CommandDismiss { get; }

        public MainWindowViewModel(IOptionsSavable<AppSettings> options, ITrayService trayService, IGoogleMeetingCalendar googleCalendar, IOutlookMeetingCalendar outlookCalendar, AccountManagementDialog accountManagementDialog)
        {
            _options = options;
            _trayService = trayService;
            _googleCalendar = googleCalendar;
            _outlookCalendar = outlookCalendar;
            _accountManagementDialog = accountManagementDialog;
            _eventCache = new Dictionary<string, CalendarEventInfo>(StringComparer.OrdinalIgnoreCase);
            _eventStates = new Dictionary<string, CalendarEventState>(StringComparer.OrdinalIgnoreCase);
            _calendarMetadataMapping = new Dictionary<string, ValueTuple<CalendarSetting, CalendarUriInfo>>(StringComparer.OrdinalIgnoreCase);

            IsWindowVisible = true;
            CommandContentRendered = new DelegateCommand<EventArgs>(OnContentRendered);
            CommandPreviewKeyDown = new DelegateCommand<KeyEventArgs>(OnPreviewKeyDown);
            CommandJoinNow = new DelegateCommand(OnJoinNow);
            CommandViewDetail = new DelegateCommand(OnViewDetail);
            CommandDismiss = new DelegateCommand(OnDismiss, () => SecondsBeforeDismissing < 1 && RemainingSeconds > 300);

            _accountManagementDialog.ViewModel.Accounts.CollectionChanged += (_, _) => InitAccounts();

            _syncTimer = new Timer(OnSyncTimerCallback);
            _tickingTimer = new Timer(OnTickingTimerCallback);

            _trayService.ConfigureClicked += OnConfigureClicked;
            _trayService.ExitClicked += OnExitClicked;
        }

        private void OnConfigureClicked(object? sender, EventArgs e)
        {
            _accountManagementDialog.ViewModel.InitAccounts();
            _accountManagementDialog.Show();
        }

        private void OnExitClicked(object? sender, EventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void OnPreviewKeyDown(KeyEventArgs e)
        {
            e.Handled = e.SystemKey == Key.F4 && (Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt;
        }

        private void OnContentRendered(EventArgs e)
        {
            IsWindowVisible = false;
            InitAccounts();

            _syncTimer.Change(TimeSpan.FromSeconds(0), TimeSpan.FromMinutes(1));
            _tickingTimer.Change(TimeSpan.FromSeconds(0), TimeSpan.FromSeconds(1));
        }

        private void OnJoinNow()
        {
            if (_currentState?.Event?.MeetingUri is Uri uri)
            {
                Process.Start(new ProcessStartInfo(uri.ToString()) { UseShellExecute = true })?.Dispose();
                SetStateExit(true, false);
            }
        }

        private void OnViewDetail() => IsDetailVisible = !IsDetailVisible;

        private void OnDismiss() => SetStateExit(false, true);

        private void OnSyncTimerCallback(object? state)
        {
            Application.Current.Dispatcher.BeginInvoke(async () =>
            {
                _eventCache.Clear();

                foreach (var (_, (setting, info)) in _calendarMetadataMapping)
                {
                    var calendar = setting.Type == AccountType.Google ? (IMeetingCalendar)_googleCalendar : _outlookCalendar;

                    calendar.UriData = info;
                    await SyncCalendarEventsAsync(calendar);
                }

                UpdateEventStates();
            });
        }

        private void OnTickingTimerCallback(object? state)
        {
            Application.Current.Dispatcher.BeginInvoke(() =>
            {
                if (_currentState?.Event is CalendarEventInfo info)
                {
                    UpdateUI(info);

                    return;
                }

                // Finds an available new item.
                var newItem = _eventStates.Values
                    .Where(a => (long?)(a.Event?.StartTime - DateTime.UtcNow)?.TotalSeconds switch
                    {
                        long seconds when seconds > 0 && seconds <= 1800 && (!a.Dismissed || seconds < 300) && !a.Joined => true,
                        _ => default
                    })
                    .FirstOrDefault();

                if (newItem?.Event is CalendarEventInfo newEvent)
                {
                    _currentState = newItem;
                    InitUI(newEvent);
                }
            });
        }

        private async ValueTask SyncCalendarEventsAsync(IMeetingCalendar calendar)
        {
            var events = (await calendar.GetEventsAsync(30))
                    .Where(a => a.MeetingUri is not null)
                    .Select(a => new KeyValuePair<string, CalendarEventInfo>(a.ToHashAsync().GetAwaiter().GetResult(), a));

            foreach (var (key, value) in events)
            {
                _eventCache[key] = value;
            }
        }

        private void UpdateEventStates()
        {
            foreach (var item in _eventStates.Where(a => !_eventCache.ContainsKey(a.Key)))
            {
                _eventStates.Remove(item.Key);
            }

            foreach (var item in _eventCache)
            {
                if (_eventStates.TryGetValue(item.Key, out var existing))
                {
                    existing.Event = item.Value;
                }
                else
                {
                    _eventStates.Add(item.Key, new CalendarEventState()
                    {
                        Event = item.Value,
                        Hash = item.Key
                    });
                }
            }

            _eventCache.Clear();
        }

        private void InitAccounts()
        {
            _eventStates.Clear();
            _calendarMetadataMapping.Clear();

            foreach (var item in _options.Value.Calendars)
            {
                _calendarMetadataMapping.Add(item.Account, (item, new CalendarUriInfo(item.Account, new Uri(item.IcsUri), new Uri(item.CalendarUri))));
            }
        }

        private void InitUI(CalendarEventInfo info)
        {
            SecondsBeforeDismissing = RemainingSeconds > 300 ? 30 : 0;
            Account = info.Account;
            Subject = info.Subject;
            Period = $"{info.StartTime.ToString("hh:mm ddd")} - {info.EndTime.ToString("hh:mm ddd")}";
            Attendees = string.Join(" ", info.Attendees);
            SetDetailDocument(info.Description ?? string.Empty);
            IsInterviewVisible = info.Interview is not null;
            IsDetailVisible = false;

            if (info.Interview is CalenderInterviewInfo interview)
            {
                Company = interview.Company;
                Interviewer = interview.Interviewer;
                Position = interview.Position;
            }

            UpdateUI(info);

            if (_calendarMetadataMapping.TryGetValue(info.Account ?? string.Empty, out var metadata))
            {
                var (setting, uriInfo) = metadata;

                CookieChanged?.Invoke(this, new CookieChangedEventArgs(setting.Cookies));
                CalendarUri = uriInfo.CalendarUri;
            }

            IsWindowVisible = true;
        }

        private async void UpdateUI(CalendarEventInfo info)
        {
            Time = $"{RemainingSeconds / 60:D2}:{RemainingSeconds % 60:D2}";

            if (RemainingSeconds <= 0)
            {
                OnDismiss();
            }

            if (SecondsBeforeDismissing > 0)
            {
                --SecondsBeforeDismissing;
            }

            if (SecondsBeforeDismissing > 0 || RemainingSeconds <= 300)
            {
                await SoundUtil.BeepAsync(5, 1000, 2750);
            }

            CommandDismiss.RaiseCanExecuteChanged();
        }

        private void SetStateExit(bool joined, bool dismissed)
        {
            if (_currentState is not null)
            {
                _currentState.Joined = joined;
                _currentState.Dismissed = dismissed;
                _currentState = null;
            }

            IsWindowVisible = false;
        }

        private void SetDetailDocument(string text)
        {
            Hyperlink CreateLink(string uri)
            {
                var link = new Hyperlink() { NavigateUri = new Uri(uri), Foreground = Brushes.White };

                link.Inlines.Add(uri);
                link.RequestNavigate += (_, e) =>
                {
                    Process.Start(new ProcessStartInfo(e.Uri.ToString()) { UseShellExecute = true })?.Dispose();
                    SetStateExit(false, true);
                    e.Handled = true;
                };

                return link;
            }

            var index = 0;
            var paragraph = new Paragraph() { Margin = new Thickness(0) };
            var matches = _uriPattern.Matches(text);

            foreach (Match item in matches)
            {
                paragraph.Inlines.Add(text.Substring(index, item.Index - index));
                paragraph.Inlines.Add(CreateLink(item.Value));
                index = item.Index + item.Length;
            }

            paragraph.Inlines.Add(text.Substring(index));
            DetailDocument = new FlowDocument(paragraph);
        }
    }
}

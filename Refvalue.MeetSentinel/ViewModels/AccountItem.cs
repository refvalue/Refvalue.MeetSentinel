using System;
using System.Windows.Input;
using Prism.Commands;
using Prism.Mvvm;
using Refvalue.Extensions.MeetingCalendar;

namespace Refvalue.MeetSentinel.ViewModels
{
    public class AccountItem : BindableBase
    {
        private string? _account;

        public event EventHandler? Removing;

        public ICommand CommandRemove { get; }

        public AccountType Type { get; set; }

        public string? Account
        {
            get => _account;
            set => SetProperty(ref _account, value);
        }

        public AccountItem()
        {
            CommandRemove = new DelegateCommand(() => Removing?.Invoke(this, EventArgs.Empty));
        }

        public AccountItem(AccountType type) : this()
        {
            Type = type;
        }
    }
}

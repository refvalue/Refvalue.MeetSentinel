using System.Windows.Input;
using Prism.Commands;
using Prism.Mvvm;

namespace Refvalue.MeetSentinel.ViewModels
{
    /// <summary>
    /// The view model bound to a message dialog.
    /// </summary>
    public class MessageDialogViewModel : BindableBase
    {
        private string? _text;
        private string? _title;
        private bool? _dialogSuccess;
        private bool _isCancelVisible;

        /// <summary>
        /// A command invoked when the confirm button is clicked.
        /// </summary>
        public ICommand CommandConfirm { get; }

        /// <summary>
        /// Indicates the dialog title.
        /// </summary>
        public string? Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        /// <summary>
        /// Indicates the text to show.
        /// </summary>
        public string? Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        }

        /// <summary>
        /// Indicates whether the cancel button is visible.
        /// </summary>
        public bool IsCancelVisible
        {
            get => _isCancelVisible;
            set => SetProperty(ref _isCancelVisible, value);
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
        /// Creates an instance.
        /// </summary>
        public MessageDialogViewModel()
        {
            CommandConfirm = new DelegateCommand(() => DialogSuccess = true);
        }
    }
}

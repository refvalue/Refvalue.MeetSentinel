using Prism.Mvvm;

namespace Refvalue.MeetSentinel.ViewModels
{
    /// <summary>
    /// The view model bound to a process dialog.
    /// </summary>
    public class ProcessDialogViewModel : BindableBase
    {
        private string? _text;
        private bool? _dialogSuccess;

        /// <summary>
        /// Indicates the text to show.
        /// </summary>
        public string? Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        }

        /// <summary>
        /// Indicates whether the dialog result is a success.
        /// </summary>
        public bool? DialogSuccess
        {
            get => _dialogSuccess;
            set => SetProperty(ref _dialogSuccess, value);
        }
    }
}

using System.Windows;
using MahApps.Metro.Controls;

namespace Refvalue.MeetSentinel.Controls
{
    /// <summary>
    /// Provides a dialog-style window.
    /// </summary>
    public class MetroDialog : MetroWindow
    {
        /// <summary>
        /// Indicates whether the dialog result is a success.
        /// </summary>
        public bool? DialogSuccess
        {
            get => (bool?)GetValue(DialogSuccessProperty);
            set => SetValue(DialogSuccessProperty, value);
        }

        /// <summary>
        /// A dependency property that indicates whether the dialog result is a success.
        /// </summary>
        public static readonly DependencyProperty DialogSuccessProperty = DependencyProperty.Register(nameof(DialogSuccess), typeof(bool?), typeof(MetroDialog), new PropertyMetadata(OnDialogSuccessPropertyChanged));

        private static void OnDialogSuccessPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // Only a non-null value is accepted.
            if (sender is MetroDialog dialog && e.NewValue is bool result)
            {
                dialog.DialogResult = result;
                dialog.Close();
            }
        }
    }
}

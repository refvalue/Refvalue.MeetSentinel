using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Refvalue.MeetSentinel.Behaviors
{
    /// <summary>
    /// A behavior that supports some keyboard events for a window.
    /// </summary>
    public static class WindowScopedKeyboardBehavior
    {
        /// <summary>
        /// A dependency property that indicates the current ListBox control that can be scrolled by pressing Up and Down.
        /// </summary>
        public static readonly DependencyProperty KeyboardScrollableListBoxProperty = DependencyProperty.RegisterAttached("KeyboardScrollableListBox", typeof(ListBox), typeof(WindowScopedKeyboardBehavior), new PropertyMetadata(OnKeyboardScrollableListBoxPropertyChanged));

        /// <summary>
        /// A dependency property that indicates the key for moving to the previous item.
        /// </summary>
        public static readonly DependencyProperty UpKeyProperty = DependencyProperty.RegisterAttached("UpKey", typeof(Key), typeof(WindowScopedKeyboardBehavior), new PropertyMetadata(Key.Up));
        
        /// <summary>
        /// A dependency property that indicates the key for moving to the next item.
        /// </summary>
        public static readonly DependencyProperty DownKeyProperty = DependencyProperty.RegisterAttached("DownKey", typeof(Key), typeof(WindowScopedKeyboardBehavior), new PropertyMetadata(Key.Down));

        /// <summary>
        /// Gets the dependency property value that indicates the current ListBox control that can be scrolled by pressing Up and Down.
        /// </summary>
        /// <param name="sender">The sender</param>
        /// <returns>The value</returns>
        public static ListBox GetKeyboardScrollableListBox(DependencyObject sender) => (ListBox)sender.GetValue(KeyboardScrollableListBoxProperty);

        /// <summary>
        /// Sets the dependency property value that indicates the current ListBox control that can be scrolled by pressing Up and Down.
        /// </summary>
        /// <param name="sender">The sender</param>
        /// <param name="value">The value</param>
        public static void SetKeyboardScrollableListBox(DependencyObject sender, ListBox value) => sender.SetValue(KeyboardScrollableListBoxProperty, value);

        /// <summary>
        /// Gets the dependency property value that indicates the key for moving to the previous item.
        /// </summary>
        /// <param name="sender">The sender</param>
        /// <returns>The value</returns>
        public static Key GetUpKey(DependencyObject sender) => (Key?)sender?.GetValue(UpKeyProperty) ?? Key.Up;

        /// <summary>
        /// Sets the dependency property value that indicates the key for moving to the previous item.
        /// </summary>
        /// <param name="sender">The sender</param>
        /// <param name="value">The value</param>
        public static void SetUpKey(DependencyObject sender, Key value) => sender?.SetValue(UpKeyProperty, value);

        /// <summary>
        /// Gets the dependency property value that indicates the key for moving to the next item.
        /// </summary>
        /// <param name="sender">The sender</param>
        /// <returns>The value</returns>
        public static Key GetDownKey(DependencyObject sender) => (Key?)sender?.GetValue(DownKeyProperty) ?? Key.Down;

        /// <summary>
        /// Sets the dependency property value that indicates the key for moving to the next item.
        /// </summary>
        /// <param name="sender">The sender</param>
        /// <param name="value">The value</param>
        public static void SetDownKey(DependencyObject sender, Key value) => sender?.SetValue(DownKeyProperty, value);

        private static void OnKeyboardScrollableListBoxPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is Window window)
            {
                if (e.OldValue is ListBox oldListBox)
                {
                    oldListBox.PreviewKeyUp -= OnListBoxPreviewKeyUp;
                }

                if (e.NewValue is ListBox newListBox)
                {
                    window.PreviewKeyDown -= OnWindowPreviewKeyDown;
                    window.PreviewKeyDown += OnWindowPreviewKeyDown;
                    newListBox.PreviewKeyUp += OnListBoxPreviewKeyUp;
                }
            }
        }

        private static void OnWindowPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is Window window && window.GetValue(KeyboardScrollableListBoxProperty) is ListBox listBox && Keyboard.FocusedElement is not TextBoxBase)
            {
                var item = Keyboard.IsKeyDown(GetUpKey(window)) && listBox.SelectedIndex > -1 ? listBox.Items[listBox.SelectedIndex > 0 ? --listBox.SelectedIndex : 0] :
                    Keyboard.IsKeyDown(GetDownKey(window)) && listBox.SelectedIndex < listBox.Items.Count - 1 ? listBox.Items[++listBox.SelectedIndex] : null;

                if (item is not null)
                {
                    listBox.ScrollIntoView(item);
                    e.Handled = true;
                }
            }
        }

        private static void OnListBoxPreviewKeyUp(object sender, KeyEventArgs e)
        {
            // Disables the Up and Down.
            e.Handled = sender is DependencyObject reference && (Keyboard.IsKeyUp(GetUpKey(reference)) || Keyboard.IsKeyUp(GetDownKey(reference)));
        }
    }
}

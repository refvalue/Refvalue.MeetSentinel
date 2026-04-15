using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Refvalue.MeetSentinel.ViewModels;
using Refvalue.MeetSentinel.Views;

namespace Refvalue.MeetSentinel
{
    /// <summary>
    /// Utilities for common dialogs.
    /// </summary>
    public static class CommonDialog
    {
        /// <summary>
        /// Shows a message dialog.
        /// </summary>
        /// <param name="title">The title</param>
        /// <param name="text">The text to show</param>
        /// <param name="cancelVisible">Indicates the visibility of the cancel button</param>
        /// <returns>The dialog result</returns>
        public static bool ShowMessage(string title, string text, bool cancelVisible = false) => Application.Current.Dispatcher.Thread != Thread.CurrentThread ? Application.Current.Dispatcher.Invoke(() => ShowMessageInternal(title, text, cancelVisible)) : ShowMessageInternal(title, text, cancelVisible);

        /// <summary>
        /// Shows a process window.
        /// </summary>
        /// <param name="handler">The process handler</param>
        /// <returns>The dialog result</returns>
        public static bool ShowProcess(Func<Action<string>, bool> handler)
        {
            var viewModel = new ProcessDialogViewModel();
            var dialog = new ProcessDialog()
            {
                DataContext = viewModel,
                Owner = Application.Current.MainWindow
            };

            var innerException = default(Exception);

            // Note: the following code avoids the delay of updating the binding target by modifying the text property on the UI thread.
            dialog.Loaded += async (_, _) =>
            {
                viewModel.DialogSuccess = await Task.Run(() =>
                {
                    // Forwards the exception within the task to the main thread.
                    try
                    {
                        return handler.Invoke(a => Application.Current.Dispatcher.Invoke(() => viewModel.Text = a));
                    }
                    catch (Exception ex)
                    {
                        innerException = ex;

                        return false;
                    }
                });
            };

            var result = dialog.ShowDialog().GetValueOrDefault();

            return innerException is not null ? throw innerException : result;
        }

        /// <summary>
        /// Shows a process window.
        /// </summary>
        /// <param name="handler">The process handler</param>
        public static void ShowProcess(Action<Action<string>> handler)
        {
            ShowProcess(a =>
            {
                handler.Invoke(a);

                return true;
            });
        }

        /// <summary>
        /// Shows a process window with a result.
        /// </summary>
        /// <param name="handler">The process handler</param>
        /// <returns>The result</returns>
        public static TResult? ShowProcessWithResult<TResult>(Func<Action<string>, TResult> handler)
        {
            var result = default(TResult);

            ShowProcess(a => result = handler.Invoke(a));

            return result;
        }

        private static bool ShowMessageInternal(string title, string text, bool cancelVisible)
        {
            var dialog = new MessageDialog()
            {
                DataContext = new MessageDialogViewModel()
                {
                    Text = text,
                    Title = title,
                    IsCancelVisible = cancelVisible
                }
            };

            if (Application.Current.MainWindow != dialog)
            {
                dialog.Owner = Application.Current.MainWindow;
            }

            return dialog.ShowDialog().GetValueOrDefault();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using Microsoft.WindowsAPICodePack.Dialogs;
using Vanara.Extensions.Reflection;
using Vanara.PInvoke;
using static Vanara.PInvoke.User32;

namespace Refvalue.Util
{
    /// <summary>
    /// Common dialogs of Windows.
    /// </summary>
    public static class DialogUtil
    {
        /// <summary>
        /// Shows a progress dialog.
        /// </summary>
        /// <param name="Title">The title</param>
        /// <param name="messageHandler">A handler to notify the progress message</param>
        /// <param name="topmost">Whether to set the window at the topmost level</param>
        public static void ShowProgress(string Title, Action<Action<string>> messageHandler, bool topmost = false)
        {
            using var dialog = new TaskDialog()
            {
                Caption = Title,
                Cancelable = false,
                ProgressBar = new TaskDialogProgressBar() { State = TaskDialogProgressBarState.Marquee },
                StandardButtons = TaskDialogStandardButtons.None,
                OwnerWindowHandle = new WindowInteropHelper(Application.Current.Windows
                    .OfType<Window>()
                    .FirstOrDefault(a => a.IsActive)).Handle
            };

            var innerException = default(Exception);

            dialog.Opened += async (_, _) =>
            {
                try
                {
                    await Task.Run(() => messageHandler.Invoke(a => dialog.Text = a));
                }
                catch (Exception ex)
                {
                    innerException = ex;
                }
                finally
                {
                    dialog.Close();
                }
            };

            if (topmost)
            {
                dialog.Opened += (_, _) =>
                {
                    var handle = (dialog.GetFieldValue<object>("nativeDialog")?.GetFieldValue<nint>("hWndDialog")).GetValueOrDefault();

                    if (handle != nint.Zero)
                    {
                        SetWindowPos(handle, HWND.HWND_TOPMOST, 0, 0, 0, 0, SetWindowPosFlags.SWP_NOSIZE | SetWindowPosFlags.SWP_NOMOVE);
                        ShowWindowAsync(WindowUtil.FindWindowRecursive(handle, "Button"), ShowWindowCommand.SW_HIDE);
                    }
                };
            }

            dialog.Show();

            if (innerException is not null)
            {
                throw innerException;
            }
        }
    }
}

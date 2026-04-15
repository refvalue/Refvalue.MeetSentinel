using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Refvalue.Util
{
    /// <summary>
    /// Provides native methods.
    /// </summary>
    internal static class NativeMethods
    {
        private const int MAX_POSSIBLE_PATH_LENGTH = 32768;

        /// <summary>
        /// Indicates the executable path.
        /// </summary>
        public static string ExecutablePath { get; }

        /// <summary>
        /// Initializes the comctl32.dll controls.
        /// </summary>
        public static void InitComctl32() => InitCommonControls();


        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleFileNameW")]
        private static extern uint GetModuleFileName(IntPtr module, StringBuilder builder, uint size);

        [DllImport("comctl32.dll")]
        private static extern void InitCommonControls();

        /// <summary>
        /// Static initialization.
        /// </summary>
        static NativeMethods()
        {
            var builder = new StringBuilder(MAX_POSSIBLE_PATH_LENGTH);
            var length = GetModuleFileName(IntPtr.Zero, builder, (uint)builder.Capacity);

            ExecutablePath = length == 0 ? string.Empty : builder.ToString();
        }
    }
}

using System;
using System.Runtime.InteropServices;

namespace Refvalue.Util
{
    /// <summary>
    /// Provides native methods.
    /// </summary>
    internal static class NativeMethods
    {
        public const int SHCNE_ASSOCCHANGED = 0x8000000;

        [DllImport("shell32.dll")]
        public static extern void SHChangeNotify(int eventId, uint flags, IntPtr item1, IntPtr item2);


    }
}

using System.Collections.Generic;
using System.Text;
using Vanara.PInvoke;
using static Vanara.PInvoke.User32;

namespace Refvalue.Util
{
    public static class WindowUtil
    {
        public static HWND FindWindowRecursive(HWND parent, string? className = default)
        {
            var result = HWND.NULL;
            var builder = new StringBuilder(1024);
            var windows = new List<HWND>() { parent };

            for (int i = 0; i < windows.Count; i++)
            {
                EnumChildWindows(windows[i], (h, _) =>
                {
                    if (!string.IsNullOrEmpty(className))
                    {
                        var actualSize = (int)RealGetWindowClass(h, builder, (uint)builder.Capacity);

                        if (builder.ToString(0, actualSize).Equals(className))
                        {
                            result = h;

                            return false;
                        }
                    }

                    windows.Add(h);

                    return true;
                }, nint.Zero);
            }

            return result;
        }
    }
}

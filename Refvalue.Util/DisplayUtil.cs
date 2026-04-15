using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Refvalue.Util
{
    /// <summary>
    /// Utilities for display.
    /// </summary>
    public static class DisplayUtil
    {
        /// <summary>
        /// Gets the current transform device.
        /// </summary>
        public static Matrix TransformToDevice => Application.Current.Dispatcher.Thread != Thread.CurrentThread ? Application.Current.Dispatcher.Invoke(GetTransformToDevice) : GetTransformToDevice();

        /// <summary>
        /// Transforms a DPI size to a pixel size.
        /// </summary>
        /// <param name="size">The DPI size</param>
        /// <returns>The pixel size</returns>
        public static Size SizeToPixel(Matrix transformToDevice, Size size) => MathUtil.Floor((Size)transformToDevice.Transform((Vector)size));

        /// <summary>
        /// Transforms a DPI point to a pixel point.
        /// </summary>
        /// <param name="transformToDevice">The transform device</param>
        /// <param name="point">The DPI point</param>
        /// <returns>The pixel point</returns>
        public static Point PointToPixel(Matrix transformToDevice, Point point) => MathUtil.Floor(transformToDevice.Transform(point));

        /// <summary>
        /// Gets the DPI.
        /// </summary>
        /// <returns>The DPI</returns>
        public static Point GetDpi(Matrix transformToDevice) => new Point(transformToDevice.M11 * 96.0, transformToDevice.M22 * 96.0);

        private static Matrix GetTransformToDevice()
        {
            using (var source = new HwndSource(new HwndSourceParameters()))
            {
                return source.CompositionTarget.TransformToDevice;
            }
        }
    }
}

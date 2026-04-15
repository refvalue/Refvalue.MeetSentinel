using System;
using System.Windows;
using System.Windows.Input;

namespace Refvalue.Util
{
    /// <summary>
    /// Math utilities.
    /// </summary>
    public static class MathUtil
    {
        private const double DOUBLE_EPSILON = 0.000001;

        /// <summary>
        /// Calculates the L2 distance between point1 and point2.
        /// </summary>
        /// <param name="point1">The first point</param>
        /// <param name="point2">The second point</param>
        /// <returns>The L2 distance</returns>
        public static double Distance(StylusPoint point1, StylusPoint point2) => Math.Sqrt((point1.X - point2.X) * (point1.X - point2.X) + (point1.Y - point2.Y) * (point1.Y - point2.Y));

        /// <summary>
        /// Calculates the L2 distance between point1 and point2.
        /// </summary>
        /// <param name="point1">The first point</param>
        /// <param name="point2">The second point</param>
        /// <returns>The L2 distance</returns>
        public static double Distance(Point point1, Point point2) => Math.Sqrt((point1.X - point2.X) * (point1.X - point2.X) + (point1.Y - point2.Y) * (point1.Y - point2.Y));

        /// <summary>
        /// Checks whether two double numbers are equal.
        /// </summary>
        /// <param name="left">The left value</param>
        /// <param name="right">The right value</param>
        /// <returns>True if they are equal; otherwise false</returns>
        public static bool Equals(double left, double right) => Math.Abs(left - right) < DOUBLE_EPSILON;

        /// <summary>
        /// Calculates the square length by both the top-left point and the bottom-right point.
        /// </summary>
        /// <param name="topLeft">The top-left point</param>
        /// <param name="bottomRight">The bottom-right point</param>
        /// <returns>The square length</returns>
        public static double GetSquareLength(Point topLeft, Point bottomRight) => Distance(topLeft, bottomRight) / Math.Sqrt(2);

        /// <summary>
        /// Gets the floor of a point.
        /// </summary>
        /// <param name="point">The point</param>
        /// <returns>The floored point</returns>
        public static Point Floor(Point point) => new Point(Math.Floor(point.X), Math.Floor(point.Y));

        /// <summary>
        /// Gets the floor of a size.
        /// </summary>
        /// <param name="size">The size</param>
        /// <returns>The floored size</returns>
        public static Size Floor(Size size) => new Size(Math.Floor(size.Width), Math.Floor(size.Height));

        /// <summary>
        /// Gets the ceiling of a point.
        /// </summary>
        /// <param name="point">The point</param>
        /// <returns>The ceilinged point</returns>
        public static Point Ceiling(Point point) => new Point(Math.Ceiling(point.X), Math.Ceiling(point.Y));

        /// <summary>
        /// Gets the ceiling of a size.
        /// </summary>
        /// <param name="size">The size</param>
        /// <returns>The ceilinged size</returns>
        public static Size Ceiling(Size size) => new Size(Math.Ceiling(size.Width), Math.Ceiling(size.Height));

        /// <summary>
        /// Gets the round number of a point.
        /// </summary>
        /// <param name="point">The point</param>
        /// <returns>The round point</returns>
        public static Point Round(Point point) => new Point(Math.Round(point.X), Math.Round(point.Y));

        /// <summary>
        /// Gets the round number of a size.
        /// </summary>
        /// <param name="size">The size</param>
        /// <returns>The round size</returns>
        public static Size Round(Size size) => new Size(Math.Round(size.Width), Math.Round(size.Height));
    }
}

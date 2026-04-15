using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Refvalue.MeetSentinel.Converters
{
    /// <summary>
    /// Defines the items the converter outputs.
    /// </summary>
    public enum BitmapSourceToSizeConverterType
    {
        Width,
        Height
    }

    /// <summary>
    /// Converts a BitmapSource to a specified size.
    /// </summary>
    public class BitmapSourceToSizeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is BitmapSource source && parameter is BitmapSourceToSizeConverterType type)
            {
                return type == BitmapSourceToSizeConverterType.Width ? source.Width : source.Height;
            }

            return DependencyProperty.UnsetValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}

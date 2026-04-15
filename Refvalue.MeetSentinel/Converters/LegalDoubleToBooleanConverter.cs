using System;
using System.Globalization;
using System.Windows.Data;

namespace Refvalue.MeetSentinel.Converters
{
    /// <summary>
    /// Converts a legal double floating number to a boolean.
    /// </summary>
    public class LegalDoubleToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => double.TryParse(value?.ToString() ?? string.Empty, out var result);

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}

using System;
using System.Globalization;
using System.Windows.Data;

namespace Refvalue.MeetSentinel.Converters
{
    /// <summary>
    /// Returns true if the value is non-null; otherwise false.
    /// </summary>
    public class NonNullToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is not null;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}

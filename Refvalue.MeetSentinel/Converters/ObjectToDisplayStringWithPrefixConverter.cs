using System;
using System.Globalization;
using System.Windows.Data;

namespace Refvalue.MeetSentinel.Converters
{
    /// <summary>
    /// Converts an object to a display string with a user-specified prefix.
    /// </summary>
    public class ObjectToDisplayStringWithPrefixConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => $"{parameter}{value}";

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}

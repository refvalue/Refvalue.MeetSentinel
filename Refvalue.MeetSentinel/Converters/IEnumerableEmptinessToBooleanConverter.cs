using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace Refvalue.MeetSentinel.Converters
{
    /// <summary>
    /// Returns true if the input IEnumerable is empty; otherwise false.
    /// </summary>
    public class IEnumerableEmptinessToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is IEnumerable enumerable ? !enumerable.OfType<object>().Any() : default;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}

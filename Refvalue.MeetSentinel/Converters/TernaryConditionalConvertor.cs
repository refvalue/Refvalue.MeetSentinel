using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace Refvalue.MeetSentinel.Converters
{
    /// <summary>
    /// Acts like a ternary conditional operator.
    /// </summary>
    public class TernaryConditionalConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool condition && parameter is IEnumerable enumerable) {
                return (condition ? enumerable.OfType<object>().FirstOrDefault() : enumerable.OfType<object>().LastOrDefault()) ?? Binding.DoNothing;
            }

            return Binding.DoNothing;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}

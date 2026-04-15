using System;
using System.Globalization;
using System.Windows.Data;
using Refvalue.Util;

namespace Refvalue.MeetSentinel.Converters
{
    public class ContextualEventArgsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is EventArgs args)
            {
                return new ContextualEventArgs(args, parameter);
            }

            return Binding.DoNothing;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}

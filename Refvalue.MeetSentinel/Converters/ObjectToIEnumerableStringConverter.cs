using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Data;
using Refvalue.Util;

namespace Refvalue.MeetSentinel.Converters
{
    /// <summary>
    /// Queries an object as a key within a given dictionary and returns the corresponding IEnumerable&lt;string&gt;.
    /// </summary>
    public class ObjectToIEnumerableStringConverter : IMultiValueConverter
    {
        private static readonly Dictionary<Type, Func<object, object, IEnumerable<string>>> _cache = new();

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2 || values.Any(a => a is null))
            {
                return Array.Empty<string>();
            }

            var keyType = values[0].GetType();
            var dictType = values[1].GetType();

            if (!_cache.TryGetValue(dictType, out var handler) && dictType.IsDerivedFromGenericTypeDefinition(typeof(IDictionary<,>)) && dictType.GenericTypeArguments[0] == keyType && dictType.GenericTypeArguments[1].IsAssignableTo(typeof(IEnumerable<string>)))
            {
                var parameterKey = Expression.Parameter(typeof(object));
                var parameterDictionary = Expression.Parameter(typeof(object));
                var localValue = Expression.Variable(dictType.GenericTypeArguments[1]);
                var key = Expression.Convert(parameterKey, keyType);
                var dictionary = Expression.Convert(parameterDictionary, dictType);
                var tryGetValue = Expression.Call(dictionary, nameof(IDictionary<object, object>.TryGetValue), default, key, localValue);
                var finalValue = Expression.Condition(tryGetValue, Expression.Convert(localValue, typeof(IEnumerable<string>)), Expression.Convert(Expression.Constant(Array.Empty<string>()), typeof(IEnumerable<string>)));
                var block = Expression.Block(typeof(IEnumerable<string>), [localValue], key, dictionary, tryGetValue, finalValue);
                var lambda = Expression.Lambda<Func<object, object, IEnumerable<string>>>(block, parameterKey, parameterDictionary);

                handler = lambda.Compile();
                _cache.Add(dictType, handler);
            }

            return handler?.Invoke(values[0], values[1]) ?? Array.Empty<string>();
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Refvalue.Util
{
    /// <summary>
    /// Extensions for System.Object.
    /// </summary>
    public static class ObjectExtensions
    {
        private static ConcurrentDictionary<CombinedKey<Type, Type>, Action<object, object>> _cache = new();

        /// <summary>
        /// Converts an object to another object with all corresponding public properties copied.
        /// </summary>
        /// <typeparam name="T">The type of another object</typeparam>
        /// <param name="obj">The object</param>
        /// <returns>The another object</returns>
        public static T ConvertTo<T>(this object obj) where T : new()
        {
            if (obj is null)
            {
                throw new ArgumentNullException(nameof(obj));
            }

            var result = new T();

            obj.AssignPublicProperties(result);

            return result;
        }

        /// <summary>
        /// Converts an object to another object with all corresponding public properties copied.
        /// </summary>
        /// <typeparam name="T">The type of another object</typeparam>
        /// <param name="obj">The object</param>
        /// <returns>The another object</returns>
        public static object? ConvertTo(this object obj, Type type)
        {
            if (obj is null)
            {
                throw new ArgumentNullException(nameof(obj));
            }

            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            var result = Activator.CreateInstance(type);

            obj.AssignPublicProperties(result);

            return result;
        }

        /// <summary>
        /// Assignes the public properties of an object to those of another object. Only the properties with the same name and convertible types are accepted.
        /// </summary>
        /// <param name="source">The source object</param>
        /// <param name="destination">The destination object</param>
        public static void AssignPublicProperties(this object? source, object? destination)
        {
            if (!(source?.GetType() is Type sourceType) || !(destination?.GetType() is Type destinationType))
            {
                return;
            }

            var handler = new Func<Action<object, object>>(() =>
            {
                if (_cache.TryGetValue(new CombinedKey<Type, Type>(sourceType, destinationType), out var handler))
                {
                    return handler;
                }

                var expressions = new List<Expression>();
                var parameterSource = Expression.Parameter(typeof(object));
                var parameterDestination = Expression.Parameter(typeof(object));
                
                foreach (var (key, value) in sourceType.JoinPublicProperties(destinationType))
                {
                    var propertySource = Expression.Property(Expression.Convert(parameterSource, sourceType), key.Name);
                    var propertyDestination = Expression.Property(Expression.Convert(parameterDestination, destinationType), value.Name);
                    var assignment = Expression.Assign(propertyDestination, propertySource);

                    expressions.Add(assignment);
                }

                var block = Expression.Block(expressions);
                var lambda = Expression.Lambda<Action<object, object>>(block, parameterSource, parameterDestination);

                return _cache.AddOrUpdate(new CombinedKey<Type, Type>(sourceType, destinationType), lambda.Compile(), (a, b) => b);
            })();

            handler.Invoke(source, destination);
        }
    }
}

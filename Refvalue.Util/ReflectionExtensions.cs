using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Refvalue.Util
{
    /// <summary>
    /// Extensions for reflections.
    /// </summary>
    public static class ReflectionExtensions
    {
        /// <summary>
        /// Checks whether a type is derived from a generic type definiton.
        /// </summary>
        /// <param name="type">The type</param>
        /// <param name="definition">The generic type definiton</param>
        /// <returns>True if the type is derived from the definition; otherwise false</returns>
        public static bool IsDerivedFromGenericTypeDefinition(this Type? type, Type? definition)
        {
            if (type is null || !(definition?.IsGenericTypeDefinition ?? default))
            {
                return false;
            }

            for (; type is not null; type = type.BaseType)
            {
                if (type.IsGenericType && type.GetGenericTypeDefinition() == definition)
                {
                    return true;
                }

                if (definition!.IsInterface && type.GetInterfaces().Any(a => a.IsGenericType && a.GetGenericTypeDefinition() == definition))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Joins the public properties of one type with those of another.
        /// </summary>
        /// <param name="source">The source type</param>
        /// <param name="destination">The destination type</param>
        /// <returns>A System.Collections.Generic.IEnumerable`1 that contains pairs of properties</returns>
        public static IEnumerable<(PropertyInfo source, PropertyInfo destination)> JoinPublicProperties(this Type source, Type destination)
        {
            if (source is null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (destination is null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            return source
                  .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                  .Join(destination.GetProperties(BindingFlags.Public | BindingFlags.Instance), a => a.Name, a => a.Name, (a, b) => (source: a, destination: b))
                  .Where((a, b) => a.source.PropertyType.IsAssignableTo(a.destination.PropertyType));
        }
    }
}

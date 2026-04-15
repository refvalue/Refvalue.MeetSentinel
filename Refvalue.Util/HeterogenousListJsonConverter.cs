using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Refvalue.Util
{
    /// <summary>
    /// A JSON converter that supports heterogenous serialization and deserialization.
    /// </summary>
    /// <typeparam name="T">The abstract type or interface</typeparam>
    /// <typeparam name="TList">A type that can be converted to IList&lt;T&gt;</typeparam>
    public class HeterogenousListJsonConverter<T, TList> : JsonConverter<TList>
        where T : class
        where TList : IList<T>, new()
    {
        private Dictionary<string, Type> _bindings;
        private Dictionary<Type, string> _reverseBindings;

        /// <summary>
        /// Creates an instance.
        /// </summary>
        /// <param name="bindings">The type bindings</param>
        public HeterogenousListJsonConverter(params (string key, Type type)[] bindings)
        {
            _bindings = bindings.ToDictionary(a => a.key, a => a.type);
            _reverseBindings = bindings.ToDictionary(a => a.type, a => a.key);
        }

        public override bool CanConvert(Type typeToConvert) => typeof(TList).IsAssignableFrom(typeToConvert);

        public override TList Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            ValidateToken(ref reader, JsonTokenType.StartArray);

            var result = new TList();
            
            for (reader.Read(); reader.TokenType == JsonTokenType.StartObject; reader.Read())
            {
                var key = ReadStringOfToken(ref reader, JsonTokenType.PropertyName);
                var value = _bindings.TryGetValue(key, out var type) ? (T?)JsonSerializer.Deserialize(ref reader, type, options) : throw new JsonException($"Unknown type key \"{key}\".");

                if (value is not null)
                {
                    result.Add(value);
                    reader.Read();
                }
            }

            ValidateToken(ref reader, JsonTokenType.EndArray);

            return result;
        }

        public override void Write(Utf8JsonWriter writer, TList value, JsonSerializerOptions options)
        {
            if (value is null)
            {
                throw new JsonException($"The value to write must be non-null.");
            }

            writer.WriteStartArray();

            foreach (var item in value)
            {   
                var type = item.GetType();

                if (!_reverseBindings.TryGetValue(type, out var key))
                {
                    throw new JsonException($"Unknown type \"{type}\".");
                }

                writer.WriteStartObject();
                writer.WritePropertyName(key);
                JsonSerializer.Serialize(writer, item, type, options);
                writer.WriteEndObject();
            }

            writer.WriteEndArray();
        }

        private static void ValidateToken(ref Utf8JsonReader reader, JsonTokenType token)
        {
            if (reader.TokenType != token)
            {
                throw new JsonException($"Invalid token {reader.TokenType} but excepted {token}.");
            }
        }

        private static void ReadToken(ref Utf8JsonReader reader, JsonTokenType token)
        {
            reader.Read();
            ValidateToken(ref reader, token);
        }

        private static string ReadStringOfToken(ref Utf8JsonReader reader, JsonTokenType token)
        {
            ReadToken(ref reader, token);

            return reader.GetString() ?? string.Empty;
        }
    }
}

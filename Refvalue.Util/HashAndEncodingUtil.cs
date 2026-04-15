using System;
using System.Security.Cryptography;
using System.Text;

namespace Refvalue.Util
{
    /// <summary>
    /// Utilities for hash and encoding.
    /// </summary>
    public static class HashAndEncodingUtil
    {
        /// <summary>
        /// Computes SHA-512 hash.
        /// </summary>
        /// <param name="text">The text</param>
        /// <returns>The SHA-512 hash</returns>
        public static string GetSHA512(string text)
        {
            using (var hash = SHA512.Create())
            {
                var result = hash.ComputeHash(CommonEncoding.DefaultEncoding.GetBytes(text));

                return BitConverter.ToString(result);
            }
        }

        /// <summary>
        /// Encodes the data to a base64 string.
        /// </summary>
        /// <param name="buffer">The data</param>
        /// <returns>The base64 string</returns>
        public static string ToBase64(byte[] buffer)
        {
            return Convert.ToBase64String(buffer, Base64FormattingOptions.None);
        }

        /// <summary>
        /// Encodes the data to a base64 string.
        /// </summary>
        /// <param name="buffer">The data</param>
        /// <param name="index">The start index</param>
        /// <param name="length">The length</param>
        /// <returns>The base64 string</returns>
        public static string ToBase64(byte[] buffer, int index, int length)
        {
            return Convert.ToBase64String(buffer, index, length, Base64FormattingOptions.None);
        }

        /// <summary>
        /// Decodes a base64 string.
        /// </summary>
        /// <param name="text">The base64 string</param>
        /// <returns>The decoded data</returns>
        public static byte[] Base64ToBytes(string text)
        {
            return Convert.FromBase64String(text);
        }

        /// <summary>
        /// Encodes a piece of text to a base64 string.
        /// </summary>
        /// <param name="text">The text</param>
        /// <returns>The base64 string</returns>
        public static string ToBase64(string text)
        {
            return ToBase64(text, CommonEncoding.DefaultEncoding);
        }

        /// <summary>
        /// Decodes a base64 string.
        /// </summary>
        /// <param name="text">The base64 string</param>
        /// <returns>The decoded text</returns>
        public static string Base64ToString(string text)
        {
            return Base64ToString(text, CommonEncoding.DefaultEncoding);
        }

        /// <summary>
        /// Encodes a piece of text to a base64 string.
        /// </summary>
        /// <param name="text">The text</param>
        /// <param name="encoding">The text encoding</param>
        /// <returns>The base64 string</returns>
        public static string ToBase64(string text, Encoding encoding)
        {
            if (encoding is null)
            {
                throw new ArgumentNullException(nameof(encoding));
            }

            return string.IsNullOrEmpty(text) ? string.Empty : Convert.ToBase64String(encoding.GetBytes(text), Base64FormattingOptions.None);
        }

        /// <summary>
        /// Decodes a base64 string.
        /// </summary>
        /// <param name="text">The base64 string</param>
        /// <param name="encoding">The text encoding</param>
        /// <returns>The decoded text</returns>
        public static string Base64ToString(string text, Encoding encoding)
        {
            if (encoding is null)
            {
                throw new ArgumentNullException(nameof(encoding));
            }

            return string.IsNullOrEmpty(text) ? string.Empty : encoding.GetString(Convert.FromBase64String(text));
        }
    }
}

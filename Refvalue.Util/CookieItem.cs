using System;

namespace Refvalue.Util
{
    /// <summary>
    /// A cookie item for browsers.
    /// </summary>
    public class CookieItem
    {
        /// <summary>
        /// The name of the cookie.
        /// </summary>
        public required string Name {  get; set; }

        /// <summary>
        /// The value of the cookie.
        /// </summary>
        public required string Value { get; set; }

        /// <summary>
        /// The domain of the cookie.
        /// </summary>
        public required string Domain { get; set; }

        /// <summary>
        /// The path of the cookie.
        /// </summary>
        public required string Path { get; set; }

        /// <summary>
        /// The expiration date and time for the cookie.
        /// </summary>
        public DateTime? Expires { get; set; }
    }
}

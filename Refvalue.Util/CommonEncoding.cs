using System.Text;

namespace Refvalue.Util
{
    /// <summary>
    /// Common text encoding.
    /// </summary>
    public static class CommonEncoding
    {
        /// <summary>
        /// Indicates the default encoding.
        /// </summary>
        public static Encoding DefaultEncoding { get; }

        /// <summary>
        /// Static initialization.
        /// </summary>
        static CommonEncoding()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            DefaultEncoding = Encoding.GetEncoding("GBK");
        }
    }
}

using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace Refvalue.Util
{
    /// <summary>
    /// Utilities for images.
    /// </summary>
    public static class ImageUtil
    {
        /// <summary>
        /// The default decoded pixel width.
        /// </summary>
        public const int DefaultDecodePixelWidth = 160;

        /// <summary>
        /// The default decoded pixel height.
        /// </summary>
        public const int DefaultDecodePixelHeight = 120;

        /// <summary>
        /// The default DPI along X.
        /// </summary>
        public const double DefaultBitmapDpiX = 96.0;

        /// <summary>
        /// The default DPI along Y.
        /// </summary>
        public const double DefaultBitmapDpiY = 96.0;

        /// <summary>
        /// Creates a bitmap with the default DPI.
        /// </summary>
        /// <param name="uri">The URI</param>
        /// <returns>The bitmap</returns>
        public static BitmapSource CreateBitmapWithDefaultDpi(Uri uri)
        {
            var source = BitmapFrame.Create(uri);
            int stride = source.PixelWidth * 4;
            var bytes = new byte[stride * source.PixelHeight];

            source.CopyPixels(bytes, stride, 0);

            return BitmapSource.Create(source.PixelWidth, source.PixelHeight, DefaultBitmapDpiX, DefaultBitmapDpiY, source.Format, source.Palette, bytes, stride);
        }

        /// <summary>
        /// Creates a thumbnail from a bitmap source.
        /// </summary>
        /// <param name="source">The bitmap source</param>
        /// <param name="decodePixelWidth">The pixel width of which the decoder outputs</param>
        /// <param name="decodePixelHeight">The pixel height of which the decoder outputs</param>
        /// <returns>The thumbnail</returns>
        public static BitmapImage CreateThumbnail(BitmapSource source, int decodePixelWidth = DefaultDecodePixelWidth, int decodePixelHeight = DefaultDecodePixelHeight)
        {
            var bitmap = new BitmapImage();
            var encoder = new JpegBitmapEncoder();
            using var stream = new MemoryStream();

            // Encodes the source to a stream.
            encoder.Frames.Add(BitmapFrame.Create(source));
            encoder.Save(stream);
            stream.Seek(0, SeekOrigin.Begin);

            return CreateThumbnailInternal(stream, decodePixelWidth, decodePixelHeight);
        }

        /// <summary>
        /// Creates a thumbnail from a URI source.
        /// </summary>
        /// <param name="source">The URI source</param>
        /// <param name="decodePixelWidth">The pixel width of which the decoder outputs</param>
        /// <param name="decodePixelHeight">The pixel height of which the decoder outputs</param>
        /// <returns>The thumbnail</returns>
        public static BitmapImage CreateThumbnail(Uri source, int decodePixelWidth = DefaultDecodePixelWidth, int decodePixelHeight = DefaultDecodePixelHeight) => CreateThumbnailInternal(source, decodePixelWidth, decodePixelHeight);

        private static BitmapImage CreateThumbnailInternal(object uriOrStreamSource, int decodePixelWidth, int decodePixelHeight)
        {
            var uriSource = uriOrStreamSource as Uri;
            var streamSource = uriOrStreamSource as Stream;

            if (uriSource is null && streamSource is null)
            {
                throw new ArgumentNullException(nameof(uriOrStreamSource));
            }

            var bitmap = new BitmapImage();

            bitmap.BeginInit();
            bitmap.DecodePixelWidth = decodePixelWidth;
            bitmap.DecodePixelHeight = decodePixelHeight;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;

            if (uriSource is not null)
            {
                bitmap.UriSource = uriSource;
            }
            else
            {
                bitmap.StreamSource = streamSource;
            }

            bitmap.EndInit();

            // Allows the image to be accessible by the UI thread.
            bitmap.Freeze();

            return bitmap;
        }
    }
}

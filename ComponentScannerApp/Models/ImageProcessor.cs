using SkiaSharp;

namespace ComponentScannerApp.Models
{
    public class ImageProcessor
    {
        public static byte[]? CropImage(byte[] imageBytes, double selectorX, double selectorY,
            double selectorWidth, double selectorHeight,
            double imgOffsetX, double imgOffsetY,
            double imgDisplayWidth, double imgDisplayHeight)
        {
            if (imageBytes == null) return null;

            try
            {
                using var original = SKBitmap.Decode(imageBytes);
                if (original == null) return null;

                // selector position to image pixel coordinates
                double scaleX = original.Width / imgDisplayWidth;
                double scaleY = original.Height / imgDisplayHeight;

                // adjust selector position to account for offset
                double selectorXInImage = (selectorX - imgOffsetX) * scaleX;
                double selectorYInImage = (selectorY - imgOffsetY) * scaleY;

                int cropX = (int)Math.Round(selectorXInImage);
                int cropY = (int)Math.Round(selectorYInImage);
                int cropWidth = (int)Math.Round(selectorWidth * scaleX);
                int cropHeight = (int)Math.Round(selectorHeight * scaleY);

                // crop rectangle to image bounds
                cropX = Math.Max(0, Math.Min(cropX, original.Width - cropWidth));
                cropY = Math.Max(0, Math.Min(cropY, original.Height - cropHeight));

                var cropRect = new SKRectI(cropX, cropY, cropX + cropWidth, cropY + cropHeight);

                using var cropped = new SKBitmap(cropWidth, cropHeight);
                using (var canvas = new SKCanvas(cropped))
                {
                    canvas.DrawBitmap(original, cropRect, new SKRect(0, 0, cropWidth, cropHeight));
                }

                using var outputStream = new MemoryStream();
                cropped.Encode(outputStream, SKEncodedImageFormat.Jpeg, 100);
                return outputStream.ToArray();
            }
            catch
            {
                return null;
            }
        }

        public static async Task<byte[]?> LoadImageBytesAsync(Stream stream)
        {
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            return ms.ToArray();
        }
    }
}
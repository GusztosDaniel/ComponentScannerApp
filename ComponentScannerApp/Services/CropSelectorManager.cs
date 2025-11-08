using ComponentScannerApp.Models;
using SkiaSharp;

namespace ComponentScannerApp.Services
{
    public class CropSelectorManager
    {
        // Meglévő property-k
        public double SelectorX { get; set; }
        public double SelectorY { get; set; }
        public double SelectorWidth { get; set; } = 100;
        public double SelectorHeight { get; set; } = 100;
        public bool IsVisible { get; set; }

        private double _initialSelectorX;
        private double _initialSelectorY;
        private double _initialSelectorWidth = 100;
        private double _initialSelectorHeight = 100;
        private bool _isResizing;

        public double ImageDisplayWidth { get; set; }
        public double ImageDisplayHeight { get; set; }

        public Thickness GetMargin() => new Thickness(SelectorX, SelectorY, 0, 0);

        public void ShowSelector()
        {
            if (!IsVisible)
            {
                SelectorX = 0;
                SelectorY = 0;
                SelectorWidth = 100;
                SelectorHeight = 100;
                IsVisible = true;
            }
        }

        public void HideSelector()
        {
            IsVisible = false;
        }

        public void StartDrag()
        {
            _initialSelectorX = SelectorX;
            _initialSelectorY = SelectorY;
        }

        public void UpdateDragPosition(double totalX, double totalY, double containerWidth, double containerHeight)
        {
            var newX = _initialSelectorX + totalX;
            var newY = _initialSelectorY + totalY;

            newX = Math.Max(0, Math.Min(newX, containerWidth - SelectorWidth));
            newY = Math.Max(0, Math.Min(newY, containerHeight - SelectorHeight));

            SelectorX = newX;
            SelectorY = newY;
        }
        public void StartResize()
        {
            _isResizing = true;
            _initialSelectorWidth = SelectorWidth;
            _initialSelectorHeight = SelectorHeight;
        }

        public void UpdateResizeSize(double totalX, double totalY, double containerWidth, double containerHeight)
        {
            double newWidth = Math.Max(50, Math.Min(_initialSelectorWidth + totalX, containerWidth - SelectorX));
            double newHeight = Math.Max(50, Math.Min(_initialSelectorHeight + totalY, containerHeight - SelectorY));

            SelectorWidth = newWidth;
            SelectorHeight = newHeight;
        }

        public void EndResize()
        {
            _isResizing = false;
        }

        public bool IsResizing => _isResizing;

        public void UpdateImageSize(double width, double height)
        {
            ImageDisplayWidth = width;
            ImageDisplayHeight = height;
        }

        // AspectFit calculations
        public (double imgX, double imgY, double imgWidth, double imgHeight) GetImageSelector(SKBitmap original)
        {
            double containerWidth = ImageDisplayWidth;
            double containerHeight = ImageDisplayHeight;
            double imgWidth = original.Width;
            double imgHeight = original.Height;

            double scale = Math.Min(containerWidth / imgWidth, containerHeight / imgHeight);

            double displayedWidth = imgWidth * scale;
            double displayedHeight = imgHeight * scale;

            double offsetX = (containerWidth - displayedWidth) / 2;
            double offsetY = (containerHeight - displayedHeight) / 2;

            return (offsetX, offsetY, displayedWidth, displayedHeight);
        }

        public byte[]? Crop(byte[] imageBytes)
        {
            if (imageBytes == null) return null;

            using var original = SKBitmap.Decode(imageBytes);
            if (original == null) return null;

            var (imgOffsetX, imgOffsetY, imgDisplayWidth, imgDisplayHeight) = GetImageSelector(original);

            return ImageProcessor.CropImage(
                imageBytes,
                SelectorX,
                SelectorY,
                SelectorWidth,
                SelectorHeight,
                imgOffsetX,
                imgOffsetY,
                imgDisplayWidth,
                imgDisplayHeight
            );
        }

        public void Reset()
        {
            SelectorX = 0;
            SelectorY = 0;
            SelectorWidth = 100;
            SelectorHeight = 100;
            IsVisible = false;
        }
    }
}
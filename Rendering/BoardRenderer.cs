using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GameOfLife.Rendering
{
    public sealed class BoardRenderer
    {
        public int CellSize { get; set; } = 6;
        public string Shape { get; set; } = "Square";
        public Color CellColor { get; set; } = Colors.Lime;

        public BitmapSource RenderBitmap(int width, int height, IReadOnlyCollection<(int x, int y)> alive)
        {
            int pixelSize = CellSize;
            int bmpWidth = width * pixelSize;
            int bmpHeight = height * pixelSize;

            var backgroundColor = Colors.White;
            var palette = new BitmapPalette(new List<Color> { backgroundColor, CellColor });

            const byte cellIndex = 1;

            const double dpi = 96;
            var pixelFormat = PixelFormats.Indexed8;
            int stride = bmpWidth;
            byte[] pixels = new byte[bmpHeight * stride];

            foreach (var (x, y) in alive)
            {
                int startX = x * pixelSize;
                int startY = y * pixelSize;
                for (int py = 0; py < pixelSize; py++)
                {
                    for (int px = 0; px < pixelSize; px++)
                    {
                        if (Shape == "Circle")
                        {
                            double cx = px - pixelSize / 2.0 + 0.5;
                            double cy = py - pixelSize / 2.0 + 0.5;
                            double r = pixelSize / 2.0;
                            if (cx * cx + cy * cy > r * r) continue;
                        }
                        SetPixel(pixels, startX + px, startY + py, stride, cellIndex);
                    }
                }
            }

            return BitmapSource.Create(bmpWidth, bmpHeight, dpi, dpi, pixelFormat, palette, pixels, stride);
        }

        private void SetPixel(byte[] pixels, int x, int y, int stride, byte colorIndex)
        {
            pixels[y * stride + x] = colorIndex;
        }
    }
}
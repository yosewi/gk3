using FastBitmapLib;

namespace gk3.Features.Histogram
{
    // Histogramy kanałów R, G i B: ile pikseli ma daną wartość 0..255.
    public sealed class ColorHistogram
    {
        public const int Size = 256;

        public int[] Red { get; } = new int[Size];
        public int[] Green { get; } = new int[Size];
        public int[] Blue { get; } = new int[Size];

        // Liczy wszystkie trzy histogramy w jednym przebiegu po pikselach.
        public static ColorHistogram Compute(Bitmap image)
        {
            ColorHistogram histogram = new ColorHistogram();

            using FastBitmap pixels = image.FastLock();
            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    int argb = pixels.GetPixelInt(x, y);
                    histogram.Red[(argb >> 16) & 0xFF]++;
                    histogram.Green[(argb >> 8) & 0xFF]++;
                    histogram.Blue[argb & 0xFF]++;
                }
            }

            return histogram;
        }
    }
}

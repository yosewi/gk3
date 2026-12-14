using FastBitmapLib;

namespace gk3.Features.Filters
{
    // Funkcja przekształcenia f: [0..255] -> [0..255] zapisana jako tablica 256 wartości (tzw. LUT, lookup table).
    // Ta sama tablica jest stosowana do kanałów R, G i B.
    public sealed class TransformTable
    {
        public const int Size = 256;

        private readonly byte[] _values;

        public TransformTable(byte[] values)
        {
            _values = values;
        }

        public byte this[int input] => _values[input];

        // Tworzy tablicę z dowolnej funkcji, obcinając wynik do przedziału 0..255.
        public static TransformTable FromFunction(Func<double, double> function)
        {
            byte[] values = new byte[Size];
            for (int x = 0; x < Size; x++)
            {
                values[x] = ClampToByte(function(x));
            }

            return new TransformTable(values);
        }

        public static byte ClampToByte(double value)
        {
            return (byte)Math.Round(Math.Clamp(value, 0, 255));
        }

        // Przekształca jeden piksel zapisany jako int w formacie ARGB.
        public int ApplyToPixel(int argb)
        {
            int a = (argb >> 24) & 0xFF;
            int r = _values[(argb >> 16) & 0xFF];
            int g = _values[(argb >> 8) & 0xFF];
            int b = _values[argb & 0xFF];

            return (a << 24) | (r << 16) | (g << 8) | b;
        }

        // Każdy piksel celu = f(piksel źródła).
        public void ApplyToImage(Bitmap source, Bitmap target)
        {
            using FastBitmap sourcePixels = source.FastLock();
            using FastBitmap targetPixels = target.FastLock();

            for (int y = 0; y < source.Height; y++)
            {
                for (int x = 0; x < source.Width; x++)
                {
                    targetPixels.SetPixel(x, y, ApplyToPixel(sourcePixels.GetPixelInt(x, y)));
                }
            }
        }
    }
}

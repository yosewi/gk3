using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace gk3.Features.Imaging
{
    // Edytowany obraz: nietknięty oryginał z pliku oraz kopia, którą zmieniają filtry.
    // Filtry zawsze czytają z oryginału i piszą do kopii, więc się nie kumulują.
    public sealed class EditedImage
    {
        public Bitmap? Original { get; private set; }
        public Bitmap? Current { get; private set; }

        public bool IsLoaded => Original != null;

        // Obraz większy niż maxSize zmniejszamy proporcjonalnie, żeby mieścił się w oknie bez przewijania.
        public void Load(string path, Size maxSize)
        {
            // Kopiujemy do formatu 32bpp ARGB (z nim pracuje FastBitmapLib).
            // Dzięki kopii plik nie zostaje zablokowany na dysku.
            Bitmap loaded;
            using (Bitmap fromFile = new Bitmap(path))
            {
                double scale = Math.Min(1, Math.Min((double)maxSize.Width / fromFile.Width, (double)maxSize.Height / fromFile.Height));
                int width = Math.Max(1, (int)Math.Round(fromFile.Width * scale));
                int height = Math.Max(1, (int)Math.Round(fromFile.Height * scale));

                loaded = new Bitmap(width, height, PixelFormat.Format32bppArgb);
                using Graphics g = Graphics.FromImage(loaded);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(fromFile, 0, 0, width, height);
            }

            SetImage(loaded);
        }

        // Ustawia nowy obraz. Bitmapa musi być w formacie 32bpp ARGB.
        public void SetImage(Bitmap image)
        {
            Original?.Dispose();
            Current?.Dispose();
            Original = image;
            Current = new Bitmap(Original);
        }

        public void Save(string path)
        {
            ImageFormat format = Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => ImageFormat.Jpeg,
                ".bmp" => ImageFormat.Bmp,
                _ => ImageFormat.Png
            };
            Current?.Save(path, format);
        }

        // Przywraca obraz do stanu z pliku.
        public void Reset()
        {
            if (Original == null)
                return;

            Current?.Dispose();
            Current = new Bitmap(Original);
        }
    }
}

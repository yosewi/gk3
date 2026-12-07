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

        public void Load(string path)
        {
            // Kopiujemy do formatu 32bpp ARGB (z nim pracuje FastBitmapLib).
            // Dzięki kopii plik nie zostaje zablokowany na dysku.
            Bitmap loaded;
            using (Bitmap fromFile = new Bitmap(path))
            {
                loaded = new Bitmap(fromFile.Width, fromFile.Height, PixelFormat.Format32bppArgb);
                using Graphics g = Graphics.FromImage(loaded);
                g.DrawImage(fromFile, 0, 0, fromFile.Width, fromFile.Height);
            }

            Original?.Dispose();
            Current?.Dispose();
            Original = loaded;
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

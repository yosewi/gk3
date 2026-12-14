using FastBitmapLib;
using gk3.Features.Filters;
using gk3.Features.Imaging;

namespace gk3.Features.Brush
{
    // Pędzel kołowy: przekształca piksele w kole wokół kursora.
    // Wartość zawsze liczymy z oryginału, więc wielokrotne przejście po tym samym miejscu
    // nie nakłada filtra kilka razy.
    public sealed class CircularBrush
    {
        private TransformTable? _table;
        private Point _lastPosition;

        public int Radius { get; set; } = 50;

        public bool IsPainting => _table != null;

        // Tablicę dostajemy raz na początku pociągnięcia, a nie przy każdym ruchu myszy.
        public void StartStroke(EditedImage image, Point position, TransformTable table)
        {
            _table = table;
            _lastPosition = position;
            PaintLine(image, position, position, skipStart: false);
        }

        public void ContinueStroke(EditedImage image, Point position)
        {
            if (!IsPainting)
                return;

            PaintLine(image, _lastPosition, position, skipStart: true);
            _lastPosition = position;
        }

        public void EndStroke()
        {
            _table = null;
        }

        // Obrys pędzla nad obrazem (czarny i biały, żeby był widoczny na każdym tle).
        public void DrawOutline(Graphics g, Point center)
        {
            int size = 2 * Radius;
            g.DrawEllipse(Pens.Black, center.X - Radius, center.Y - Radius, size, size);
            g.DrawEllipse(Pens.White, center.X - Radius + 1, center.Y - Radius + 1, size - 2, size - 2);
        }

        // Ruch myszy od from do to maluje wszystkie piksele w odległości ≤ R od tego odcinka,
        // więc przy szybkim ruchu ślad nie ma dziur.
        // Koło wokół from zostało pomalowane poprzednim ruchem, więc przy kontynuacji je pomijamy
        // i liczymy tylko nowy kawałek śladu. Dzięki temu duży pędzel nie spowalnia malowania.
        private void PaintLine(EditedImage image, Point from, Point to, bool skipStart)
        {
            if (_table == null || image.Original == null || image.Current == null)
                return;

            using FastBitmap source = image.Original.FastLock();
            using FastBitmap target = image.Current.FastLock();

            int radiusSquared = Radius * Radius;
            int top = Math.Max(0, Math.Min(from.Y, to.Y) - Radius);
            int bottom = Math.Min(source.Height - 1, Math.Max(from.Y, to.Y) + Radius);
            int left = Math.Max(0, Math.Min(from.X, to.X) - Radius);
            int right = Math.Min(source.Width - 1, Math.Max(from.X, to.X) + Radius);

            for (int y = top; y <= bottom; y++)
            {
                for (int x = left; x <= right; x++)
                {
                    if (skipStart && DistanceSquared(x, y, from.X, from.Y) <= radiusSquared)
                        continue;

                    if (DistanceSquaredToSegment(x, y, from, to) <= radiusSquared)
                        target.SetPixel(x, y, _table.ApplyToPixel(source.GetPixelInt(x, y)));
                }
            }
        }

        private static double DistanceSquared(double x1, double y1, double x2, double y2)
        {
            return (x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2);
        }

        // Rzutujemy punkt na odcinek ab (t = 0 w a, t = 1 w b) i liczymy odległość od rzutu.
        private static double DistanceSquaredToSegment(int x, int y, Point a, Point b)
        {
            double dx = b.X - a.X;
            double dy = b.Y - a.Y;
            double lengthSquared = dx * dx + dy * dy;
            double t = lengthSquared == 0 ? 0 : Math.Clamp(((x - a.X) * dx + (y - a.Y) * dy) / lengthSquared, 0, 1);

            return DistanceSquared(x, y, a.X + t * dx, a.Y + t * dy);
        }
    }
}

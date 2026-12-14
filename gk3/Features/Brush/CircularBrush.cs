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
            PaintLine(image, position, position);
        }

        public void ContinueStroke(EditedImage image, Point position)
        {
            if (!IsPainting)
                return;

            PaintLine(image, _lastPosition, position);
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

        // Przy szybkim ruchu myszy zdarzenia przychodzą rzadko, więc stawiamy koła co kawałek
        // wzdłuż odcinka od poprzedniej pozycji, żeby ślad nie miał dziur.
        private void PaintLine(EditedImage image, Point from, Point to)
        {
            if (_table == null || image.Original == null || image.Current == null)
                return;

            using FastBitmap source = image.Original.FastLock();
            using FastBitmap target = image.Current.FastLock();

            double dx = to.X - from.X;
            double dy = to.Y - from.Y;
            double step = Math.Max(1, Radius / 3.0);
            int steps = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(dx * dx + dy * dy) / step));

            for (int i = 0; i <= steps; i++)
            {
                double t = (double)i / steps;
                Point center = new Point((int)Math.Round(from.X + dx * t), (int)Math.Round(from.Y + dy * t));
                PaintCircle(source, target, center, _table);
            }
        }

        private void PaintCircle(FastBitmap source, FastBitmap target, Point center, TransformTable table)
        {
            int top = Math.Max(0, center.Y - Radius);
            int bottom = Math.Min(source.Height - 1, center.Y + Radius);
            int left = Math.Max(0, center.X - Radius);
            int right = Math.Min(source.Width - 1, center.X + Radius);

            for (int y = top; y <= bottom; y++)
            {
                for (int x = left; x <= right; x++)
                {
                    int dx = x - center.X;
                    int dy = y - center.Y;
                    if (dx * dx + dy * dy <= Radius * Radius)
                        target.SetPixel(x, y, table.ApplyToPixel(source.GetPixelInt(x, y)));
                }
            }
        }
    }
}

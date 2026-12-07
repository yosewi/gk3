using gk3.Features.Filters;
using gk3.Mathematics;

namespace gk3.Features.Bezier
{
    // Krzywa Béziera opisująca funkcję przekształcenia jasności.
    // Punkty kontrolne mają współrzędne 0..255 i są posortowane rosnąco po X,
    // pierwszy leży na x = 0, ostatni na x = 255. Dzięki temu krzywa jest wykresem funkcji.
    public sealed class BezierCurve
    {
        public const float MinValue = 0;
        public const float MaxValue = 255;

        private readonly List<PointF> _points;

        public IReadOnlyList<PointF> Points => _points;

        public BezierCurve(IEnumerable<PointF> points)
        {
            _points = points.ToList();
            if (_points.Count < 2)
                throw new ArgumentException("Krzywa musi mieć co najmniej 2 punkty.", nameof(points));

            _points.Sort((a, b) => a.X.CompareTo(b.X));
            _points[0] = new PointF(MinValue, ClampValue(_points[0].Y));
            _points[^1] = new PointF(MaxValue, ClampValue(_points[^1].Y));
        }

        public BezierCurve Clone() => new BezierCurve(_points);

        // Punkt krzywej dla parametru t z przedziału 0..1 (suma punktów kontrolnych z wagami Bernsteina).
        public PointF Evaluate(double t)
        {
            int n = _points.Count - 1;
            double x = 0;
            double y = 0;

            for (int i = 0; i <= n; i++)
            {
                double weight = Bernstein.Polynomial(i, n, t);
                x += weight * _points[i].X;
                y += weight * _points[i].Y;
            }

            return new PointF((float)x, (float)y);
        }

        // Przesuwa punkt, pilnując, żeby nie wyprzedził sąsiadów. Skrajne punkty ruszają się tylko w pionie.
        public void MovePoint(int index, PointF position)
        {
            float x;
            if (index == 0)
                x = MinValue;
            else if (index == _points.Count - 1)
                x = MaxValue;
            else
            {
                float left = _points[index - 1].X + 1;
                float right = _points[index + 1].X - 1;
                x = left <= right ? Math.Clamp(position.X, left, right) : _points[index].X;
            }

            _points[index] = new PointF(x, ClampValue(position.Y));
        }

        // Wstawia punkt we właściwe miejsce (według X). Zwraca jego indeks albo -1, gdy nie ma na niego miejsca.
        public int InsertPoint(PointF position)
        {
            for (int i = 1; i < _points.Count; i++)
            {
                if (position.X < _points[i].X)
                {
                    if (position.X - _points[i - 1].X < 1 || _points[i].X - position.X < 1)
                        return -1;

                    _points.Insert(i, new PointF(position.X, ClampValue(position.Y)));
                    return i;
                }
            }

            return -1;
        }

        // Usuwa punkt. Skrajnych punktów usunąć nie można.
        public bool RemovePoint(int index)
        {
            if (index <= 0 || index >= _points.Count - 1)
                return false;

            _points.RemoveAt(index);
            return true;
        }

        // Zamienia krzywą na tablicę: dla każdego x = 0..255 szukamy y na gęsto spróbkowanej krzywej.
        // Ponieważ punkty kontrolne są rosnące po X, X(t) też rośnie, więc wystarczy przejść próbki raz.
        public LookupTable ToLookupTable(int samples = 2048)
        {
            PointF[] curve = new PointF[samples + 1];
            for (int k = 0; k <= samples; k++)
            {
                curve[k] = Evaluate((double)k / samples);
            }

            byte[] values = new byte[LookupTable.Size];
            int segment = 0;
            for (int x = 0; x < LookupTable.Size; x++)
            {
                while (segment < samples - 1 && curve[segment + 1].X < x)
                    segment++;

                PointF a = curve[segment];
                PointF b = curve[segment + 1];
                double y = b.X - a.X > 1e-6
                    ? a.Y + (b.Y - a.Y) * (x - a.X) / (b.X - a.X)
                    : b.Y;

                values[x] = LookupTable.ClampToByte(y);
            }

            return new LookupTable(values);
        }

        private static float ClampValue(float value) => Math.Clamp(value, MinValue, MaxValue);
    }
}

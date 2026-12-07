using System.Drawing.Drawing2D;
using gk3.Features.Bezier;
using gk3.Features.Filters;

namespace gk3.UI
{
    // Wykres funkcji przekształcenia 0..255 -> 0..255.
    // W trybie edycji pokazuje krzywą Béziera z punktami kontrolnymi:
    //   lewy klik w puste miejsce – dodaje punkt, przeciąganie – przesuwa, prawy klik na punkcie – usuwa.
    // W trybie podglądu tylko rysuje tablicę wybranego gotowego filtra.
    public sealed class CurveEditor : Control
    {
        private const int MarginLeft = 28;
        private const int MarginTop = 10;
        private const int MarginRight = 10;
        private const int MarginBottom = 22;
        private const float PointRadius = 4;
        private const float HitRadius = 7;

        private BezierCurve? _curve;
        private LookupTable? _previewTable;
        private int _draggedPoint = -1;

        // Zgłaszane przy każdej zmianie krzywej przez użytkownika.
        public event EventHandler? CurveChanged;

        public CurveEditor()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        // Tryb edycji: krzywa jest zmieniana bezpośrednio (bez kopii).
        public void EditCurve(BezierCurve curve)
        {
            _curve = curve;
            _previewTable = null;
            _draggedPoint = -1;
            Invalidate();
        }

        // Tryb podglądu: sam wykres tablicy, bez edycji.
        public void ShowFunction(LookupTable table)
        {
            _curve = null;
            _previewTable = table;
            _draggedPoint = -1;
            Cursor = Cursors.Default;
            Invalidate();
        }

        private RectangleF PlotArea => new RectangleF(
            MarginLeft,
            MarginTop,
            Math.Max(1, ClientSize.Width - MarginLeft - MarginRight),
            Math.Max(1, ClientSize.Height - MarginTop - MarginBottom));

        // Wartości funkcji (0..255) -> piksele kontrolki.
        private PointF ToScreen(PointF value)
        {
            RectangleF area = PlotArea;
            return new PointF(
                area.Left + value.X / 255f * area.Width,
                area.Bottom - value.Y / 255f * area.Height);
        }

        // Piksele kontrolki -> wartości funkcji (0..255).
        private PointF ToValue(Point screen)
        {
            RectangleF area = PlotArea;
            float x = (screen.X - area.Left) / area.Width * 255f;
            float y = (area.Bottom - screen.Y) / area.Height * 255f;
            return new PointF(Math.Clamp(x, 0, 255), Math.Clamp(y, 0, 255));
        }

        private int FindPointAt(Point screen)
        {
            if (_curve == null)
                return -1;

            for (int i = 0; i < _curve.Points.Count; i++)
            {
                PointF p = ToScreen(_curve.Points[i]);
                float dx = p.X - screen.X;
                float dy = p.Y - screen.Y;
                if (dx * dx + dy * dy <= HitRadius * HitRadius)
                    return i;
            }

            return -1;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_curve == null)
                return;

            int hit = FindPointAt(e.Location);

            if (e.Button == MouseButtons.Left)
            {
                _draggedPoint = hit >= 0 ? hit : _curve.InsertPoint(ToValue(e.Location));
                if (hit < 0 && _draggedPoint >= 0)
                    OnCurveChanged();
            }
            else if (e.Button == MouseButtons.Right && hit >= 0)
            {
                if (_curve.RemovePoint(hit))
                    OnCurveChanged();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_curve == null)
                return;

            if (_draggedPoint >= 0)
            {
                _curve.MovePoint(_draggedPoint, ToValue(e.Location));
                OnCurveChanged();
            }
            else
            {
                Cursor = FindPointAt(e.Location) >= 0 ? Cursors.Hand : Cursors.Cross;
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _draggedPoint = -1;
        }

        private void OnCurveChanged()
        {
            Invalidate();
            CurveChanged?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawAxes(g);

            if (_curve != null)
                DrawCurve(g, _curve);
            else if (_previewTable != null)
                DrawTable(g, _previewTable);

            using Pen border = new Pen(Color.Gray);
            g.DrawRectangle(border, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
        }

        private void DrawAxes(Graphics g)
        {
            RectangleF area = PlotArea;

            using Pen grid = new Pen(Color.Gainsboro);
            for (int v = 50; v < 255; v += 50)
            {
                PointF vertical = ToScreen(new PointF(v, 0));
                PointF horizontal = ToScreen(new PointF(0, v));
                g.DrawLine(grid, vertical.X, area.Top, vertical.X, area.Bottom);
                g.DrawLine(grid, area.Left, horizontal.Y, area.Right, horizontal.Y);
            }

            using Pen axis = new Pen(Color.Black);
            g.DrawLine(axis, area.Left, area.Bottom, area.Right, area.Bottom);
            g.DrawLine(axis, area.Left, area.Top, area.Left, area.Bottom);

            using Font font = new Font(Font.FontFamily, 7f);
            g.DrawString("0", font, Brushes.Black, area.Left - 4, area.Bottom + 3);
            g.DrawString("255", font, Brushes.Black, area.Right - 18, area.Bottom + 3);
            g.DrawString("255", font, Brushes.Black, 2, area.Top - 4);
        }

        private void DrawCurve(Graphics g, BezierCurve curve)
        {
            PointF[] controlPolygon = curve.Points.Select(ToScreen).ToArray();

            using (Pen polygonPen = new Pen(Color.Silver) { DashStyle = DashStyle.Dash })
            {
                g.DrawLines(polygonPen, controlPolygon);
            }

            const int samples = 300;
            PointF[] curvePoints = new PointF[samples + 1];
            for (int k = 0; k <= samples; k++)
            {
                curvePoints[k] = ToScreen(curve.Evaluate((double)k / samples));
            }

            using (Pen curvePen = new Pen(Color.Black, 1.5f))
            {
                g.DrawLines(curvePen, curvePoints);
            }

            foreach (PointF p in controlPolygon)
            {
                g.FillEllipse(Brushes.Black, p.X - PointRadius, p.Y - PointRadius, 2 * PointRadius, 2 * PointRadius);
            }
        }

        private void DrawTable(Graphics g, LookupTable table)
        {
            PointF[] points = new PointF[LookupTable.Size];
            for (int x = 0; x < LookupTable.Size; x++)
            {
                points[x] = ToScreen(new PointF(x, table[x]));
            }

            using Pen pen = new Pen(Color.Black, 1.5f);
            g.DrawLines(pen, points);
        }
    }
}

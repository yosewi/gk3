using System.ComponentModel;

namespace gk3.UI
{
    // Wykres słupkowy histogramu jednego kanału, z osiami i siatką.
    public sealed class HistogramView : Control
    {
        private const int MarginTop = 24;
        private const int MarginRight = 12;
        private const int MarginBottom = 20;

        private int[]? _values;
        private string _channelName = "";
        private Color _barColor = Color.Black;

        [DefaultValue("")]
        public string ChannelName
        {
            get => _channelName;
            set { _channelName = value; Invalidate(); }
        }

        [DefaultValue(typeof(Color), "Black")]
        public Color BarColor
        {
            get => _barColor;
            set { _barColor = value; Invalidate(); }
        }

        public HistogramView()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        // Ustawia dane (256 liczników) albo czyści wykres, gdy null.
        public void SetValues(int[]? values)
        {
            _values = values;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            using Font font = new Font(Font.FontFamily, 7f);
            using Font titleFont = new Font(Font.FontFamily, 8f, FontStyle.Bold);
            g.DrawString(ChannelName, titleFont, Brushes.Black, 2, 2);

            int maxCount = _values == null || _values.Length == 0 ? 0 : _values.Max();
            int yStep = ChooseGridStep(maxCount);
            int yMax = Math.Max(yStep, (maxCount + yStep - 1) / yStep * yStep);

            // Lewy margines dopasowujemy do najdłuższego podpisu osi Y, żeby się mieścił.
            float marginLeft = g.MeasureString(yMax.ToString(), font).Width + 6;
            RectangleF area = new RectangleF(
                marginLeft,
                MarginTop,
                Math.Max(1, ClientSize.Width - marginLeft - MarginRight),
                Math.Max(1, ClientSize.Height - MarginTop - MarginBottom));

            DrawGrid(g, area, font, yStep, yMax);

            if (_values != null && maxCount > 0)
                DrawBars(g, area, _values, yMax);

            using Pen axis = new Pen(Color.Black);
            g.DrawRectangle(axis, area.Left, area.Top, area.Width, area.Height);
            g.DrawRectangle(Pens.Gray, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
        }

        private void DrawGrid(Graphics g, RectangleF area, Font font, int yStep, int yMax)
        {
            using Pen grid = new Pen(Color.Gainsboro);
            using StringFormat rightAligned = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            using StringFormat centered = new StringFormat { Alignment = StringAlignment.Center };

            // Oś X: 0, 50, ..., 250.
            for (int v = 0; v <= 250; v += 50)
            {
                float x = area.Left + v / 256f * area.Width;
                g.DrawLine(grid, x, area.Top, x, area.Bottom);
                g.DrawString(v.ToString(), font, Brushes.Black, x, area.Bottom + 2, centered);
            }

            // Oś Y: liczba pikseli, co w miarę ładny krok.
            for (int v = 0; v <= yMax; v += yStep)
            {
                float y = area.Bottom - (float)v / yMax * area.Height;
                g.DrawLine(grid, area.Left, y, area.Right, y);
                g.DrawString(v.ToString(), font, Brushes.Black, area.Left - 3, y, rightAligned);
            }
        }

        private void DrawBars(Graphics g, RectangleF area, int[] values, int yMax)
        {
            float barWidth = area.Width / values.Length;
            using SolidBrush brush = new SolidBrush(BarColor);

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] == 0)
                    continue;

                float height = (float)values[i] / yMax * area.Height;
                g.FillRectangle(brush, area.Left + i * barWidth, area.Bottom - height, Math.Max(1, barWidth), height);
            }
        }

        // Krok podziałki osi Y z ciągu 1, 2, 5, 10, 20, 50, ... tak, żeby wyszło ok. 5 linii.
        private static int ChooseGridStep(int maxCount)
        {
            if (maxCount <= 0)
                return 1;

            double rough = maxCount / 5.0;
            double power = Math.Pow(10, Math.Floor(Math.Log10(rough)));
            double fraction = rough / power;
            double nice = fraction <= 1 ? 1 : fraction <= 2 ? 2 : fraction <= 5 ? 5 : 10;

            return Math.Max(1, (int)(nice * power));
        }
    }
}

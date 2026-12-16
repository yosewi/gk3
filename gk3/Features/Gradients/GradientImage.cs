using System.Drawing.Imaging;
using System.Drawing.Text;
using gk3.Mathematics;

namespace gk3.Features.Gradients
{
    // Obraz z trzema paskami: czerwony, zielony i niebieski przechodzący w biel.
    // Każdy pasek ma 4 wiersze interpolowane w różnych przestrzeniach (RGB, HSV, Lab, Oklab), po 32 poziomy.
    public static class GradientImage
    {
        private const int Levels = 32;

        private static readonly Color[] StartColors = { Color.FromArgb(255, 0, 0), Color.FromArgb(0, 255, 0), Color.FromArgb(0, 0, 255) };
        private static readonly Color EndColor = Color.FromArgb(255, 255, 255);
        private static readonly string[] Methods = { "RGB", "HSV", "Lab", "Oklab" };

        public static Bitmap Create(Size size)
        {
            using Font font = new Font("Segoe UI", 8f);
            using StringFormat centerVertically = new StringFormat { LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };

            int labelWidth = TextRenderer.MeasureText("Oklab", font).Width + 8;
            int cellWidth = Math.Max(1, (size.Width - labelWidth) / Levels);
            int rowHeight = Math.Max(1, size.Height / (StartColors.Length * Methods.Length));
            int gradientWidth = Levels * cellWidth;

            // Wysokość to pełna liczba wierszy, żeby na dole nie został biały pasek.
            Bitmap bitmap = new Bitmap(size.Width, StartColors.Length * Methods.Length * rowHeight, PixelFormat.Format32bppArgb);
            using Graphics g = Graphics.FromImage(bitmap);
            g.Clear(Color.White);
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            for (int band = 0; band < StartColors.Length; band++)
            {
                for (int row = 0; row < Methods.Length; row++)
                {
                    int y = (band * Methods.Length + row) * rowHeight;

                    // 32 poziomy: pierwszy to kolor startowy, ostatni to biały.
                    for (int level = 0; level < Levels; level++)
                    {
                        double t = (double)level / (Levels - 1);
                        using SolidBrush brush = new SolidBrush(Interpolate(StartColors[band], EndColor, t, Methods[row]));
                        g.FillRectangle(brush, level * cellWidth, y, cellWidth, rowHeight);
                    }

                    g.DrawString(Methods[row], font, Brushes.Black, new RectangleF(gradientWidth + 4, y, size.Width - gradientWidth - 4, rowHeight), centerVertically);
                }
            }

            // Cienka szara linia na granicy wierszy, żeby było widać, gdzie kończy się każdy wiersz.
            using Pen line = new Pen(Color.FromArgb(160, 160, 160));
            for (int row = 1; row < StartColors.Length * Methods.Length; row++)
            {
                g.DrawLine(line, 0, row * rowHeight, gradientWidth - 1, row * rowHeight);
            }

            return bitmap;
        }

        // Kolor pomiędzy start (t = 0) i end (t = 1). Oba kolory są podane w RGB, np. czerwony (255, 0, 0).
        // Zamieniamy je na wybraną przestrzeń, tam interpolujemy liniowo każdą składową i wracamy do RGB.
        public static Color Interpolate(Color start, Color end, double t, string method)
        {
            (double r1, double g1, double b1) = (start.R / 255.0, start.G / 255.0, start.B / 255.0);
            (double r2, double g2, double b2) = (end.R / 255.0, end.G / 255.0, end.B / 255.0);

            (double r, double g, double b) result;
            switch (method)
            {
                case "HSV":
                    var hsv1 = ColorSpaces.RgbToHsv(r1, g1, b1);
                    var hsv2 = ColorSpaces.RgbToHsv(r2, g2, b2);

                    if (hsv1.s == 0) hsv1.h = hsv2.h;
                    if (hsv2.s == 0) hsv2.h = hsv1.h;

                    var hsv = Lerp(hsv1, hsv2, t);
                    result = ColorSpaces.HsvToRgb(hsv.Item1, hsv.Item2, hsv.Item3);
                    break;

                case "Lab":
                    var lab = Lerp(ColorSpaces.RgbToLab(r1, g1, b1), ColorSpaces.RgbToLab(r2, g2, b2), t);
                    result = ColorSpaces.LabToRgb(lab.Item1, lab.Item2, lab.Item3);
                    break;

                case "Oklab":
                    var oklab = Lerp(ColorSpaces.RgbToOklab(r1, g1, b1), ColorSpaces.RgbToOklab(r2, g2, b2), t);
                    result = ColorSpaces.OklabToRgb(oklab.Item1, oklab.Item2, oklab.Item3);
                    break;

                default:
                    result = Lerp((r1, g1, b1), (r2, g2, b2), t);
                    break;
            }

            return Color.FromArgb(ToByte(result.r), ToByte(result.g), ToByte(result.b));
        }

        private static (double, double, double) Lerp((double, double, double) a, (double, double, double) b, double t)
        {
            return (a.Item1 + (b.Item1 - a.Item1) * t, a.Item2 + (b.Item2 - a.Item2) * t, a.Item3 + (b.Item3 - a.Item3) * t);
        }

        // Kolor spoza zakresu sRGB przycinamy do 0..255.
        private static int ToByte(double value)
        {
            return (int)Math.Round(Math.Clamp(value, 0, 1) * 255);
        }
    }
}

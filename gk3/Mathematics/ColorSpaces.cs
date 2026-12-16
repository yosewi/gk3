namespace gk3.Mathematics
{
    // Konwersje kolorów między przestrzeniami RGB, HSV, Lab i Oklab.
    // Składowe RGB są w przedziale 0..1. Ekran traktujemy jako sRGB.
    public static class ColorSpaces
    {
        // Usuwa krzywą gamma sRGB: wartość zapisana w pliku -> ilość światła.
        public static double ToLinear(double c)
        {
            return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        // Nakłada krzywą gamma sRGB: ilość światła -> wartość zapisana w pliku.
        public static double FromLinear(double c)
        {
            return c <= 0.0031308 ? c * 12.92 : 1.055 * Math.Pow(c, 1 / 2.4) - 0.055;
        }

        // HSV

        // H w stopniach 0..360, S i V w przedziale 0..1. Liczone z wartości sRGB.
        public static (double h, double s, double v) RgbToHsv(double r, double g, double b)
        {
            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double delta = max - min;

            double h = 0;
            if (delta > 0)
            {
                if (max == r)
                    h = 60 * ((g - b) / delta);
                else if (max == g)
                    h = 60 * ((b - r) / delta + 2);
                else
                    h = 60 * ((r - g) / delta + 4);
            }
            if (h < 0)
                h += 360;

            double s = max == 0 ? 0 : delta / max;
            return (h, s, max);
        }

        public static (double r, double g, double b) HsvToRgb(double h, double s, double v)
        {
            double c = v * s;
            double hPrime = h / 60;
            double x = c * (1 - Math.Abs(hPrime % 2 - 1));
            double m = v - c;

            (double r, double g, double b) = hPrime switch
            {
                < 1 => (c, x, 0.0),
                < 2 => (x, c, 0.0),
                < 3 => (0.0, c, x),
                < 4 => (0.0, x, c),
                < 5 => (x, 0.0, c),
                _ => (c, 0.0, x)
            };

            return (r + m, g + m, b + m);
        }

        // Lab

        // Biel odniesienia D65: X = 94.81, Y = 100, Z = 107.3 (tylko podzielone przez 100).
        private const double WhiteX = 0.9481;
        private const double WhiteY = 1.0;
        private const double WhiteZ = 1.073;

        // sRGB -> liniowe RGB -> XYZ -> Lab.
        public static (double l, double a, double b) RgbToLab(double r, double g, double b)
        {
            double lr = ToLinear(r), lg = ToLinear(g), lb = ToLinear(b);

            double x = 0.4124564 * lr + 0.3575761 * lg + 0.1804375 * lb;
            double y = 0.2126729 * lr + 0.7151522 * lg + 0.0721750 * lb;
            double z = 0.0193339 * lr + 0.1191920 * lg + 0.9503041 * lb;

            double fx = LabF(x / WhiteX);
            double fy = LabF(y / WhiteY);
            double fz = LabF(z / WhiteZ);

            return (116 * fy - 16, 500 * (fx - fy), 200 * (fy - fz));
        }

        // Lab -> XYZ -> liniowe RGB -> sRGB.
        public static (double r, double g, double b) LabToRgb(double l, double a, double b)
        {
            double fy = (l + 16) / 116;
            double fx = fy + a / 500;
            double fz = fy - b / 200;

            double x = WhiteX * LabFInverse(fx);
            double y = WhiteY * LabFInverse(fy);
            double z = WhiteZ * LabFInverse(fz);

            double lr = 3.2404542 * x - 1.5371385 * y - 0.4985314 * z;
            double lg = -0.9692660 * x + 1.8760108 * y + 0.0415560 * z;
            double lb = 0.0556434 * x - 0.2040259 * y + 1.0572252 * z;

            return (FromLinear(lr), FromLinear(lg), FromLinear(lb));
        }

        // Funkcja z definicji Lab: pierwiastek sześcienny, a przy bardzo małych wartościach prosta.
        private static double LabF(double t)
        {
            const double delta = 6.0 / 29;
            return t > delta * delta * delta ? Math.Cbrt(t) : t / (3 * delta * delta) + 4.0 / 29;
        }

        private static double LabFInverse(double t)
        {
            const double delta = 6.0 / 29;
            return t > delta ? t * t * t : 3 * delta * delta * (t - 4.0 / 29);
        }

        // Oklab

        // sRGB -> liniowe RGB -> LMS -> pierwiastek sześcienny -> Oklab. Macierze B. Ottossona.
        public static (double l, double a, double b) RgbToOklab(double r, double g, double b)
        {
            double lr = ToLinear(r), lg = ToLinear(g), lb = ToLinear(b);

            double l = Math.Cbrt(0.4122214708 * lr + 0.5363325363 * lg + 0.0514459929 * lb);
            double m = Math.Cbrt(0.2119034982 * lr + 0.6806995451 * lg + 0.1073969566 * lb);
            double s = Math.Cbrt(0.0883024619 * lr + 0.2817188376 * lg + 0.6299787005 * lb);

            return (
                0.2104542553 * l + 0.7936177850 * m - 0.0040720468 * s,
                1.9779984951 * l - 2.4285922050 * m + 0.4505937099 * s,
                0.0259040371 * l + 0.7827717662 * m - 0.8086757660 * s);
        }

        public static (double r, double g, double b) OklabToRgb(double lightness, double a, double b)
        {
            double l = Math.Pow(lightness + 0.3963377774 * a + 0.2158037573 * b, 3);
            double m = Math.Pow(lightness - 0.1055613458 * a - 0.0638541728 * b, 3);
            double s = Math.Pow(lightness - 0.0894841775 * a - 1.2914855480 * b, 3);

            return (
                FromLinear(4.0767416621 * l - 3.3077115913 * m + 0.2309699292 * s),
                FromLinear(-1.2684380046 * l + 2.6097574011 * m - 0.3413193965 * s),
                FromLinear(-0.0041960863 * l - 0.7034186147 * m + 1.7076147010 * s));
        }
    }
}

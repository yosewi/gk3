namespace gk3.Features.Filters
{
    // Gotowe filtry funkcyjne, każdy zwraca tablicę przekształcenia.
    public static class FunctionFilters
    {
        // f(x) = x
        public static TransformTable Identity() => TransformTable.FromFunction(x => x);

        // f(x) = 255 - x
        public static TransformTable Negation() => TransformTable.FromFunction(x => 255 - x);

        // f(x) = x + c
        public static TransformTable Brightness(double c) => TransformTable.FromFunction(x => x + c);

        // f(x) = 255 * (x / 255)^gamma
        public static TransformTable Gamma(double gamma) => TransformTable.FromFunction(x => 255 * Math.Pow(x / 255, gamma));

        // f(x) = (x - 128) * k + 128
        public static TransformTable Contrast(double k) => TransformTable.FromFunction(x => (x - 128) * k + 128);
    }
}

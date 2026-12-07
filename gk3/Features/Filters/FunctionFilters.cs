namespace gk3.Features.Filters
{
    // Gotowe filtry funkcyjne, każdy zwraca tablicę przekształcenia.
    public static class FunctionFilters
    {
        // f(x) = x
        public static LookupTable Identity() => LookupTable.FromFunction(x => x);

        // f(x) = 255 - x
        public static LookupTable Negation() => LookupTable.FromFunction(x => 255 - x);

        // f(x) = x + c
        public static LookupTable Brightness(double c) => LookupTable.FromFunction(x => x + c);

        // f(x) = 255 * (x / 255)^gamma
        public static LookupTable Gamma(double gamma) => LookupTable.FromFunction(x => 255 * Math.Pow(x / 255, gamma));

        // f(x) = (x - 128) * k + 128
        public static LookupTable Contrast(double k) => LookupTable.FromFunction(x => (x - 128) * k + 128);
    }
}

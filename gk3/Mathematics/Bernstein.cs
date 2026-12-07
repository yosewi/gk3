namespace gk3.Mathematics
{
    // Wielomiany Bernsteina
    public static class Bernstein
    {
        // Waga i-tego punktu kontrolnego dla parametru t przy stopniu n.
        public static double Polynomial(int i, int n, double t)
        {
            return BinomialCoefficient(n, i) * Math.Pow(t, i) * Math.Pow(1 - t, n - i);
        }

        public static double BinomialCoefficient(int n, int k)
        {
            double result = 1;
            for (int step = 1; step <= k; step++)
            {
                result = result * (n - k + step) / step;
            }

            return result;
        }
    }
}

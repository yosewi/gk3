namespace gk3.Features.Bezier
{
    // Gotowa krzywa do wyboru z listy.
    public sealed class CurvePreset
    {
        public string Name { get; }
        private readonly PointF[] _points;

        private CurvePreset(string name, params PointF[] points)
        {
            Name = name;
            _points = points;
        }

        // Za każdym razem nowa krzywa, żeby edycja nie psuła wzorca.
        public BezierCurve CreateCurve() => new BezierCurve(_points);

        public override string ToString() => Name;

        public static readonly IReadOnlyList<CurvePreset> All = new[]
        {
            new CurvePreset("Identyczność", new PointF(0, 0), new PointF(255, 255)),
            new CurvePreset("Negacja", new PointF(0, 255), new PointF(255, 0)),
            new CurvePreset("Rozjaśnienie", new PointF(0, 0), new PointF(60, 200), new PointF(255, 255)),
            new CurvePreset("Przyciemnienie", new PointF(0, 0), new PointF(195, 55), new PointF(255, 255)),
            new CurvePreset("Większy kontrast (S)", new PointF(0, 0), new PointF(110, 0), new PointF(145, 255), new PointF(255, 255)),
            new CurvePreset("Mniejszy kontrast", new PointF(0, 60), new PointF(128, 128), new PointF(255, 195)),
            new CurvePreset("Fala (solaryzacja)", new PointF(0, 0), new PointF(50, 255), new PointF(100, 255), new PointF(150, 0), new PointF(200, 0), new PointF(255, 255)),
        };
    }
}

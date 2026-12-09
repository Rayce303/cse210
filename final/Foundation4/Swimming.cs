class Swimming : Activity
{
    private int _laps;

    public Swimming(string date, double length, int laps)
    : base(date, length)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * 50.0 / 1000 * 0.62;
    }

    public override string Summary()
    {
        return $"{GetDate()} Swimming ({GetLength()} min) - Distance {GetDistance()} miles, Speed {GetSpeed()} mph, Pace: {GetPace()} min per mile";
    }
}
class Running : Activity
{
    private double _distance;

    public Running(string date, double length, double distance)
    : base(date, length)
    {
        _distance = distance;
    }
    public override double GetDistance()
    {
        return _distance;
    }

    public override string Summary()
    {
        return $"{GetDate()} Running ({GetLength()} min) - Distance {GetDistance()} miles, Speed {GetSpeed()} mph, Pace: {GetPace()} min per mile";
    }
}
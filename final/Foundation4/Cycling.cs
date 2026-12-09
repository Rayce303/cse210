class Cycling : Activity
{
    private double _speed;

    public Cycling(string date, double length, double speed)
    : base(date, length)
    {
        _speed = speed;
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetDistance()
    {
        return _speed * (GetLength() / 60);
    }

    public override string Summary()
    {
        return $"{GetDate()} Cycling ({GetLength()} min) - Distance {GetDistance()} miles, Speed {GetSpeed()} mph, Pace: {GetPace()} min per mile";
    }
}
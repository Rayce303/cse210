class Activity
{
    private string _date;
    private double _length;

    public Activity(string date, double length)
    {
        _date = date;
        _length = length;
    }

    public string GetDate()
    {
        return _date;
    }

    public double GetLength()
    {
        return _length;
    }

    public virtual double GetDistance()
    {
        return 0.0;
    }
    public virtual double GetSpeed()
    {
        return GetDistance() / GetLength() * 60;
    }
    public virtual double GetPace()
    {
        return GetLength() / GetDistance();
    }
    public virtual string Summary()
    {
        return "";
    }
}
class Event
{
    private string _eventTitle;
    private string _description; 
    private string _date; 
    private string _time; 
    private Address _address;

    public Event(string title, string description, string date, string time, Address address)
    {
        _eventTitle = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public string StandardMessage()
    {
        return $"{_eventTitle}\n{_description}\n{_date} - {_time} - {_address.GetAddress()}";
    }

    protected string GetTitle()
    {
        return _eventTitle;
    }

    protected string GetDescription()
    {
        return _description;
    }

    protected string GetDate()
    {
        return _date;
    }

    protected string GetTime()
    {
        return _time;
    }

    protected string GetAddress()
    {
        return _address.GetAddress();
    }
}
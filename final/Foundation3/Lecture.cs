class Lecture : Event
{
    private string _speakerName;
    private int _capacity;
    public Lecture(string title, string description, string date, string time, Address address, string name, int capacity)
    : base (title, description, date, time, address)
    {
        _speakerName = name;
        _capacity = capacity;
    }

    public string FullMessage()
    {
        return $"{GetTitle()}\nSpeaker: {_speakerName}\n{GetDescription()}\n{GetDate()} - {GetTime()} - {GetAddress()}\nMAXIMUM OCCUPANCY: {_capacity}";
    }

    public string ShortMessage()
    {
        return $"LECTURE\n{GetTitle()} - {GetDate()}";
    }
}
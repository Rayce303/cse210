class Reception : Event
{
    private string _email;
    public Reception(string title, string description, string date, string time, Address address, string email)
    : base (title, description, date, time, address)
    {
        _email = email;
    }

    public string FullMessage()
    {
        return $"{GetTitle()}\n{GetDescription()}\n{GetDate()} - {GetTime()} - {GetAddress()}\nTo reserve your spot, email me here: {_email}";
    }

    public string ShortMessage()
    {
        return $"RECEPTION\n{GetTitle()} - {GetDate()}";
    }
}
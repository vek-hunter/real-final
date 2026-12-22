namespace EventManagement;

public abstract class Event
{
    private readonly string _title;
    private readonly string _description;
    private readonly DateTime _date;
    private readonly TimeSpan _time;
    private readonly Address _address;

    protected Event(string title, string description, DateTime date, TimeSpan time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public string GetTitle()
    {
        return _title;
    }

    public string GetDescription()
    {
        return _description;
    }

    public DateTime GetDate()
    {
        return _date;
    }

    public TimeSpan GetTime()
    {
        return _time;
    }

    public Address GetAddress()
    {
        return _address;
    }

    public string GetStandardDetails()
    {
        int hour = _time.Hours % 12 == 0 ? 12 : _time.Hours % 12;
        string formattedTime = $"{hour}:{_time.Minutes:00}";
        string formattedDate = _date.ToString("MMMM d, yyyy");

        return $"Title: {_title}\nDescription: {_description}\nDate: {formattedDate}\nTime: {formattedTime}\nAddress:\n{_address.GetFullAddress()}";
    }

    public string GetFullDetails()
    {
        return $"{GetStandardDetails()}\nEvent Type: {GetEventType()}\n{GetTypeSpecificDetails()}";
    }

    public string GetShortDescription()
    {
        return $"{GetEventType()}: {_title} - {_date.ToString("MMMM d, yyyy")}";
    }

    protected abstract string GetEventType();
    protected abstract string GetTypeSpecificDetails();
}

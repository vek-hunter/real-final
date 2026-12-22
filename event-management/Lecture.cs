namespace EventManagement;

public sealed class Lecture : Event
{
    private readonly string _speakerName;
    private readonly int _capacity;

    public Lecture(
        string title,
        string description,
        DateTime date,
        TimeSpan time,
        Address address,
        string speakerName,
        int capacity)
        : base(title, description, date, time, address)
    {
        _speakerName = speakerName;
        _capacity = capacity;
    }

    public string GetSpeakerName()
    {
        return _speakerName;
    }

    public int GetCapacity()
    {
        return _capacity;
    }

    protected override string GetEventType()
    {
        return "Lecture";
    }

    protected override string GetTypeSpecificDetails()
    {
        return $"Speaker: {_speakerName}\nCapacity: {_capacity}";
    }
}

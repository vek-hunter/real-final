namespace EventManagement;

public sealed class Reception : Event
{
    private readonly string _rsvpEmail;

    public Reception(
        string title,
        string description,
        DateTime date,
        TimeSpan time,
        Address address,
        string rsvpEmail)
        : base(title, description, date, time, address)
    {
        _rsvpEmail = rsvpEmail;
    }

    public string GetRsvpEmail()
    {
        return _rsvpEmail;
    }

    protected override string GetEventType()
    {
        return "Reception";
    }

    protected override string GetTypeSpecificDetails()
    {
        return $"RSVP Email: {_rsvpEmail}";
    }
}

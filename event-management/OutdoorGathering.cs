namespace EventManagement;

public sealed class OutdoorGathering : Event
{
    private readonly string _weatherForecast;

    public OutdoorGathering(
        string title,
        string description,
        DateTime date,
        TimeSpan time,
        Address address,
        string weatherForecast)
        : base(title, description, date, time, address)
    {
        _weatherForecast = weatherForecast;
    }

    public string GetWeatherForecast()
    {
        return _weatherForecast;
    }

    protected override string GetEventType()
    {
        return "Outdoor Gathering";
    }

    protected override string GetTypeSpecificDetails()
    {
        return $"Weather Forecast: {_weatherForecast}";
    }
}

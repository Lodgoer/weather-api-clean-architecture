namespace WeatherApi.Application.Exceptions;

public class WeatherNotFoundException : Exception
{
    public WeatherNotFoundException(string cityName)
        : base($"Weather information for '{cityName}' was not found.")
    {
    }
}

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using WeatherApi.Application.Interfaces;
using WeatherApi.Domain.Entities;
using WeatherApi.Domain.ValueObjects;
using WeatherApi.Inferastructure.Configuration;
using WeatherApi.Inferastructure.ExternalModels;

namespace WeatherApi.Inferastructure.Services;

public class WeatherService : IWeatherService
{
    private readonly HttpClient httpClient;
    private readonly IConfiguration configuration;

    public WeatherService(HttpClient httpClient, IConfiguration configuration)
    {
        this.httpClient = httpClient;
        this.configuration = configuration;
    }



    public async Task<WeatherInfo> GetWeatherInfoAsync(string cityName)
    {
        string apiKey = configuration["OpenWeather:ApiKey"];

        // 1. Current weather data
        string weatherResponse = $"https://api.openweathermap.org/data/2.5/weather?q={cityName}&appid={apiKey}&units=metric";
        var weather = await httpClient.GetFromJsonAsync<WeatherResponse>(weatherResponse);

        if (weather == null || weather.Coord == null)
            return null;

        // 2. Air pollution data
        string airPollutionResponse = $"https://api.openweathermap.org/data/2.5/air_pollution?lat={weather.Coord.Lat}&lon={weather.Coord.Lon}&appid={apiKey}";
        var air = await httpClient.GetFromJsonAsync<AirPollutionResponse>(airPollutionResponse);

        var airData = air?.List?.FirstOrDefault();
        if (airData == null)
            return null;


        return new WeatherInfo
        {
            Temperature = weather.Main.Temp,
            Humidity = weather.Main.Humidity,
            WindSpeed = weather.Wind.Speed,
            Coordinates = new Coordinates(weather.Coord.Lat, weather.Coord.Lon),
            AQI = airData.Main.Aqi,
            Pollutants = new Pollutants
            {
                CO = airData.Components.CO,
                NO = airData.Components.NO,
                NO2 = airData.Components.NO2,
                O3 = airData.Components.O3,
                SO2 = airData.Components.SO2,
                PM2_5 = airData.Components.PM2_5,
                PM10 = airData.Components.PM10,
                NH3 = airData.Components.NH3
            }
        };





    }



}

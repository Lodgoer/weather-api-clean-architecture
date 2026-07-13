using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using WeatherApi.Application.Exceptions;
using WeatherApi.Application.Interfaces;

namespace WeatherApi.Application.Weather.Queries.GetWeatherInfo;

public class GetWeatherInfoHandler : IRequestHandler<GetWeatherInfoQuery,GetWeatherInfoDto>
{
    private readonly IWeatherService weatherService;

    public GetWeatherInfoHandler(IWeatherService weatherService)
    {
        this.weatherService = weatherService;
    }

    public async Task<GetWeatherInfoDto> Handle(GetWeatherInfoQuery request, CancellationToken cancellationToken)
    {
        var weatherInfo = await weatherService.GetWeatherInfoAsync(request.CityName);

        if (weatherInfo == null)
            throw new WeatherNotFoundException(request.CityName);

        

        return new GetWeatherInfoDto
        {
            Temperature = weatherInfo.Temperature,
            Humidity = weatherInfo.Humidity,
            WindSpeed = weatherInfo.WindSpeed,
            Latitude = weatherInfo.Coordinates.Latitude,
            Longitude = weatherInfo.Coordinates.Longitude,
            AQI = weatherInfo.AQI,

            Pollutants = new PollutantDto
            {
                CO = weatherInfo.Pollutants.CO,
                NO = weatherInfo.Pollutants.NO,
                NO2 = weatherInfo.Pollutants.NO2,
                O3 = weatherInfo.Pollutants.O3,
                SO2 = weatherInfo.Pollutants.SO2,
                PM2_5 = weatherInfo.Pollutants.PM2_5,
                PM10 = weatherInfo.Pollutants.PM10,
                NH3 = weatherInfo.Pollutants.NH3
            }

        };
    }
}

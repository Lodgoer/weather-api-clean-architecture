using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApi.Domain.Entities;

namespace WeatherApi.Application.Interfaces;

public interface IWeatherService
{
    Task<WeatherInfo> GetWeatherInfoAsync(string cityName);
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
namespace WeatherApi.Application.Weather.Queries.GetWeatherInfo;

public class GetWeatherInfoQuery : IRequest<GetWeatherInfoDto>
{
    public string CityName { get; set; }
    public GetWeatherInfoQuery(string cityName)
    {
        CityName = cityName;
    }
}

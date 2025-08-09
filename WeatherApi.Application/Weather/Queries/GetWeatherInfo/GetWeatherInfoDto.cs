using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApi.Application.Weather.Queries.GetWeatherInfo;

public class GetWeatherInfoDto
{
    public float Temperature { get; set; }
    public int Humidity { get; set; }
    public float WindSpeed { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int AQI { get; set; }

    public PollutantDto Pollutants { get; set; }
}

public class PollutantDto
{
    public float CO { get; set; }
    public float NO { get; set; }
    public float NO2 { get; set; }
    public float O3 { get; set; }
    public float SO2 { get; set; }
    public float PM2_5 { get; set; }
    public float PM10 { get; set; }
    public float NH3 { get; set; }
}

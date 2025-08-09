using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherApi.Domain.ValueObjects;

namespace WeatherApi.Domain.Entities;

public class WeatherInfo
{
    public float Temperature { get; set; }
    public int Humidity { get; set; }
    public float WindSpeed { get; set; }
    public Coordinates Coordinates { get; set; }
    public int AQI { get; set; }
    public Pollutants Pollutants { get; set; }

    
}

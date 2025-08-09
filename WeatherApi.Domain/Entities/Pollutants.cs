using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApi.Domain.Entities;

public class Pollutants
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

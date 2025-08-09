using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApi.Inferastructure.ExternalModels;

public class AirPollutionResponse
{
    public List<AirData> List { get; set; }
}

public class AirData
{
    public AirQualityIndex Main { get; set; }
    public AirComponents Components { get; set; }
}

public class AirQualityIndex
{
    public int Aqi { get; set; }
}

public class AirComponents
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



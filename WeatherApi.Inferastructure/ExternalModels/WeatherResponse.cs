using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApi.Inferastructure.ExternalModels;

public class WeatherResponse
{
    public MainInfo Main { get; set; }
    public WindInfo Wind { get; set; }
    public Coord Coord { get; set; }
}

public class MainInfo
{
    public float Temp { get; set; }
    public int Humidity { get; set; }
}

public class WindInfo
{
    public float Speed { get; set; }
}

public class Coord
{
    public float Lat { get; set; }
    public float Lon { get; set; }
}


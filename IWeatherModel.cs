using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp
{
    internal interface IWeatherModel
    {
        //functions

        DateTime? GetStartTime();
        WeatherList? LoadTime(DateTime currentTime);
        string GetWeatherIconCode();

        //actions

        event Action<double, double> SetCoordinates;

        //variables

        Root? LoadedWeather { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp
{
    internal interface IWeatherView
    {
        //Methods

        void SetBarTime(DateTime time);

        void SetWeatherParams(string weather, double feelsLike, double temperature, int humidity, int pressure, double wind);

        void LoadWeatherIcon(string iconURL);

        void LoadCoordinatesOnMap(double lat, double lon);

        void ShowErrorMessage(string msg);

        //Values

        DateTime CurrentDate { get; }

        string City { get; }

        //Events

        event Action LoadCity;
        event Action LoadTime;
    }
}

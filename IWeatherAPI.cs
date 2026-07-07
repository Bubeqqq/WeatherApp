using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp
{
    internal interface IWeatherAPI
    {
        Task<Root?> LoadCity(string city);

        string GetWeatherIcon(string code);
    }
}

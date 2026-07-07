using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WeatherApp
{
    internal class WeatherModel : IWeatherModel
    {
        private Root? _loadedWeather;

        public Root? LoadedWeather { get => _loadedWeather;
            set
            {
                if (value != null && !value.IsCoordinates)
                    SetCoordinates?.Invoke(value.city.coord.lat, value.city.coord.lon);

                _loadedWeather = value;
            }
        }

        private int loadedIndex = 0;

        public event Action<double, double> SetCoordinates;

        public DateTime? GetStartTime()
        {
            if (_loadedWeather == null)
                return null;

            return DateTime.Parse(_loadedWeather.list[0].dt_txt);
        }

        private WeatherList? GetWeatherAtTime(DateTime dateTime)
        {
            if (_loadedWeather == null)
            {
                return null;
            }

            foreach (WeatherList weather in _loadedWeather.list)
            {
                DateTime time = DateTime.Parse(weather.dt_txt);
                if (time.Month == dateTime.Month && time.Day == dateTime.Day && time.Hour == dateTime.Hour)
                {
                    loadedIndex = _loadedWeather.list.IndexOf(weather);
                    return weather;
                }
            }

            return null;
        }

        public WeatherList? LoadTime(DateTime currentDate)
        {
            if (_loadedWeather == null)
            {
                return null;
            }

            WeatherList? weatherList = GetWeatherAtTime(currentDate);

            return weatherList;
        }

        public string GetWeatherIconCode()
        {
            if (_loadedWeather == null)
                return "";

            string code = _loadedWeather.list[loadedIndex].weather[0].icon;

            return code;
        }
    }
}

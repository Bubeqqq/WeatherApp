using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WeatherApp
{
    internal class APIService : IWeatherAPI
    {
        public APIService() { }

        private async Task<Root?> GetCityWeatherFromAPI(string city)
        {
            string? APIKey = Environment.GetEnvironmentVariable("WEATHER_API_KEY");

            if(APIKey == null)
            {
                throw new Exception("Nie znaleziono klucza API pod zmienną środowiskową WEATHER_API_KEY");
            }

            string weatherUrl = $"https://api.openweathermap.org/data/2.5/forecast?q={city}&APPID={APIKey}&units=metric&lang=pl";

            Root? weather = null;

            using (HttpClient client = new HttpClient())
            {
                string response = await client.GetStringAsync(weatherUrl);

                weather = JsonConvert.DeserializeObject<Root>(response);
            }

            return weather;
        }

        private async Task<Root?> GetCoordinateWeatherFromAPI(string lat, string lon)
        {
            string? APIKey = Environment.GetEnvironmentVariable("WEATHER_API_KEY");

            if (APIKey == null)
            {
                throw new Exception("Nie znaleziono klucza API pod zmienną środowiskową WEATHER_API_KEY");
            }
            string weatherUrl = $"https://api.openweathermap.org/data/2.5/forecast?lat={lat}&lon={lon}&appid={APIKey}&units=metric&lang=pl";

            Root? weather = null;

            using (HttpClient client = new HttpClient())
            {
                string response = await client.GetStringAsync(weatherUrl);
                weather = JsonConvert.DeserializeObject<Root>(response);
            }

            return weather;
        }

        public async Task<Root?> LoadCity(string city)
        {
            if (Regex.IsMatch(city, @"^-?[0-9]+(\,[0-9]+)?;-?[0-9]+(\,[0-9]+)?$"))
            {
                var f = city.Replace(',', '.').Split(';');
                Root? weather = await GetCoordinateWeatherFromAPI(f[0], f[1]);

                if(weather != null)
                    weather.IsCoordinates = true;

                return weather;
            }
            else
            {
                Root? weather = await GetCityWeatherFromAPI(city);

                if (weather != null)
                    weather.IsCoordinates = false;

                return weather;
            }
        }

        public string GetWeatherIcon(string code)
        {
            if (code.EndsWith("n")) //Day textures only
            {
                code = code.Replace("n", "d");
            }

            return $"https://openweathermap.org/img/wn/{code}@4x.png";
        }
    }
}

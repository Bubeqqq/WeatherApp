using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WeatherApp
{
    internal class WeatherPresenter
    {
        private IWeatherView _view;
        private IWeatherModel _model;
        private IWeatherAPI _service;

        public WeatherPresenter(IWeatherView view, IWeatherModel model, IWeatherAPI service)
        {
            _view = view;
            _model = model;
            _service = service;

            _view.LoadCity += LoadCity;
            _view.LoadTime += LoadTime;

            _model.SetCoordinates += LoadCoordinates;
        }

        private void LoadCoordinates(double lat, double lon)
        {
            _view.LoadCoordinatesOnMap(lat, lon);
        }

        private async void LoadCity()
        {
            Root? weather = null;

            try
            {
                weather = await _service.LoadCity(_view.City);
            }
            catch (HttpRequestException)
            {
                _view.ShowErrorMessage("Wystąpił błąd z połączeniem lub nie znaleziono lokalizacji");
            }
            catch (Exception e)
            {
                _view.ShowErrorMessage($"Wystąpił nieoczekiwany błąd. {e.Message}");
            }


            if (weather == null)
            {
                return;
            }

            _model.LoadedWeather = weather;
            DateTime? date = _model.GetStartTime();

            if (date == null)
            {
                return;
            }

            DateTime currentDate = (DateTime)date;

            WeatherList? weatherList = _model.LoadTime(currentDate);

            if (weatherList != null)
            {

                _view.SetBarTime(currentDate);
                _view.LoadWeatherIcon(_service.GetWeatherIcon(_model.GetWeatherIconCode()));
                _view.SetWeatherParams(weatherList.weather[0].description,
                                        weatherList.main.temp,
                                        weatherList.main.feels_like,
                                        weatherList.main.humidity,
                                        weatherList.main.pressure,
                                        weatherList.wind.speed);
            }
        }

        private void LoadTime()
        {
            var weatherList = _model.LoadTime(_view.CurrentDate);

            if (weatherList != null)
            {
                _view.LoadWeatherIcon(_service.GetWeatherIcon(_model.GetWeatherIconCode()));
                _view.SetWeatherParams(weatherList.weather[0].description,
                                        weatherList.main.temp,
                                        weatherList.main.feels_like,
                                        weatherList.main.humidity,
                                        weatherList.main.pressure,
                                        weatherList.wind.speed);
            }
        }
    }
}

using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using Microsoft.VisualBasic.Logging;
using System.Windows.Forms;

namespace WeatherApp
{
    public partial class Form1 : Form, IWeatherView
    {
        private DateTime firstDate;

        private GMapControl mapControl;

        public event Action LoadCity;
        public event Action LoadTime;

        public Form1()
        {
            InitializeComponent();

            WeatherPicture.SizeMode = PictureBoxSizeMode.Zoom;
            WeatherPicture.BackColor = Color.Transparent;

            InitializeMap();
        }

        public DateTime CurrentDate => TimeBarValue.Value;

        public string City => CityName.Text;

        public void SetBarTime(DateTime time)
        {
            firstDate = time;
            TimeBarValue.Value = time;
            TimeBar.Value = 0;
        }

        public void SetSelectedCity(string city)
        {
            CityName.Text = city;
            LoadCity?.Invoke();
        }

        public void SetSelectedCoordinates(double lat, double lng)
        {
            CityName.Text = lat + ";" + lng;
            LoadCity?.Invoke();
        }

        public void SetWeatherParams(string weather, double feelsLike, double temperature, int humidity, int pressure, double wind)
        {
            WeatherLabel.Text = weather;
            TemperatureLabel.Text = temperature.ToString() + " °C";
            FeelsLikeLabel.Text = feelsLike.ToString() + " °C";
            HumidityLabel.Text = humidity.ToString() + " %";
            PressureLabel.Text = pressure.ToString() + " Pa";
            WindLabel.Text = wind.ToString() + " km/h";
        }

        public void LoadWeatherIcon(string iconURL)
        {
            WeatherPicture.Load(iconURL);
        }

        private void InitializeMap()
        {
            mapControl = new GMapControl();
            mapControl.Dock = DockStyle.Fill;

            mapControl.MapProvider = GMapProviders.GoogleMap;
            GMaps.Instance.Mode = AccessMode.ServerOnly;

            mapControl.Position = new PointLatLng(52.2297, 21.0122);
            mapControl.MinZoom = 1;
            mapControl.MaxZoom = 20;
            mapControl.Zoom = 10;

            mapControl.MouseDoubleClick += mapControl_MouseClick;

            MapTable.Controls.Add(mapControl);
        }

        private void TimeBar_Scroll(object sender, EventArgs e)
        {
            TimeBarValue.Value = firstDate.AddHours(3 * TimeBar.Value);
            LoadTime?.Invoke();
        }

        private void CityName_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCity?.Invoke();
        }

        private void CityName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                LoadCity?.Invoke();
                e.Handled = true;
            }
        }

        private void mapControl_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var point = mapControl.FromLocalToLatLng(e.X, e.Y);

                double lat = point.Lat;
                double lon = point.Lng;

                SetSelectedCoordinates(lat, lon);
            }
        }

        public void LoadCoordinatesOnMap(double lat, double lon)
        {
            mapControl.Position = new PointLatLng(lat, lon);
            mapControl.Zoom = 10;
        }

        public void ShowErrorMessage(string msg)
        {
            MessageBox.Show(
                msg,
                "B³¹d aplikacji",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}

namespace WeatherApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            Form1 view = new Form1();
            WeatherModel model = new WeatherModel();
            APIService service = new APIService();

            WeatherPresenter presenter = new WeatherPresenter(view, model, service);

            view.SetSelectedCity("Gliwice");

            Application.Run(view);
        }
    }
}
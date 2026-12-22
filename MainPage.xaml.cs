using System.ComponentModel;

namespace ItsProbablyRainingOutside
{
    public partial class MainPage : ContentPage
    {
        private APIHandler _ah;
        public MainPage()
        {
            InitializeComponent();
            AsyncStuff();
        }

        public async void AsyncStuff()
        {
            // apiResponseStatus stores a formatted string of the response status and can be directly displayed without further
            // faffing about.
            string apiResponseStatus = "";

            _ah = await APIHandler.CreateAsync();

            if (CacheHandler.Instance.IsNull())
            {
                apiResponseStatus = await _ah.Update("", "");
                // Before working on this, figure out the thing with CityListHandler

                
            }
        }

        public void UpdateWeather(APIResponse payload)
        {
            // Redo this with CacheHandler
            WeatherSummary.Text = $"{payload.current.weather_code}";
            Location.Text = ""; // Display the city name requested. Probably accessible through _ah.PreviousCity (this one might be unitialized, so maybe the name has to be cached with the previous data. 
            Temperature.Text = "";
            Humidity.Text = "";
            WindSpeed.Text = "";
            WindDirection.Text = "";
        }

    }
}

using System.ComponentModel;
using System.Diagnostics;

namespace ItsProbablyRainingOutside
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            // This used to be async but i can't be bothered to change it back
            AsyncStuff();
        }

        public async void AsyncStuff()
        {
            // apiResponseStatus stores a formatted string of the response status and can be directly displayed without further
            // faffing about.

            CityListHandler.Instance.LoadCitiesFromFile();
            while (CacheHandler.Instance.IsNull())
            {
                await CacheHandler.Instance.Update(Preferences.Default.Get("LastCachedCity", "Galway"));
                Debug.WriteLine("Waiting for cache...");
                Thread.Sleep(1000);
                // Infinite loop. Don't know why. 
            }

            UpdateWeather("Success");
        }

        // Dispatcher doesn't let me call this for some reason
        public void UpdateWeather(string APIResponseStatus)
        {
            ShowToast(APIResponseStatus);

            // Exits and doesn't update the UI if the APIResponse isn't Success.
            if (!APIResponseStatus.Equals("Success")) { return; }

            
            while (CacheHandler.Instance.Cache.current == null) {
                Debug.WriteLine("Cache was null");
                Thread.Sleep(1000);
            }
            // Redo this with CacheHandler

            // This ends up being null for some reason
            WeatherSummary.Text = $"{CacheHandler.Instance.Cache.current.weather_code}"; // Placeholder, need to update it with weather code mapping
            Location.Text = $"{CacheHandler.Instance.CurrentCityName}"; // Display the city name requested. Probably accessible through _ah.PreviousCity (this one might be unitialized, so maybe the name has to be cached with the previous data. 
            Temperature.Text = $"{CacheHandler.Instance.Cache.current.temperature_2m}°{Preferences.Default.Get("TemperatureUnit", "C")}"; // TODO: Map Preferences.Default.Get to C or F
            Humidity.Text = $"{CacheHandler.Instance.Cache.current.relative_humidity_2m}%";
            WindSpeed.Text = $"{CacheHandler.Instance.Cache.current.wind_speed_10m}{Preferences.Default.Get("WindSpeedUnit", "kmh")}";
            WindDirection.Text = $"{CacheHandler.Instance.Cache.current.wind_direction_10m}°"; // Optional: map degrees to cardinal directions
        }

        public void ShowToast(string message)
        {
            // Unimplemented, but this is where APIHandler responses will go
        }

    }
}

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
            _ah = await APIHandler.CreateAsync();
        }

        public void UpdateWeather(APIResponse payload)
        {
            // Redo this with CacheHandler
            WeatherSummary.Text = $"{payload.current.weather_code}";
        }

    }
}

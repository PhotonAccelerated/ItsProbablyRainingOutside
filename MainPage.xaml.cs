namespace ItsProbablyRainingOutside
{
    public partial class MainPage : ContentPage
    {
        private readonly Lazy<APIHandler> _ah = new Lazy<APIHandler>(() => await APIHandler.CreateAsync());
        public MainPage()
        {
            InitializeComponent();
        }

        public void UpdateWeather(APIResponse payload)
        {
            // Redo this with CacheHandler
            WeatherSummary.Text = $"{payload.current.weather_code}";
        }

    }
}

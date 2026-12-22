using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;

namespace ItsProbablyRainingOutside {
	public sealed class APIHandler
	{

		// Genuinely this sucks I don't even get minimum wage and I'm paying 9000 euros to work
		// Pay me and I'll make you a better product
		// I should go on strike. Alas, that's not what the student union is for...
		// Also, no AI used, not even for research, prommy
		private readonly HttpClient _httpClient = new();


        // Making APIHandler a singleton because it's bad to initialize it in every class
        private static readonly APIHandler _ah = new APIHandler();
        static APIHandler() {}
        private APIHandler()
        {
            InitializeTimer();
        }
		public static APIHandler Instance { get { return _ah; } }
		public string PreviousCity { get; private set; } = Preferences.Default.Get("LastCachedCity", "Galway");

		// Timer code
		// Cooldown time in seconds (default: 1 minute)
		const int COOLDOWN = 60;
		private System.Timers.Timer _timer;
		public int TimeRemaining { get; private set; }

		private void InitializeTimer()
		{
			_timer = new System.Timers.Timer
			{
				Interval = 1000
			};
			_timer.Elapsed += OnTimerTick;

			TimeRemaining = 0;

			_timer.Start();
        }

		private void OnTimerTick(object? sender, System.Timers.ElapsedEventArgs e)
		{
			// Decrements TimeRemaining. We don't need to stop it when TimeRemaining reaches 0; because:
			// - Update() only checks if TimeRemaining is > 0
			// - I'm not paid enough to care about integer underflow.
			TimeRemaining -= 1;
		}

		

        // API Requester code
        public string RequestBuilder(string lat, string lon)
        {
            string request = "https://api.open-meteo.com/v1/";

            request += "forecast?";

            request += $"latitude={lat}";
            request += $"&longitude={lon}";
            request += $"&temperature_unit={Preferences.Default.Get("TemperatureUnit", "celsius")}";
            request += $"&wind_speed_unit={Preferences.Default.Get("WindSpeedUnit", "kmh")}";

            request += "&hourly=";
            request += "temperature_2m,weather_code";

            request += "&current=";
            request += "temperature_2m,weather_code,relative_humidity_2m,apparent_temperature,wind_speed_10m,wind_direction_10m";

            request += "&daily=";
            request += "temperature_2m_max,temperature_2m_min,weather_code";

			Debug.WriteLine(request);
            return request;
        }

        public async Task<string> Update(string cityName)
		{
			// Find lat and lon
			// what if cache doesn't contain data for CityName? Maybe validation code that ensures APIHandler is only called on valid Dictionary objects
			// A picker would probably work
			

			if (!CityListHandler.Instance.CityList.ContainsKey(cityName))
			{
				await CityListHandler.Instance.LoadCitiesFromFile();

				// If it's still not in there
				if (!CityListHandler.Instance.CityList.ContainsKey(cityName)) {
                    return "City not found in CityList.";
                }

			}

            string lat = CityListHandler.Instance.CityList[cityName].Lat;
            string lon = CityListHandler.Instance.CityList[cityName].Lon;


            string request = RequestBuilder(lat, lon);
			Debug.WriteLine(request);

			if (PreviousCity.Equals(cityName) && TimeRemaining > 0)
			{
				return $"Failed: Rate limited. Please try again in {TimeRemaining} seconds";
			}

            // If the method hasn't returned by now, it has cooled down.
			// Reset rate limit cooldown before proceeding
            TimeRemaining = COOLDOWN;

            var response = await _httpClient.GetAsync(request);

			if (response.IsSuccessStatusCode)
			{
				APIResponseRaw deserialized = JsonSerializer.Deserialize<APIResponseRaw>(await response.Content.ReadAsStringAsync());
				// 
				Debug.WriteLine(await response.Content.ReadAsStringAsync());
				if (deserialized.current != null)
				{
					Debug.WriteLine(deserialized.current);
					// Update the cache on the CacheHandler singleton.
					// CacheHandler.Instance.WriteToCache(deserialized);
                    CacheHandler.Instance.CurrentCityName = cityName;
                    return "Success";
				} else
				{
					return "Failed: Error deserializing data";
				}
			} else
			{
				return $"Failed: Response returned HTTP status code {response.StatusCode}";
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Text.Json;

namespace ItsProbablyRainingOutside {
	public class APIHandler
	{
		// Define a list of latitude and longitude pairs corresponding to different cities
		public List<City>? CityList { get; private set; }

		// Genuinely this sucks I don't even get minimum wage and I'm paying 9000 euros to work
		// Pay me and I'll make you a better product
		// I should go on strike. Alas, that's not what the student union is for...
		// Also, no AI used, not even for research, prommy
		private static string API_URL = "https://api.open-meteo.com/v1/";
		private readonly HttpClient _httpClient = new();


		private string PreviousLat;
		private string PreviousLon;
		private string PreviousCity;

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
			string request = API_URL;
			request.Concat("forecast?");

			request.Concat($"latitude={lat}");
			request.Concat($"&longitude={lon}");

			request.Concat($"&temperature_unit={Preferences.Default.Get("TemperatureUnit", "celsius")}");
			request.Concat($"&wind_speed_unit={Preferences.Default.Get("WindSpeedUnit", "kmh")}");

			request.Concat("&hourly=");
			request.Concat("temperature_2m,weather_code");

			request.Concat("&current=");
			request.Concat("temperature_2m,weather_code,relative_humidity_2m,apparent_temperature,wind_speed_10m,wind_direction_10m");

			request.Concat("&daily=");
			request.Concat("temperature_2m_max,temperature_2m_min,weather_code");

			return request;
		}

		// Ignore the constructor, this is the actual constructor because making an APIHandler is an asynchronous operation
		public static async Task<APIHandler> CreateAsync()
		{
			APIHandler api = new APIHandler();

			api.InitializeTimer();
			await api.InitializeAsync();

			return api;
		}

		// do NOT use this. It's private for a reason.
		private APIHandler()
		{

        }

		private async Task InitializeAsync()
		{
			// Use JSON to store and restore the list of cities along with favourited locations
			string file = await File.ReadAllTextAsync("default_cities.json");
			CityList = JsonSerializer.Deserialize<List<City>>(file);
			
			// Refresh data
			
		}

		public async Task<string> Update(string lat, string lon)
		{
			string request = RequestBuilder(lat, lon);

			if (PreviousLat == lat && PreviousLon == lon && TimeRemaining > 0)
			{
				return $"Failed: Rate limited. Please try again in {TimeRemaining} seconds";
			}

            // If the method hasn't returned by now, it has cooled down.
			// Reset rate limit cooldown before proceeding
            TimeRemaining = COOLDOWN;

            var response = await _httpClient.GetAsync(request);

			if (response.IsSuccessStatusCode)
			{
				var deserialized = JsonSerializer.Deserialize<APIResponse>(await response.Content.ReadAsStringAsync());
				if (deserialized != null)
				{
					// Update the cache on the CacheHandler singleton.
					CacheHandler.Instance.Update(deserialized);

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

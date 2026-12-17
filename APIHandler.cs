using System;
using System.Collections.Generic;
using System.Text.Json;

namespace ItsProbablyRainingOutside {
class City
{
	string CityName;
	string Lat { get; set; }
	string Lon { get; set; }


	public City(string name, string lat, string lon) {
		CityName = name;
		this.Lat = lat;
		this.Lon = lon;
	}
}
	public class APIHandler
	{
		// Define a list of latitude and longitude pairs corresponding to different cities
		List<City>? CityList;

		// Genuinely this sucks I don't even get minimum wage and I'm paying 9000 euros to work
		// Pay me and I'll make you a better product
		// Also, no AI used, not even for research, prommy
		private static string API_URL = "https://api.open-meteo.com/v1/";

		public string RequestBuilder(string lat, string lon)
		{
			string request = "";
			request.Concat(API_URL);
			request.Concat("forecast?");

			request.Concat($"latitude={lat}");
			request.Concat($"&longitude={lon}");

			request.Concat($"&temperature_unit={Preferences.Default.Get("TemperatureUnit", "celsius")}");
			request.Concat($"&wind_speed_unit={Preferences.Default.Get("WindSpeedUnit", "kmh")}");

			request.Concat("&hourly=");
			request.Concat("temperature_2m,weather_code");

			request.Concat("&current=");
			request.Concat("temperature_2m,weather_code,relative_humidity_2m,apparent_temperature,wind_speed_10m,wind_direction_10m");

			return request;
		}

		public 

		// Ignore the constructor, this is the actual constructor because making an APIHandler is an asynchronous operation
		public static async Task<APIHandler> CreateAsync()
		{
			APIHandler api = new APIHandler();
			await api.InitializeAsync();

			return api;
		}

		// do NOT use this. It's private for a reason.
		private APIHandler() { }

		private async Task InitializeAsync()
		{
			// Use JSON to store and restore the list of cities along with favourited locations
			string file = await File.ReadAllTextAsync("default_cities.json");
			CityList = JsonSerializer.Deserialize<List<City>>(file);
		}
	}
}

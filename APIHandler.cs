using System;
using System.Collections.Generic;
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
	// Define a hardcoded array of latitude and longitude pairs corresponding to different cities
	List<City> CityList = new List<City>();

    public APIHandler()
	{
        // Use JSON to store and restore the list of cities along with favourited locations?

    }
}

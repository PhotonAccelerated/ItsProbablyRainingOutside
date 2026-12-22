using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace ItsProbablyRainingOutside
{
    public sealed class CityListHandler
    {
        // Stuff that makes it a singleton
        private static readonly CityListHandler _clh = new CityListHandler();

        // Tells C# compiler not to mark type as beforefieldinit (whatever that means)
        static CityListHandler() {}
        private CityListHandler() {}

        public static CityListHandler Instance
        {
            get { return _clh; }
        }

        public Dictionary<string, City> CityList { get; private set; } = new Dictionary<string, City>();

        // If no city file in user data, copy default from default_cities.json as saved_cities.json.
        // Deserialize saved_cities.json into Dictionary<string, City> and store it in CityList

        public async Task<bool> LoadCitiesFromFile()
        {
            if (!File.Exists(Path.Combine(FileSystem.Current.AppDataDirectory, "saved_cities.json")))
            {
                File.Copy("default_cities.json", Path.Combine(FileSystem.Current.AppDataDirectory, "saved_cities.json"));
            }

            // From this point forward, saved_cities.json exists.
            // So we deserialize it:

            Debug.WriteLine("File not found, copying");
            string file = await File.ReadAllTextAsync(Path.Combine(FileSystem.Current.AppDataDirectory, "saved_cities.json"));
            Debug.WriteLine("Copy finished");
            CityList = JsonSerializer.Deserialize<Dictionary<string, City>>(file);
            Debug.WriteLine("Deserialized to CityList");

            return true;
        }
        
        // Implement methods to add and remove cities from CityList
        public void AddCity(string name, string lat, string lon)
        {
            City city = new City(lat, lon);
            CityList.Add(name, city);
        }

        public void RemoveCity(string name)
        {
            CityList.Remove(name);
        }

        public void UpdateCity(string name, string lat, string lon)
        {
            CityList[name].Lat = lat;
            CityList[name].Lon = lon;
            // Doesn't let you change the keys but eh
        }
    }
}

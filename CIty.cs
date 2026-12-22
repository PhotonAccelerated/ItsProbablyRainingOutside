using System;
using System.Collections.Generic;
using System.Text;

namespace ItsProbablyRainingOutside
{   
    public class City
    {

        // !! UNDER CONSTRUCTION !! Removed property CityName, will now be stored in Dictionary<string, City> CityList
        // MIGHT NOT DESERIALIZE PROPERLY.
        public string Lat { get; set; }
        public string Lon { get; set; }


        public City(string lat, string lon)
        {
            this.Lat = lat;
            this.Lon = lon;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ItsProbablyRainingOutside
{   
    public class City
    {
        public string CityName;
        public string Lat { get; set; }
        public string Lon { get; set; }


        public City(string name, string lat, string lon)
        {
            CityName = name;
            this.Lat = lat;
            this.Lon = lon;
        }
    }
}

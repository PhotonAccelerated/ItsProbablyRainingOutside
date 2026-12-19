using System;
using System.Collections.Generic;
using System.Text;

namespace ItsProbablyRainingOutside
{   
    public class City
    {
        string CityName;
        string Lat { get; set; }
        string Lon { get; set; }


        public City(string name, string lat, string lon)
        {
            CityName = name;
            this.Lat = lat;
            this.Lon = lon;
        }
    }
}

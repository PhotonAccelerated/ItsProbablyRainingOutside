using System;
using System.Collections.Generic;
using System.Text;

namespace ItsProbablyRainingOutside
{
    class HourlyData
    {
        public List<int> weather_code;
        public List<float> temperature_2m;
    }

    class CurrentData
    {
        public int weather_code;
        public float temperature_2m;
        public float apparent_temperature;
        public float relative_humidity_2m;
        public float wind_speed_10m;
        public float wind_direction_10m;
    }
    public class APIResponse
    {
        HourlyData hourly;

        CurrentData current;
    }
}

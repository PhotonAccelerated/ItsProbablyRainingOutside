using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ItsProbablyRainingOutside
{
    // Following a tutorial from https://csharpindepth.com/articles/singleton to create a singleton CacheHandler
    public sealed class CacheHandler
    {
        // Stuff that makes it a singleton
        private static readonly CacheHandler _ch = new CacheHandler();

        // Tells C# compiler not to mark type as beforefieldinit (whatever that means)
        static CacheHandler() {}

        private CacheHandler() {}

        public static CacheHandler Instance
        {
            get { return _ch; }
        }

        public string CurrentCityName;
        public APIResponse? Cache { get; private set; } // Preferences.Default.Get<APIResponse?>("LastCachedResponse", null);

        public async Task<bool> Update(string CityName)
        {
            // Remove the APIResponse newData parameter because APIHandler won't be called directly, only through CacheHandler
            string APIResponseStatus = await APIHandler.Instance.Update(CityName);
            Debug.WriteLine(APIResponseStatus);
            if (APIResponseStatus == "Success")
            {
                CurrentCityName = CityName;
                Preferences.Default.Set("LastCachedCity", CityName);
            } else
            {
                Debug.WriteLine($"API request failed with error <{APIResponseStatus}>");
            }

            return true;

            // I don't know why this isn't working, Dispatcher isn't working either
            // Must be doing something wrong here
            // MainThread.BeginInvokeOnMainThread(() => { UpdateWeather(APIResponseStatus); });
        }

        public void WriteToCache(APIResponse newData)
        {
            Cache = newData;
            // Preferences.Default.Set("LastCachedResponse", newData);
        }

        public bool IsNull()
        {
            return Cache == null;
        }
    }
}

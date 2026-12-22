using System;
using System.Collections.Generic;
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

        public APIResponse? Cache { get; private set; } = Preferences.Default.Get<APIResponse?>("LastCachedResponse", null);

        public async void Update(APIResponse newData)
        {
            if (newData != null)
            {
                Cache = newData;
                Preferences.Default.Set("LastCachedResponse", newData);
            } else
            {
                // You know things are getting dire if I'm making methods that don't really need
                // to be async, async.
                APIHandler ah = await APIHandler.CreateAsync();

                // Don't worry about this, APIHandler.CreateAsync() ensures that CityList will never be null
                // It'll at least be populated with default_cities.json.
                // But it's built in such a way that you won't be able to remove the default cities.
                // Man I'm glad no one will actually ever seriously use this software.

                // BUT at least "The user needs to be able to add and edit the list of locations"
                // ISN'T a requirement.
                await ah.Update(ah.CityList.ElementAt(0).Lat, ah.CityList.ElementAt(0).Lon);
                // FIXME: Broke CityList, this won't actually work yet

                // FIXME: Also, CacheHandler doesn't actually write to disk yet.
            }
        }

        public bool IsNull()
        {
            return Cache == null;
        }
    }
}

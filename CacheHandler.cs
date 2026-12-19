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
        static CacheHandler()
        {

        }

        private CacheHandler()
        {

        }

        public static CacheHandler Instance
        {
            get
            {
                return _ch;
            }
        }

        public APIResponse? Cache { get; private set; }

        public void Update(APIResponse newData)
        {
            Cache = newData;
        }
    }
}

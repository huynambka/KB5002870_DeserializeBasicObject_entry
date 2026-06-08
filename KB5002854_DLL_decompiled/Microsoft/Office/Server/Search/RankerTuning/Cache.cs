using Microsoft.Office.Server.Search.Administration.Utilities;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class Cache<TK, TV> : TimedMemoryCache<TK, TV> where TK : class
{
	internal Cache(int cacheSize, long cacheLifetime)
		: base(cacheSize, cacheLifetime)
	{
	}
}

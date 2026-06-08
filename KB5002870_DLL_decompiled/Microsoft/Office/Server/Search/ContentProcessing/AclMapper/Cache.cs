using Microsoft.Office.Server.Search.Administration.Utilities;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

internal class Cache<TK, TV> : TimedMemoryCache<TK, TV> where TK : class
{
	internal Cache(int cacheSize)
		: base(cacheSize, long.MaxValue)
	{
	}
}

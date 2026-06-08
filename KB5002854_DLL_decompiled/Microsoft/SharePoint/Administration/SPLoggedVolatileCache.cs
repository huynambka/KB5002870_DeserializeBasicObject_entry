using System.Diagnostics;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPLoggedVolatileCache<K, V> : SPVolatileCache<K, V>
{
	public SPLoggedVolatileCache(string cacheName)
		: base(cacheName)
	{
	}

	internal bool Invalidate(K key, string reason)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(8217350u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPVolatileCache:Invalidating the cache for [{0}] due to [{1}] with stack trace:{2}.", new object[3]
			{
				key,
				reason,
				new StackTrace(fNeedFileInfo: true).ToString()
			}));
		}
		return Invalidate(key);
	}
}

using System;
using System.Diagnostics;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007D1 RID: 2001
	internal class SPLoggedVolatileCache<K, V> : SPVolatileCache<K, V>
	{
		// Token: 0x06004EAB RID: 20139 RVA: 0x00261E04 File Offset: 0x00260004
		public SPLoggedVolatileCache(string cacheName)
			: base(cacheName)
		{
		}

		// Token: 0x06004EAC RID: 20140 RVA: 0x00261E10 File Offset: 0x00260010
		internal bool Invalidate(K key, string reason)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(8217350U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPVolatileCache:Invalidating the cache for [{0}] due to [{1}] with stack trace:{2}.", new object[]
				{
					key,
					reason,
					new StackTrace(true).ToString()
				}));
			}
			return base.Invalidate(key);
		}
	}
}

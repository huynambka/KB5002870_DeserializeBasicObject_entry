using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001A60 RID: 6752
	internal static class SPEdgeHeaderLocalCacheInitializer
	{
		// Token: 0x17005387 RID: 21383
		// (get) Token: 0x06010ECB RID: 69323 RVA: 0x0068DCC0 File Offset: 0x0068BEC0
		internal static SPEdgeHeaderLocalCache Cache
		{
			get
			{
				return SPEdgeHeaderLocalCacheInitializer._cache;
			}
		}

		// Token: 0x0400AD73 RID: 44403
		private static readonly SPEdgeHeaderLocalCache _cache = new SPEdgeHeaderLocalCache();
	}
}

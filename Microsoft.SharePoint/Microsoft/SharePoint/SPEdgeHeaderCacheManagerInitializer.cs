using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001A5D RID: 6749
	internal static class SPEdgeHeaderCacheManagerInitializer
	{
		// Token: 0x17005385 RID: 21381
		// (get) Token: 0x06010EBF RID: 69311 RVA: 0x0068D9E4 File Offset: 0x0068BBE4
		internal static SPEdgeHeaderCacheManager Cache
		{
			get
			{
				return SPEdgeHeaderCacheManagerInitializer._cache;
			}
		}

		// Token: 0x0400AD71 RID: 44401
		private static readonly SPEdgeHeaderCacheManager _cache = new SPEdgeHeaderCacheManager();
	}
}

using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001A5C RID: 6748
	internal class SPEdgeHeaderCacheManager
	{
		// Token: 0x17005384 RID: 21380
		// (get) Token: 0x06010EBB RID: 69307 RVA: 0x0068D899 File Offset: 0x0068BA99
		internal static SPEdgeHeaderCacheManager Cache
		{
			get
			{
				return SPEdgeHeaderCacheManagerInitializer.Cache;
			}
		}

		// Token: 0x06010EBC RID: 69308 RVA: 0x0068D8A0 File Offset: 0x0068BAA0
		public static bool TryIsExpired(string cacheEntryKey)
		{
			DateTimeOffset minValue = DateTimeOffset.MinValue;
			if (string.IsNullOrWhiteSpace(cacheEntryKey))
			{
				ULS.SendTraceTag(20256023U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderCacheManager TryIsInCache called with null or empty cacheEntryKey; returning default expired.");
				return true;
			}
			bool flag;
			try
			{
				if (SPEdgeHeaderCacheManager.Cache == null)
				{
					ULS.SendTraceTag(20256024U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SPEdgeHeaderCacheManager is null inside of TryIsExpired; returning default expired.");
					flag = true;
				}
				else
				{
					bool flag2 = SPEdgeHeaderLocalCache.TryIsExpired(cacheEntryKey);
					flag = flag2;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20256026U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderCacheManager exception: {0}", new object[] { ex.ToString() });
				flag = true;
			}
			return flag;
		}

		// Token: 0x06010EBD RID: 69309 RVA: 0x0068D940 File Offset: 0x0068BB40
		public static bool TryExtendExpiration(string cacheEntryKey, DateTimeOffset expirationTime)
		{
			bool flag = false;
			if (string.IsNullOrWhiteSpace(cacheEntryKey))
			{
				ULS.SendTraceTag(20256027U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderCacheManager TryPutThrough called with null or empty cacheEntryKey; returning failure.");
				return false;
			}
			try
			{
				if (SPEdgeHeaderCacheManager.Cache == null)
				{
					ULS.SendTraceTag(20256028U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SPEdgeHeaderCacheManager is null inside of TryPutThrough; returning failure.");
					return false;
				}
				if (SPEdgeHeaderLocalCache.TryExtendExpiration(cacheEntryKey, expirationTime))
				{
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20256029U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderCacheManager exception: {0}", new object[] { ex.ToString() });
				flag = false;
			}
			return flag;
		}
	}
}

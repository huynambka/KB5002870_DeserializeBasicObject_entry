using System;
using System.Collections.Concurrent;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001A5F RID: 6751
	internal class SPEdgeHeaderLocalCache : ConcurrentDictionary<string, DateTimeOffset>
	{
		// Token: 0x06010EC7 RID: 69319 RVA: 0x0068DB2C File Offset: 0x0068BD2C
		internal SPEdgeHeaderLocalCache()
		{
		}

		// Token: 0x17005386 RID: 21382
		// (get) Token: 0x06010EC8 RID: 69320 RVA: 0x0068DB34 File Offset: 0x0068BD34
		internal static SPEdgeHeaderLocalCache Cache
		{
			get
			{
				return SPEdgeHeaderLocalCacheInitializer.Cache;
			}
		}

		// Token: 0x06010EC9 RID: 69321 RVA: 0x0068DB3C File Offset: 0x0068BD3C
		public static bool TryIsExpired(string cacheEntryKey)
		{
			DateTimeOffset minValue = DateTimeOffset.MinValue;
			bool flag = true;
			if (string.IsNullOrWhiteSpace(cacheEntryKey))
			{
				ULS.SendTraceTag(20256079U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderLocalCache TryIsInCache called with null or empty cacheEntryKey; returning default expired.");
				return true;
			}
			bool flag2;
			try
			{
				if (SPEdgeHeaderLocalCache.Cache == null)
				{
					ULS.SendTraceTag(20256080U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SPEdgeHeaderLocalCache is null inside of TryIsExpired; returning default expired.");
					flag2 = true;
				}
				else
				{
					if (SPEdgeHeaderLocalCache.Cache.TryGetValue(cacheEntryKey, out minValue))
					{
						flag = SPEdgeHeaderCacheHelper.IsTimeExpired(minValue);
					}
					flag2 = flag;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20256081U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderLocalCache exception: {0}", new object[] { ex.ToString() });
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06010ECA RID: 69322 RVA: 0x0068DBFC File Offset: 0x0068BDFC
		public static bool TryExtendExpiration(string cacheEntryKey, DateTimeOffset expirationTime)
		{
			if (string.IsNullOrWhiteSpace(cacheEntryKey))
			{
				ULS.SendTraceTag(20256082U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderLocalCache TryExtendExpiration called with null or empty cacheEntryKey; returning failure.");
				return false;
			}
			bool flag;
			try
			{
				if (SPEdgeHeaderLocalCache.Cache == null)
				{
					ULS.SendTraceTag(20256083U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SPEdgeHeaderLocalCache is null inside of TryExtendExpiration; returning failure.");
					flag = false;
				}
				else
				{
					SPEdgeHeaderLocalCache.Cache.AddOrUpdate(cacheEntryKey, expirationTime, (string key, DateTimeOffset oldValue) => expirationTime);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20256084U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPEdgeHeaderLocalCache exception: {0}", new object[] { ex.ToString() });
				flag = false;
			}
			return flag;
		}
	}
}

using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A51 RID: 2641
	internal class SPUnifiedAppsDistributedCache : SPDistributedCache
	{
		// Token: 0x06006E36 RID: 28214 RVA: 0x00338F0E File Offset: 0x0033710E
		internal SPUnifiedAppsDistributedCache()
			: base("SPUnifiedAppsDistributedCache", TimeSpan.FromSeconds((double)SPUnifiedAppsDistributedCache.CacheTTL), SPDistributedCacheClusterInfoManager.GetSPDistributedCacheContainerType(SPDistributedCacheContainerType.DistributedUnifiedAppsCache), true)
		{
		}

		// Token: 0x17001F37 RID: 7991
		// (get) Token: 0x06006E37 RID: 28215 RVA: 0x00338F2E File Offset: 0x0033712E
		internal static SPUnifiedAppsDistributedCache Cache
		{
			get
			{
				if (!SPUnifiedAppsDistributedCacheInitializer.IsInitialized)
				{
					ULS.SendTraceTag(23966747U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "SPUnifiedAppsDistributedCache is not initialized!");
					return null;
				}
				return SPUnifiedAppsDistributedCacheInitializer.Cache;
			}
		}

		// Token: 0x06006E38 RID: 28216 RVA: 0x00338F54 File Offset: 0x00337154
		public static bool TryPut(string cacheEntryKey, object value, string prefetchAndCacheSSRCorrelationId, int maxAttempts)
		{
			if (maxAttempts < 1)
			{
				throw new ArgumentOutOfRangeException("maxAttempts");
			}
			for (int i = 1; i <= maxAttempts; i++)
			{
				if (SPUnifiedAppsDistributedCache.TryPut(cacheEntryKey, value, prefetchAndCacheSSRCorrelationId))
				{
					ULS.SendTraceTag(24663759U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPUnifiedAppsDistributedCache TryPut; success on attempt {0}. (prefetchAndCacheSSRCorrelationId = {1})", new object[] { i, prefetchAndCacheSSRCorrelationId });
					return true;
				}
				ULS.SendTraceTag(24663760U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPUnifiedAppsDistributedCache TryPut; failed on attempt {0}. (prefetchAndCacheSSRCorrelationId = {1})", new object[] { i, prefetchAndCacheSSRCorrelationId });
				if (i == maxAttempts)
				{
					return false;
				}
				Thread.Sleep(100);
			}
			return false;
		}

		// Token: 0x06006E39 RID: 28217 RVA: 0x00338FEC File Offset: 0x003371EC
		public static bool TryPut(string cacheEntryKey, object value, string prefetchAndCacheSSRCorrelationId)
		{
			try
			{
				if (SPUnifiedAppsDistributedCache.Cache == null)
				{
					ULS.SendTraceTag(23966748U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPUnifiedAppsDistributedCache is null inside of TryPut; returning failure. (prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
					return false;
				}
				SPUnifiedAppsDistributedCache.Cache.Put(cacheEntryKey, value);
				return true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23966749U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPUnifiedAppsDistributedCache failed for (prefetchAndCacheSSRCorrelationId = {0}) exception: {1}", new object[]
				{
					prefetchAndCacheSSRCorrelationId,
					ex.ToString()
				});
			}
			return false;
		}

		// Token: 0x06006E3A RID: 28218 RVA: 0x00339078 File Offset: 0x00337278
		public static byte[] GetCacheObject(string cacheEntryKey, string prefetchAndCacheSSRCorrelationId)
		{
			if (SPUnifiedAppsDistributedCache.Cache == null)
			{
				ULS.SendTraceTag(23966750U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPUnifiedAppsDistributedCache is null inside of GetCacheObject; returning null. (prefetchAndCacheSSRCorrelationId = {0})", new object[] { prefetchAndCacheSSRCorrelationId });
				return null;
			}
			byte[] array = null;
			try
			{
				array = SPUnifiedAppsDistributedCache.Cache.GetObject<byte[]>(cacheEntryKey);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23966751U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPUnifiedAppsDistributedCache GetCacheObject failed for (prefetchAndCacheSSRCorrelationId = {0}) exception: {1}", new object[]
				{
					prefetchAndCacheSSRCorrelationId,
					ex.ToString()
				});
			}
			return array;
		}

		// Token: 0x17001F38 RID: 7992
		// (get) Token: 0x06006E3B RID: 28219 RVA: 0x00339100 File Offset: 0x00337300
		internal override Type ClassType
		{
			get
			{
				return base.GetType();
			}
		}

		// Token: 0x04004070 RID: 16496
		private static readonly int CacheTTL = 180;
	}
}

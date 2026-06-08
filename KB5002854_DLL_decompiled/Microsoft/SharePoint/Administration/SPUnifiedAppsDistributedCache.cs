using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPUnifiedAppsDistributedCache : SPDistributedCache
{
	private static readonly int CacheTTL = 180;

	internal static SPUnifiedAppsDistributedCache Cache
	{
		get
		{
			if (!SPUnifiedAppsDistributedCacheInitializer.IsInitialized)
			{
				ULS.SendTraceTag(23966747u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "SPUnifiedAppsDistributedCache is not initialized!");
				return null;
			}
			return SPUnifiedAppsDistributedCacheInitializer.Cache;
		}
	}

	internal override Type ClassType => GetType();

	internal SPUnifiedAppsDistributedCache()
		: base("SPUnifiedAppsDistributedCache", TimeSpan.FromSeconds(CacheTTL), SPDistributedCacheClusterInfoManager.GetSPDistributedCacheContainerType(SPDistributedCacheContainerType.DistributedUnifiedAppsCache), encryptData: true)
	{
	}

	public static bool TryPut(string cacheEntryKey, object value, string prefetchAndCacheSSRCorrelationId, int maxAttempts)
	{
		if (maxAttempts < 1)
		{
			throw new ArgumentOutOfRangeException("maxAttempts");
		}
		for (int i = 1; i <= maxAttempts; i++)
		{
			if (TryPut(cacheEntryKey, value, prefetchAndCacheSSRCorrelationId))
			{
				ULS.SendTraceTag(24663759u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPUnifiedAppsDistributedCache TryPut; success on attempt {0}. (prefetchAndCacheSSRCorrelationId = {1})", i, prefetchAndCacheSSRCorrelationId);
				return true;
			}
			ULS.SendTraceTag(24663760u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPUnifiedAppsDistributedCache TryPut; failed on attempt {0}. (prefetchAndCacheSSRCorrelationId = {1})", i, prefetchAndCacheSSRCorrelationId);
			if (i == maxAttempts)
			{
				return false;
			}
			Thread.Sleep(100);
		}
		return false;
	}

	public static bool TryPut(string cacheEntryKey, object value, string prefetchAndCacheSSRCorrelationId)
	{
		try
		{
			if (Cache == null)
			{
				ULS.SendTraceTag(23966748u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPUnifiedAppsDistributedCache is null inside of TryPut; returning failure. (prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
				return false;
			}
			Cache.Put(cacheEntryKey, value);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23966749u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPUnifiedAppsDistributedCache failed for (prefetchAndCacheSSRCorrelationId = {0}) exception: {1}", prefetchAndCacheSSRCorrelationId, ex.ToString());
		}
		return false;
	}

	public static byte[] GetCacheObject(string cacheEntryKey, string prefetchAndCacheSSRCorrelationId)
	{
		if (Cache == null)
		{
			ULS.SendTraceTag(23966750u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPUnifiedAppsDistributedCache is null inside of GetCacheObject; returning null. (prefetchAndCacheSSRCorrelationId = {0})", prefetchAndCacheSSRCorrelationId);
			return null;
		}
		byte[] result = null;
		try
		{
			result = Cache.GetObject<byte[]>(cacheEntryKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23966751u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPUnifiedAppsDistributedCache GetCacheObject failed for (prefetchAndCacheSSRCorrelationId = {0}) exception: {1}", prefetchAndCacheSSRCorrelationId, ex.ToString());
		}
		return result;
	}
}

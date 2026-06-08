using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

internal class SPUnifiedAuditDistributedCache : SPDistributedCache
{
	private const uint CacheTTL = 5u;

	internal static SPUnifiedAuditDistributedCache Cache
	{
		get
		{
			if (!SPUnifiedAuditDistributedCacheInitializer.IsInitialized)
			{
				ULS.SendTraceTag(19968290u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPUnifiedAuditDistributedCache is not initialized!");
				return null;
			}
			return SPUnifiedAuditDistributedCacheInitializer.Cache;
		}
	}

	internal override Type ClassType => GetType();

	internal SPUnifiedAuditDistributedCache()
		: base("SPUnifiedAuditDistributedCache", TimeSpan.FromMinutes(5.0), SPDistributedCacheClusterInfoManager.GetSPDistributedCacheContainerType(SPDistributedCacheContainerType.DistributedUnifiedAuditCache), encryptData: true)
	{
	}

	public static bool TryIsInCache(string cacheEntryKey)
	{
		if (string.IsNullOrWhiteSpace(cacheEntryKey))
		{
			ULS.SendTraceTag(19968291u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache TryIsInCache called with null or empty cacheEntryKey; returning failure.");
			return false;
		}
		try
		{
			return Cache.IsInCache(cacheEntryKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19968320u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache exception: {0}", ex.ToString());
			return false;
		}
	}

	public static bool TryPut(string cacheEntryKey)
	{
		if (string.IsNullOrWhiteSpace(cacheEntryKey))
		{
			ULS.SendTraceTag(19968321u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache TryPut called with null or empty cacheEntryKey; returning failure.");
			return false;
		}
		try
		{
			if (Cache == null)
			{
				ULS.SendTraceTag(19968322u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPUnifiedAuditDistributedCache is null inside of TryPut; returning failure.");
				return false;
			}
			Cache.Put(cacheEntryKey, true, TimeSpan.FromMinutes(5.0));
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19968323u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache exception: {0}", ex.ToString());
			return false;
		}
	}

	public static SPAuditLog.CacheFileOperationTime GetCacheFileOperationTimeCacheObject(string cacheEntryKey)
	{
		if (string.IsNullOrWhiteSpace(cacheEntryKey))
		{
			ULS.SendTraceTag(23634248u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache GetCacheObject called with null or empty cacheEntryKey; returning failure.");
			return null;
		}
		try
		{
			return (Cache == null) ? null : Cache.GetObject<SPAuditLog.CacheFileOperationTime>(cacheEntryKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23634249u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache GetCacheObject exception: {0}", ex.ToString());
			return null;
		}
	}

	public static bool? GetBoolCacheObject(string cacheEntryKey)
	{
		if (string.IsNullOrWhiteSpace(cacheEntryKey))
		{
			ULS.SendTraceTag(509368352u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache GetCacheObject called with null or empty cacheEntryKey; returning failure.");
			return null;
		}
		try
		{
			return (Cache == null) ? ((bool?)null) : Cache.GetObject<bool?>(cacheEntryKey);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(509368351u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache GetCacheObject exception: {0}", ex.ToString());
			return null;
		}
	}

	internal static bool TryPut(string cacheEntryKey, SPAuditLog.CacheFileOperationTime cacheFileOperationTime)
	{
		if (string.IsNullOrWhiteSpace(cacheEntryKey) || cacheFileOperationTime == null)
		{
			ULS.SendTraceTag(23634250u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache TryPut called with null or empty cacheEntryKey or cacheFileOperationTime; returning failure.");
			return false;
		}
		try
		{
			if (Cache == null)
			{
				ULS.SendTraceTag(23634251u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPUnifiedAuditDistributedCache is null inside of TryPut; returning failure.");
				return false;
			}
			Cache.Put(cacheEntryKey, cacheFileOperationTime, TimeSpan.FromMinutes(5.0));
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23634252u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache exception: {0}", ex.ToString());
			return false;
		}
	}
}

using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x020002A9 RID: 681
	internal class SPUnifiedAuditDistributedCache : SPDistributedCache
	{
		// Token: 0x060021EB RID: 8683 RVA: 0x001E0DD8 File Offset: 0x001DEFD8
		internal SPUnifiedAuditDistributedCache()
			: base("SPUnifiedAuditDistributedCache", TimeSpan.FromMinutes(5.0), SPDistributedCacheClusterInfoManager.GetSPDistributedCacheContainerType(SPDistributedCacheContainerType.DistributedUnifiedAuditCache), true)
		{
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x001E0DFB File Offset: 0x001DEFFB
		internal static SPUnifiedAuditDistributedCache Cache
		{
			get
			{
				if (!SPUnifiedAuditDistributedCacheInitializer.IsInitialized)
				{
					ULS.SendTraceTag(19968290U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPUnifiedAuditDistributedCache is not initialized!");
					return null;
				}
				return SPUnifiedAuditDistributedCacheInitializer.Cache;
			}
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x001E0E24 File Offset: 0x001DF024
		public static bool TryIsInCache(string cacheEntryKey)
		{
			if (string.IsNullOrWhiteSpace(cacheEntryKey))
			{
				ULS.SendTraceTag(19968291U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache TryIsInCache called with null or empty cacheEntryKey; returning failure.");
				return false;
			}
			bool flag;
			try
			{
				flag = SPUnifiedAuditDistributedCache.Cache.IsInCache(cacheEntryKey);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19968320U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache exception: {0}", new object[] { ex.ToString() });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x001E0E9C File Offset: 0x001DF09C
		public static bool TryPut(string cacheEntryKey)
		{
			if (string.IsNullOrWhiteSpace(cacheEntryKey))
			{
				ULS.SendTraceTag(19968321U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache TryPut called with null or empty cacheEntryKey; returning failure.");
				return false;
			}
			bool flag;
			try
			{
				if (SPUnifiedAuditDistributedCache.Cache == null)
				{
					ULS.SendTraceTag(19968322U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPUnifiedAuditDistributedCache is null inside of TryPut; returning failure.");
					flag = false;
				}
				else
				{
					SPUnifiedAuditDistributedCache.Cache.Put(cacheEntryKey, true, TimeSpan.FromMinutes(5.0));
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19968323U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache exception: {0}", new object[] { ex.ToString() });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x001E0F4C File Offset: 0x001DF14C
		public static SPAuditLog.CacheFileOperationTime GetCacheFileOperationTimeCacheObject(string cacheEntryKey)
		{
			if (string.IsNullOrWhiteSpace(cacheEntryKey))
			{
				ULS.SendTraceTag(23634248U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache GetCacheObject called with null or empty cacheEntryKey; returning failure.");
				return null;
			}
			SPAuditLog.CacheFileOperationTime cacheFileOperationTime;
			try
			{
				cacheFileOperationTime = ((SPUnifiedAuditDistributedCache.Cache == null) ? null : SPUnifiedAuditDistributedCache.Cache.GetObject<SPAuditLog.CacheFileOperationTime>(cacheEntryKey));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23634249U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache GetCacheObject exception: {0}", new object[] { ex.ToString() });
				cacheFileOperationTime = null;
			}
			return cacheFileOperationTime;
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x001E0FD0 File Offset: 0x001DF1D0
		public static bool? GetBoolCacheObject(string cacheEntryKey)
		{
			if (string.IsNullOrWhiteSpace(cacheEntryKey))
			{
				ULS.SendTraceTag(509368352U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache GetCacheObject called with null or empty cacheEntryKey; returning failure.");
				return null;
			}
			bool? flag;
			try
			{
				flag = ((SPUnifiedAuditDistributedCache.Cache == null) ? null : SPUnifiedAuditDistributedCache.Cache.GetObject<bool?>(cacheEntryKey));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(509368351U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache GetCacheObject exception: {0}", new object[] { ex.ToString() });
				flag = null;
			}
			return flag;
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x001E1070 File Offset: 0x001DF270
		internal static bool TryPut(string cacheEntryKey, SPAuditLog.CacheFileOperationTime cacheFileOperationTime)
		{
			if (string.IsNullOrWhiteSpace(cacheEntryKey) || cacheFileOperationTime == null)
			{
				ULS.SendTraceTag(23634250U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache TryPut called with null or empty cacheEntryKey or cacheFileOperationTime; returning failure.");
				return false;
			}
			bool flag;
			try
			{
				if (SPUnifiedAuditDistributedCache.Cache == null)
				{
					ULS.SendTraceTag(23634251U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPUnifiedAuditDistributedCache is null inside of TryPut; returning failure.");
					flag = false;
				}
				else
				{
					SPUnifiedAuditDistributedCache.Cache.Put(cacheEntryKey, cacheFileOperationTime, TimeSpan.FromMinutes(5.0));
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23634252U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPUnifiedAuditDistributedCache exception: {0}", new object[] { ex.ToString() });
				flag = false;
			}
			return flag;
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060021F2 RID: 8690 RVA: 0x001E1120 File Offset: 0x001DF320
		internal override Type ClassType
		{
			get
			{
				return base.GetType();
			}
		}

		// Token: 0x040016F1 RID: 5873
		private const uint CacheTTL = 5U;
	}
}

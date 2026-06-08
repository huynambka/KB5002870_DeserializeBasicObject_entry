using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x020002AA RID: 682
	internal static class SPUnifiedAuditDistributedCacheInitializer
	{
		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060021F3 RID: 8691 RVA: 0x001E1128 File Offset: 0x001DF328
		internal static SPUnifiedAuditDistributedCache Cache
		{
			get
			{
				return SPUnifiedAuditDistributedCacheInitializer._cache;
			}
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x001E1130 File Offset: 0x001DF330
		private static void Init(object state)
		{
			try
			{
				if (!SPUnifiedAuditDistributedCacheInitializer.IsInitialized)
				{
					if (SPUnifiedAuditDistributedCacheInitializer._cache == null)
					{
						ULS.SendTraceTag(19968325U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Trying to initialize SPUnifiedAuditDistributedCache.");
						SPUnifiedAuditDistributedCacheInitializer._cache = new SPUnifiedAuditDistributedCache();
					}
					ULS.SendTraceTag(19968326U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully to initialized SPUnifiedAuditDistributedCache.");
					SPUnifiedAuditDistributedCacheInitializer.IsInitialized = true;
				}
			}
			catch (Exception ex)
			{
				SPUnifiedAuditDistributedCacheInitializer.IsInitialized = false;
				SPUnifiedAuditDistributedCacheInitializer.t.Change(1000, -1);
				ULS.SendTraceTag(19968327U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Monitorable, "SPUnifiedAuditDistributedCache: Failed to initialize SPUnifiedAuditDistributedCache Exception: '{0}'.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x040016F2 RID: 5874
		internal static bool IsInitialized = false;

		// Token: 0x040016F3 RID: 5875
		internal static Timer t = new Timer(new TimerCallback(SPUnifiedAuditDistributedCacheInitializer.Init), null, 0, -1);

		// Token: 0x040016F4 RID: 5876
		private static SPUnifiedAuditDistributedCache _cache = null;
	}
}

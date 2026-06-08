using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A52 RID: 2642
	internal static class SPUnifiedAppsDistributedCacheInitializer
	{
		// Token: 0x17001F39 RID: 7993
		// (get) Token: 0x06006E3D RID: 28221 RVA: 0x00339114 File Offset: 0x00337314
		internal static SPUnifiedAppsDistributedCache Cache
		{
			get
			{
				return SPUnifiedAppsDistributedCacheInitializer._cache;
			}
		}

		// Token: 0x06006E3E RID: 28222 RVA: 0x0033911C File Offset: 0x0033731C
		private static void Init(object state)
		{
			try
			{
				if (!SPUnifiedAppsDistributedCacheInitializer.IsInitialized)
				{
					if (SPUnifiedAppsDistributedCacheInitializer._cache == null)
					{
						ULS.SendTraceTag(23966752U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Trying to initialize SPUnifiedAppsDistributedCache.");
						SPUnifiedAppsDistributedCacheInitializer._cache = new SPUnifiedAppsDistributedCache();
					}
					ULS.SendTraceTag(23966753U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully to initialized SPUnifiedAppsDistributedCache.");
					SPUnifiedAppsDistributedCacheInitializer.IsInitialized = true;
				}
			}
			catch (Exception ex)
			{
				SPUnifiedAppsDistributedCacheInitializer.IsInitialized = false;
				SPUnifiedAppsDistributedCacheInitializer.t.Change(1000, -1);
				ULS.SendTraceTag(23966754U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Monitorable, "Failed to initialize SPUnifiedAppsDistributedCache Exception: '{0}'.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x04004071 RID: 16497
		internal static bool IsInitialized = false;

		// Token: 0x04004072 RID: 16498
		internal static Timer t = new Timer(new TimerCallback(SPUnifiedAppsDistributedCacheInitializer.Init), null, 0, -1);

		// Token: 0x04004073 RID: 16499
		private static SPUnifiedAppsDistributedCache _cache = null;
	}
}

using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D59 RID: 7513
	internal static class SPOAuthTokenDistributedCacheInitializer
	{
		// Token: 0x17005A26 RID: 23078
		// (get) Token: 0x0601295D RID: 76125 RVA: 0x00721DAF File Offset: 0x0071FFAF
		internal static SPOAuthTokenDistributedCache Cache
		{
			get
			{
				return SPOAuthTokenDistributedCacheInitializer._cache;
			}
		}

		// Token: 0x0601295E RID: 76126 RVA: 0x00721DB8 File Offset: 0x0071FFB8
		private static void Init(object state)
		{
			try
			{
				if (!SPOAuthTokenDistributedCacheInitializer.IsInitialized)
				{
					if (SPOAuthTokenDistributedCacheInitializer._cache == null)
					{
						ULS.SendTraceTag(24446942U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Trying to initialize SPOAuthTokenDistributedCache.");
						SPOAuthTokenDistributedCacheInitializer._cache = new SPOAuthTokenDistributedCache();
					}
					ULS.SendTraceTag(24446943U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully to initialized SPOAuthTokenDistributedCache.");
					SPOAuthTokenDistributedCacheInitializer.IsInitialized = true;
				}
			}
			catch (Exception ex)
			{
				SPOAuthTokenDistributedCacheInitializer.IsInitialized = false;
				SPOAuthTokenDistributedCacheInitializer.t.Change(1000, -1);
				ULS.SendTraceTag(24446944U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Monitorable, "Failed to initialize SPOAuthTokenDistributedCache Exception: '{0}'.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0400C3C1 RID: 50113
		internal static bool IsInitialized = false;

		// Token: 0x0400C3C2 RID: 50114
		internal static Timer t = new Timer(new TimerCallback(SPOAuthTokenDistributedCacheInitializer.Init), null, 0, -1);

		// Token: 0x0400C3C3 RID: 50115
		private static SPOAuthTokenDistributedCache _cache = null;
	}
}

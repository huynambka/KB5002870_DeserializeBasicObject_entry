using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal static class SPUnifiedAppsDistributedCacheInitializer
{
	internal static bool IsInitialized = false;

	internal static Timer t = new Timer(Init, null, 0, -1);

	private static SPUnifiedAppsDistributedCache _cache = null;

	internal static SPUnifiedAppsDistributedCache Cache => _cache;

	private static void Init(object state)
	{
		try
		{
			if (!IsInitialized)
			{
				if (_cache == null)
				{
					ULS.SendTraceTag(23966752u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "Trying to initialize SPUnifiedAppsDistributedCache.");
					_cache = new SPUnifiedAppsDistributedCache();
				}
				ULS.SendTraceTag(23966753u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully to initialized SPUnifiedAppsDistributedCache.");
				IsInitialized = true;
			}
		}
		catch (Exception ex)
		{
			IsInitialized = false;
			t.Change(1000, -1);
			ULS.SendTraceTag(23966754u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Monitorable, "Failed to initialize SPUnifiedAppsDistributedCache Exception: '{0}'.", ex.ToString());
		}
	}
}

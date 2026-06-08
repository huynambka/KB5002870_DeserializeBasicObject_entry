using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

internal static class SPUnifiedAuditDistributedCacheInitializer
{
	internal static bool IsInitialized = false;

	internal static Timer t = new Timer(Init, null, 0, -1);

	private static SPUnifiedAuditDistributedCache _cache = null;

	internal static SPUnifiedAuditDistributedCache Cache => _cache;

	private static void Init(object state)
	{
		try
		{
			if (!IsInitialized)
			{
				if (_cache == null)
				{
					ULS.SendTraceTag(19968325u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Trying to initialize SPUnifiedAuditDistributedCache.");
					_cache = new SPUnifiedAuditDistributedCache();
				}
				ULS.SendTraceTag(19968326u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully to initialized SPUnifiedAuditDistributedCache.");
				IsInitialized = true;
			}
		}
		catch (Exception ex)
		{
			IsInitialized = false;
			t.Change(1000, -1);
			ULS.SendTraceTag(19968327u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Monitorable, "SPUnifiedAuditDistributedCache: Failed to initialize SPUnifiedAuditDistributedCache Exception: '{0}'.", ex.ToString());
		}
	}
}

using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

internal static class SPOAuthTokenDistributedCacheInitializer
{
	internal static bool IsInitialized = false;

	internal static Timer t = new Timer(Init, null, 0, -1);

	private static SPOAuthTokenDistributedCache _cache = null;

	internal static SPOAuthTokenDistributedCache Cache => _cache;

	private static void Init(object state)
	{
		try
		{
			if (!IsInitialized)
			{
				if (_cache == null)
				{
					ULS.SendTraceTag(24446942u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Trying to initialize SPOAuthTokenDistributedCache.");
					_cache = new SPOAuthTokenDistributedCache();
				}
				ULS.SendTraceTag(24446943u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "Successfully to initialized SPOAuthTokenDistributedCache.");
				IsInitialized = true;
			}
		}
		catch (Exception ex)
		{
			IsInitialized = false;
			t.Change(1000, -1);
			ULS.SendTraceTag(24446944u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Monitorable, "Failed to initialize SPOAuthTokenDistributedCache Exception: '{0}'.", ex.ToString());
		}
	}
}

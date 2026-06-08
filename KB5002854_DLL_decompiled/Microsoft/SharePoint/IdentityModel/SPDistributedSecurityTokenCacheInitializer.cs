using System;
using System.Threading;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPDistributedSecurityTokenCacheInitializer
{
	internal static bool IsInitialized = false;

	internal static Timer t = new Timer(Init, null, 0, -1);

	private static SPDistributedSecurityTokenCache _distributedTokenCache = null;

	private static SPWfeSecurityTokenCache _localTokenCache = null;

	private static readonly SPReaderWriterLock _localCachelock = new SPReaderWriterLock("Local Token Cache", LockRecursionPolicy.SupportsRecursion, 5);

	internal static SPDistributedSecurityTokenCache DistributedTokenCache => _distributedTokenCache;

	internal static SPWfeSecurityTokenCache LocalTokenCache
	{
		get
		{
			if (_localTokenCache == null)
			{
				using (_localCachelock.AcquireWriterLock())
				{
					if (_localTokenCache == null)
					{
						_localTokenCache = new SPWfeSecurityTokenCache();
					}
				}
			}
			return _localTokenCache;
		}
	}

	private static void Init(object state)
	{
		try
		{
			if (IsInitialized)
			{
				return;
			}
			if (!SPTokenCache.UseDistributedCache)
			{
				ULS.SendTraceTag(7458963u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)50, "SPDistributedSecurityTokenCache is not in use.");
				return;
			}
			if (_distributedTokenCache == null)
			{
				ULS.SendTraceTag(2168708u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)100, "Trying to initialize SPDistributedSecurityTokenCache.");
				_distributedTokenCache = new SPDistributedSecurityTokenCache("Distributed Logon Token Cache", SPSecurityTokenServiceManager.Local.WindowsTokenLifetime, (SPDistributedCacheContainerType)4, encrptyData: true, SPSecurityTokenServiceManager.Local.LogonTokenCacheExpirationWindow);
			}
			ULS.SendTraceTag(2168709u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)100, "Successfully to initialized SPDistributedSecurityTokenCache.");
			IsInitialized = true;
		}
		catch (Exception ex)
		{
			IsInitialized = false;
			t.Change(1000, -1);
			ULS.SendTraceTag(2168710u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DistributedCache, (ULSTraceLevel)15, "Token Cache: Failed to initialize SPDistributedSecurityTokenCache  Exception: '{0}'.", new object[1] { ex.ToString() });
		}
	}
}

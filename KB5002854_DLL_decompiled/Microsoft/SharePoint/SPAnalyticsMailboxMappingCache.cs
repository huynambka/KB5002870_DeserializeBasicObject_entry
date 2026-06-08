using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint;

internal class SPAnalyticsMailboxMappingCache : SPDistributedCache
{
	internal static TimeSpan Expiration = TimeSpan.FromHours(24.0);

	private static SPAnalyticsMailboxMappingCache _current;

	internal static bool IsInitialized = false;

	private static object _lock = new object();

	internal static Timer t = new Timer(Init, null, 0, -1);

	internal override Type ClassType => GetType();

	public static SPAnalyticsMailboxMappingCache Current
	{
		get
		{
			if (_current == null)
			{
				Init(null);
			}
			return _current;
		}
	}

	public SPAnalyticsMailboxMappingCache()
		: base("SPAnalyticsMailboxMappingCache", Expiration, SPDistributedCacheContainerType.DistributedDefaultCache, encryptData: false)
	{
	}

	private static void Init(object state)
	{
		try
		{
			if (IsInitialized)
			{
				return;
			}
			lock (_lock)
			{
				if (!IsInitialized)
				{
					if (_current == null)
					{
						ULS.SendTraceTag(36541195u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Verbose, "Trying to initialize SPAnalyticsMailboxMappingCache.");
						_current = new SPAnalyticsMailboxMappingCache();
						ULS.SendTraceTag(36541196u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Verbose, "Successfully initialized SPAnalyticsMailboxMappingCache.");
					}
					IsInitialized = true;
				}
			}
		}
		catch (Exception ex)
		{
			IsInitialized = false;
			t.Change(30000, -1);
			ULS.SendTraceTag(36541197u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Unexpected, "SPAnalyticsMailboxMappingCache: Failed to initialize SPAnalyticsMailboxMappingCache Exception: '{0}'.", ex.ToString());
		}
	}
}

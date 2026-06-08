using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IPAddressPolicy;

internal class SPIPAddressPolicyManager
{
	private const int WACTokenLifetime = 15;

	private const string CacheName = "AllowIPAddressManagerCache";

	private const int CacheMinimumCapacity = 10;

	private const int CacheMaximumCapacity = 1000;

	private const int ExpirationTimeForCache = 30;

	private const string IPAddressEnforcementProperty = "IPAddressEnforcement";

	private const string IPAddressAllowListProperty = "IPAddressAllowList";

	private const string IPAddressWACTokenLifetimeProperty = "IPAddressWACTokenLifetime";

	private static readonly SPWeakReferenceMruCache<Guid, SPIPAddressPolicyManager> _cache = new SPWeakReferenceMruCache<Guid, SPIPAddressPolicyManager>("AllowIPAddressManagerCache", 10, 1000);

	private static object _cacheLock = new object();

	private SPIPAddressPolicy ipAddressPolicy;

	private bool isInitialized;

	private Guid siteSubscription = Guid.Empty;

	private string _ipAddressAllowList;

	private int _ipAddressWACTokenLifetime = 15;

	public int IPAddressWACTokenLifetime => _ipAddressWACTokenLifetime;

	public string IPAddressAllowList => _ipAddressAllowList;

	internal SPIPAddressPolicyManager(Guid subscription)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483393u), ULSCat.msoulscat_WSS_Auth, "subscription", subscription);
		siteSubscription = subscription;
		EnsureCache();
	}

	private string GetIPAddressAllowList()
	{
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(new SPSiteSubscriptionIdentifier(siteSubscription), useCachedValues: true);
		string value = string.Empty;
		if (settings.TryGetProperty("IPAddressAllowList", out value))
		{
			return value;
		}
		ULS.SendTraceTag(18483394u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot get current tenant's address list. Default to null");
		return null;
	}

	private int GetIPAddressWACTokenLifetime()
	{
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(new SPSiteSubscriptionIdentifier(siteSubscription), useCachedValues: true);
		int value = 15;
		if (settings.TryGetProperty("IPAddressWACTokenLifetime", out value))
		{
			return value;
		}
		ULS.SendTraceTag(18483395u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot get current tenant's WAC Token lifetime. Default to 15 minutes");
		return 15;
	}

	private void EnsureCache()
	{
		if (!isInitialized)
		{
			ULS.SendTraceTag(18483396u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "If not initialized, need to establish a cache of the list");
			_ipAddressWACTokenLifetime = GetIPAddressWACTokenLifetime();
			_ipAddressAllowList = GetIPAddressAllowList();
			if (!string.IsNullOrWhiteSpace(_ipAddressAllowList))
			{
				string text = string.Copy(_ipAddressAllowList);
				ipAddressPolicy = new SPIPAddressPolicy();
				string[] collection = text.Split(',', ' ');
				List<string> ipList = new List<string>(collection);
				ipAddressPolicy.AddToIPList(ipList);
			}
			isInitialized = true;
		}
	}

	public static SPIPAddressPolicyManager GetManager(Guid subscription)
	{
		return null;
	}

	public bool IsAllowedIPAddress(string ipAddress)
	{
		if (!isInitialized || ipAddressPolicy == null)
		{
			ULS.SendTraceTag(18483401u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Uninitialized Manager/IPAddressPolicy is null. Returning true for IsAllowedIPAddress");
			return true;
		}
		bool flag = ipAddressPolicy.CheckIfIPAllowedToAccess(ipAddress);
		ULS.SendTraceTag(18483402u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsAllowedIPAddress returning {0} for {1}", flag, ipAddress);
		return flag;
	}
}

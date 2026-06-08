using System;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAuthenticationRealmCache
{
	private const string AuthenticationRealmCacheName = "Authentication Realm Cache";

	private static SPAuthenticationRealmCache _current;

	private SPWeakReferenceMruCache<string, SPAuthenticationRealmCacheItem> _cache;

	public static SPAuthenticationRealmCache Current
	{
		get
		{
			if (_current == null)
			{
				_current = new SPAuthenticationRealmCache();
			}
			return _current;
		}
	}

	private SPAuthenticationRealmCache()
	{
		_cache = new SPWeakReferenceMruCache<string, SPAuthenticationRealmCacheItem>("Authentication Realm Cache", SPSecurityTokenServiceManager.LocalOrThrow.MinAuthenticationRealmCacheItems, SPSecurityTokenServiceManager.LocalOrThrow.MaxAuthenticationRealmCacheItems);
	}

	public bool TryGetAuthenticationRealm(SPServiceContext serviceContext, out string authenticationRealm)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		string key = serviceContext.SiteSubscriptionId.Id.ToString();
		authenticationRealm = null;
		if (!_cache.TryGetValue(key, out var value))
		{
			return false;
		}
		authenticationRealm = value.Realm;
		return true;
	}

	internal bool TryGetOrRefreshAuthenticationRealm(SPSiteSubscription siteSubscription, out string authenticationRealm)
	{
		authenticationRealm = null;
		if (siteSubscription == null)
		{
			ULS.SendTraceTag(17400138u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "TryGetOrRefreshAuthenticationRealm: Empty subscription object provided.");
			return false;
		}
		bool flag = false;
		return TryGetOrRefreshAuthenticationRealm(siteSubscription.Id, out authenticationRealm);
	}

	private bool TryGetOrRefreshAuthenticationRealm(SPSiteSubscriptionIdentifier siteSubscriptionId, out string authenticationRealm)
	{
		authenticationRealm = null;
		if (null == siteSubscriptionId || Guid.Empty == siteSubscriptionId.Id)
		{
			ULS.SendTraceTag(22141143u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "TryGetOrRefreshAuthenticationRealm: Empty subscription identifier object provided.");
			return false;
		}
		bool result = false;
		bool realmIsAsumedValue = false;
		try
		{
			Guid id = siteSubscriptionId.Id;
			string text = id.ToString();
			if (_cache.TryGetValue(text, out var value) && value != null)
			{
				ULS.SendTraceTag(22141144u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "TryGetOrRefreshAuthenticationRealm: Cache hit. Found realm '{0}' for site subscription: '{1}'.", authenticationRealm, text);
				authenticationRealm = value.Realm;
				result = true;
			}
			else if (!SPSecurityTokenServiceDiscoveryManager.TryGetAuthenticationRealmForSiteSubscription(siteSubscriptionId, out authenticationRealm, out realmIsAsumedValue) || string.IsNullOrEmpty(authenticationRealm))
			{
				ULS.SendTraceTag(22141145u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "TryGetOrRefreshAuthenticationRealm: Failed to find for subscription id: '{0}'.", text);
			}
			else
			{
				ULS.SendTraceTag(22141147u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "TryGetOrRefreshAuthenticationRealm: Cache miss. Got realm '{0}' from site subscription: '{1}'.", authenticationRealm, text);
				TryAddAuthenticationRealm(id, authenticationRealm);
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22141148u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "TryGetOrRefreshAuthenticationRealm: Exception: '{0}'.", ex.ToString());
		}
		return result;
	}

	internal bool TryGetOrRefreshAuthenticationRealm(Guid siteSubscriptionId, out string authenticationRealm)
	{
		bool result = false;
		authenticationRealm = null;
		try
		{
			if (Guid.Empty == siteSubscriptionId)
			{
				string key = siteSubscriptionId.ToString();
				if (_cache.TryGetValue(key, out var value) && value != null)
				{
					authenticationRealm = value.Realm;
					result = true;
				}
				else
				{
					authenticationRealm = SPFarm.LocalOrThrow.AuthenticationRealm;
					TryAddAuthenticationRealm(siteSubscriptionId, authenticationRealm);
					result = true;
				}
			}
			else
			{
				SPSiteSubscription siteSubscription = SPSiteSubscription.Create(siteSubscriptionId);
				result = TryGetOrRefreshAuthenticationRealm(siteSubscription, out authenticationRealm);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17400143u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "TryGetOrRefreshAuthenticationRealm: Exception: '{0}'. SubscriptionId: '{1}'.", ex.ToString(), siteSubscriptionId);
		}
		return result;
	}

	public string RefreshAuthenticationRealm(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		bool realmIsAsumedValue = false;
		string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext, out realmIsAsumedValue);
		AddAuthenticationRealm(serviceContext, text);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(19985241u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "RefreshAuthenticationRealm: Failed to refresh AuthenticationRealm from serviceContext: '{0}'.", serviceContext.SiteSubscriptionId.Id.ToString());
		}
		return text;
	}

	private void AddAuthenticationRealm(SPServiceContext serviceContext, string authenticationRealm)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		string key = serviceContext.SiteSubscriptionId.Id.ToString();
		_cache.Add(key, new SPAuthenticationRealmCacheItem(authenticationRealm), GetExpiresAfter());
	}

	private bool TryAddAuthenticationRealm(Guid siteSubscriptionId, string authenticationRealm)
	{
		bool result = false;
		try
		{
			string key = siteSubscriptionId.ToString();
			_cache.Add(key, new SPAuthenticationRealmCacheItem(authenticationRealm), GetExpiresAfter());
			result = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17400144u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "TryAddAuthenticationRealm: Exception: '{0}'. SubscriptionId: '{1}'.", ex.ToString(), siteSubscriptionId);
		}
		return result;
	}

	private DateTime GetExpiresAfter()
	{
		return DateTime.UtcNow + SPSecurityTokenServiceManager.LocalOrThrow.AuthenticationRealmCacheLifetime;
	}
}

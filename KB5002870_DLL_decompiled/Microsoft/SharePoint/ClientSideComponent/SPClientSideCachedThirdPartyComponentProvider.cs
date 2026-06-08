using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.ClientSideComponent;

internal static class SPClientSideCachedThirdPartyComponentProvider
{
	private const string ClientSideAppUpdateTime = "ClientSideAppUpdateTime";

	internal const string DisableCacheCookieId = "ClientSideDisableThirdPartyCache";

	private static object cachedQueryResultLockObject = new object();

	private static object cachedQueryNewDictionaryLockObject = new object();

	private static SPVolatileCache<Guid, ConcurrentDictionary<string, SPClientSideComponentQueryResult>> cachedQueryResults;

	private static object cachedAllowSiteCollectionAppCatalogsLockObject = new object();

	private static SPVolatileCache<Guid, HashSet<Guid>> cachedAllowSiteCollectionAppCatalogs;

	private static object tenantAppUpdateTimeLockObject = new object();

	private static SPVolatileCache<Guid, DateTime> tenantAppUpdateTime;

	private static object cachedStorageEntitiesLockObject = new object();

	private static object cachedStorageEntitiesNewDictionaryLockObject = new object();

	private static SPVolatileCache<Guid, ConcurrentDictionary<Guid, string>> cachedStorageEntities;

	private static readonly Guid TenantAppCatalogSiteGuid = new Guid("{1003737C-3C85-41E2-A68E-CA2D87F67AA1}");

	private static SPVolatileCache<Guid, ConcurrentDictionary<string, SPClientSideComponentQueryResult>> CachedQueryResults
	{
		get
		{
			if (cachedQueryResults == null)
			{
				lock (cachedQueryResultLockObject)
				{
					if (cachedQueryResults == null)
					{
						cachedQueryResults = new SPVolatileCache<Guid, ConcurrentDictionary<string, SPClientSideComponentQueryResult>>();
					}
				}
			}
			return cachedQueryResults;
		}
	}

	private static SPVolatileCache<Guid, DateTime> TenantAppUpdateTime
	{
		get
		{
			if (tenantAppUpdateTime == null)
			{
				lock (tenantAppUpdateTimeLockObject)
				{
					if (tenantAppUpdateTime == null)
					{
						tenantAppUpdateTime = new SPVolatileCache<Guid, DateTime>();
					}
				}
			}
			return tenantAppUpdateTime;
		}
	}

	private static bool IsDisableCacheCookieSet
	{
		get
		{
			if (HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.Cookies != null)
			{
				HttpCookie httpCookie = HttpContext.Current.Request.Cookies["ClientSideDisableThirdPartyCache"];
				if (httpCookie != null)
				{
					return true;
				}
			}
			return false;
		}
	}

	private static SPVolatileCache<Guid, ConcurrentDictionary<Guid, string>> CachedStorageEntities
	{
		get
		{
			if (cachedStorageEntities == null)
			{
				lock (cachedStorageEntitiesLockObject)
				{
					if (cachedStorageEntities == null)
					{
						cachedStorageEntities = new SPVolatileCache<Guid, ConcurrentDictionary<Guid, string>>();
					}
				}
			}
			return cachedStorageEntities;
		}
	}

	private static SPVolatileCache<Guid, HashSet<Guid>> CachedAllowSiteCollectionAppCatalogs
	{
		get
		{
			if (cachedAllowSiteCollectionAppCatalogs == null)
			{
				lock (cachedAllowSiteCollectionAppCatalogsLockObject)
				{
					if (cachedAllowSiteCollectionAppCatalogs == null)
					{
						cachedAllowSiteCollectionAppCatalogs = new SPVolatileCache<Guid, HashSet<Guid>>();
					}
				}
			}
			return cachedAllowSiteCollectionAppCatalogs;
		}
	}

	private static ConcurrentDictionary<string, SPClientSideComponentQueryResult> GetTenantCache(Guid tenantId)
	{
		ConcurrentDictionary<string, SPClientSideComponentQueryResult> concurrentDictionary = CachedQueryResults[tenantId];
		if (concurrentDictionary == null)
		{
			lock (cachedQueryNewDictionaryLockObject)
			{
				concurrentDictionary = CachedQueryResults[tenantId];
				if (concurrentDictionary == null)
				{
					concurrentDictionary = new ConcurrentDictionary<string, SPClientSideComponentQueryResult>();
					CachedQueryResults[tenantId] = concurrentDictionary;
				}
			}
		}
		return concurrentDictionary;
	}

	private static string GetCacheKey(Guid siteID, Guid componentId, bool isSiteCollectionKey)
	{
		if (isSiteCollectionKey)
		{
			return siteID.ToString() + componentId.ToString();
		}
		return Guid.Empty.ToString() + componentId.ToString();
	}

	private static SPClientSideComponentQueryResult GetQueryResult(Guid tenantId, Guid siteId, Guid componentId)
	{
		string cacheKey = GetCacheKey(siteId, componentId, isSiteCollectionKey: true);
		ConcurrentDictionary<string, SPClientSideComponentQueryResult> tenantCache = GetTenantCache(tenantId);
		if (!tenantCache.TryGetValue(cacheKey, out var value))
		{
			cacheKey = GetCacheKey(siteId, componentId, isSiteCollectionKey: false);
			if (!tenantCache.TryGetValue(cacheKey, out value))
			{
				return null;
			}
		}
		return value;
	}

	private static void ClearCache(Guid tenantId)
	{
		GetTenantCache(tenantId).Clear();
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatTenantStorage) && CachedStorageEntities.ContainsKey(tenantId))
		{
			CachedStorageEntities[tenantId].Clear();
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatSiteCollectionAppCatalog) && CachedAllowSiteCollectionAppCatalogs.ContainsKey(tenantId))
		{
			CachedAllowSiteCollectionAppCatalogs[tenantId] = null;
		}
	}

	private static bool EnsureCacheIsValid(SPSiteSubscription subscription)
	{
		Guid id = subscription.Id.Id;
		bool flag = false;
		if (IsDisableCacheCookieSet)
		{
			ULS.SendTraceTag(22049217u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Not using third party cache because disable cookie is set");
			return false;
		}
		DateTime dateTime = TenantAppUpdateTime[id];
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(subscription);
		if (settings != null)
		{
			if (!settings.TryGetProperty("ClientSideAppUpdateTime", out DateTime value))
			{
				value = DateTime.MinValue;
			}
			if (value > dateTime)
			{
				ClearCache(id);
				TenantAppUpdateTime[id] = value;
			}
			else
			{
				flag = true;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(22049218u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Not using third party cache");
		}
		return flag;
	}

	[Obsolete("Use SPClientSideManifestCacheManager.Instance.ExpireManifestCache instead")]
	internal static void UpdateTenantComponentUpdatedTime(SPSiteSubscription subscription)
	{
		if (subscription != null)
		{
			SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
			SPSiteSubscriptionPropertyCollection properties = localOrThrow.GetProperties(subscription);
			if (properties.ContainsKey("ClientSideAppUpdateTime"))
			{
				properties.SetValue("ClientSideAppUpdateTime", DateTime.UtcNow);
			}
			else
			{
				properties.Add("ClientSideAppUpdateTime", DateTime.UtcNow);
			}
			properties.Update();
		}
		else
		{
			ULS.SendTraceTag(22049219u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot update last update time because site subscription is null");
		}
	}

	internal static void AddQueryResultToCache(SPClientSideComponentQueryResult result, Guid tenantId, Guid siteId, bool isSiteCollectionProvider)
	{
		if (result != null)
		{
			SPClientSideComponentQueryResult sPClientSideComponentQueryResult = result.DeepCopy();
			string cacheKey = GetCacheKey(siteId, sPClientSideComponentQueryResult.IdGuid, isSiteCollectionProvider);
			GetTenantCache(tenantId)[cacheKey] = sPClientSideComponentQueryResult;
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.LogInfoAboutNotFoundComponents, "2/21/2018", "Log not found component id info"))
			{
				ULS.SendTraceTag(36292380u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding cache key {0} to the cache", cacheKey);
			}
		}
	}

	internal static void AddDisableCacheCookieToRequest()
	{
		if (HttpContext.Current == null || HttpContext.Current.Response == null || HttpContext.Current.Response.Cookies == null)
		{
			return;
		}
		HttpCookie httpCookie = new HttpCookie("ClientSideDisableThirdPartyCache");
		httpCookie.Value = string.Empty;
		TimeSpan timeSpan = new TimeSpan(0, 0, 15, 0);
		httpCookie.Expires = DateTime.Now + timeSpan;
		if (!SPFarm.CheckFlag((ServerDebugFlags)114))
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				httpCookie.Secure = true;
			}
			httpCookie.HttpOnly = true;
		}
		HttpContext.Current.Response.Cookies.Add(httpCookie);
	}

	internal static int GetNotFoundComponents(SPClientSideComponentQueryResultCollection requests, SPSiteSubscription subscription, Guid siteId)
	{
		if (subscription != null)
		{
			Guid id = subscription.Id.Id;
			int num = 0;
			if (EnsureCacheIsValid(subscription))
			{
				new Dictionary<string, object>();
				Guid[] array = requests.NotFoundComponents.ToArray();
				foreach (Guid componentId in array)
				{
					SPClientSideComponentQueryResult sPClientSideComponentQueryResult = null;
					SPClientSideComponentQueryResult queryResult = GetQueryResult(id, siteId, componentId);
					if (queryResult != null)
					{
						sPClientSideComponentQueryResult = queryResult.DeepCopy();
						requests.SetQueryResult(sPClientSideComponentQueryResult);
						num++;
					}
				}
			}
			return num;
		}
		ULS.SendTraceTag(22049220u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not using third party cache because the site subscription is null");
		return 0;
	}

	internal static void SetStorageEntities(SPSiteSubscription subscription, Guid siteId, string storageEntities)
	{
		if (subscription == null)
		{
			return;
		}
		Guid id = subscription.Id.Id;
		ConcurrentDictionary<Guid, string> concurrentDictionary = CachedStorageEntities[id];
		if (concurrentDictionary == null)
		{
			lock (cachedStorageEntitiesNewDictionaryLockObject)
			{
				concurrentDictionary = CachedStorageEntities[id];
				if (concurrentDictionary == null)
				{
					concurrentDictionary = new ConcurrentDictionary<Guid, string>();
					CachedStorageEntities[id] = concurrentDictionary;
				}
			}
		}
		concurrentDictionary[siteId] = storageEntities;
	}

	internal static void SetTenantStorageEntities(SPSiteSubscription subscription, string storageEntities)
	{
		SetStorageEntities(subscription, TenantAppCatalogSiteGuid, storageEntities);
	}

	internal static bool GetStorageEntities(SPSiteSubscription subscription, Guid siteId, out string storageEntity)
	{
		storageEntity = string.Empty;
		if (subscription != null)
		{
			Guid id = subscription.Id.Id;
			if (EnsureCacheIsValid(subscription))
			{
				if (CachedStorageEntities.ContainsKey(id) && CachedStorageEntities[id].ContainsKey(siteId))
				{
					storageEntity = CachedStorageEntities[id][siteId];
					return true;
				}
				ULS.SendTraceTag(24511075u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Tenant or site is not cached in storage entities cache");
				return false;
			}
			return false;
		}
		ULS.SendTraceTag(24511074u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not using third party cache because the site subscription is null");
		return false;
	}

	internal static bool GetTenantStorageEntities(SPSiteSubscription subscription, out string storageEntity)
	{
		return GetStorageEntities(subscription, TenantAppCatalogSiteGuid, out storageEntity);
	}

	internal static void SetAllowSiteCollectionAppCatalogs(SPSiteSubscription subscription, HashSet<Guid> allowedSiteIds)
	{
		if (subscription != null)
		{
			Guid id = subscription.Id.Id;
			if (EnsureCacheIsValid(subscription))
			{
				CachedAllowSiteCollectionAppCatalogs[id] = allowedSiteIds;
			}
		}
		else
		{
			ULS.SendTraceTag(25207508u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not using third party cache because the site subscription is null");
		}
	}

	internal static bool TryIsSiteCollectionAppCatalogEnabled(SPSiteSubscription subscription, Guid siteCollectionId, out bool enabled)
	{
		enabled = false;
		if (subscription != null)
		{
			Guid id = subscription.Id.Id;
			if (EnsureCacheIsValid(subscription) && CachedAllowSiteCollectionAppCatalogs.ContainsKey(id))
			{
				HashSet<Guid> hashSet = CachedAllowSiteCollectionAppCatalogs[id];
				if (hashSet != null)
				{
					if (hashSet.Contains(siteCollectionId))
					{
						enabled = true;
					}
					return true;
				}
			}
			return false;
		}
		ULS.SendTraceTag(25207509u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not using third party cache because the site subscription is null");
		return false;
	}
}

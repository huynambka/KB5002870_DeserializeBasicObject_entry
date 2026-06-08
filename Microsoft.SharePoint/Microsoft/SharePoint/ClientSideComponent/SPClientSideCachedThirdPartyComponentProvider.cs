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

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200107A RID: 4218
	internal static class SPClientSideCachedThirdPartyComponentProvider
	{
		// Token: 0x170033D3 RID: 13267
		// (get) Token: 0x0600AA90 RID: 43664 RVA: 0x00448D88 File Offset: 0x00446F88
		private static SPVolatileCache<Guid, ConcurrentDictionary<string, SPClientSideComponentQueryResult>> CachedQueryResults
		{
			get
			{
				if (SPClientSideCachedThirdPartyComponentProvider.cachedQueryResults == null)
				{
					lock (SPClientSideCachedThirdPartyComponentProvider.cachedQueryResultLockObject)
					{
						if (SPClientSideCachedThirdPartyComponentProvider.cachedQueryResults == null)
						{
							SPClientSideCachedThirdPartyComponentProvider.cachedQueryResults = new SPVolatileCache<Guid, ConcurrentDictionary<string, SPClientSideComponentQueryResult>>();
						}
					}
				}
				return SPClientSideCachedThirdPartyComponentProvider.cachedQueryResults;
			}
		}

		// Token: 0x0600AA91 RID: 43665 RVA: 0x00448DE0 File Offset: 0x00446FE0
		private static ConcurrentDictionary<string, SPClientSideComponentQueryResult> GetTenantCache(Guid tenantId)
		{
			ConcurrentDictionary<string, SPClientSideComponentQueryResult> concurrentDictionary = SPClientSideCachedThirdPartyComponentProvider.CachedQueryResults[tenantId];
			if (concurrentDictionary == null)
			{
				lock (SPClientSideCachedThirdPartyComponentProvider.cachedQueryNewDictionaryLockObject)
				{
					concurrentDictionary = SPClientSideCachedThirdPartyComponentProvider.CachedQueryResults[tenantId];
					if (concurrentDictionary == null)
					{
						concurrentDictionary = new ConcurrentDictionary<string, SPClientSideComponentQueryResult>();
						SPClientSideCachedThirdPartyComponentProvider.CachedQueryResults[tenantId] = concurrentDictionary;
					}
				}
			}
			return concurrentDictionary;
		}

		// Token: 0x170033D4 RID: 13268
		// (get) Token: 0x0600AA92 RID: 43666 RVA: 0x00448E4C File Offset: 0x0044704C
		private static SPVolatileCache<Guid, DateTime> TenantAppUpdateTime
		{
			get
			{
				if (SPClientSideCachedThirdPartyComponentProvider.tenantAppUpdateTime == null)
				{
					lock (SPClientSideCachedThirdPartyComponentProvider.tenantAppUpdateTimeLockObject)
					{
						if (SPClientSideCachedThirdPartyComponentProvider.tenantAppUpdateTime == null)
						{
							SPClientSideCachedThirdPartyComponentProvider.tenantAppUpdateTime = new SPVolatileCache<Guid, DateTime>();
						}
					}
				}
				return SPClientSideCachedThirdPartyComponentProvider.tenantAppUpdateTime;
			}
		}

		// Token: 0x0600AA93 RID: 43667 RVA: 0x00448EA4 File Offset: 0x004470A4
		private static string GetCacheKey(Guid siteID, Guid componentId, bool isSiteCollectionKey)
		{
			string text;
			if (isSiteCollectionKey)
			{
				text = siteID.ToString() + componentId.ToString();
			}
			else
			{
				text = Guid.Empty.ToString() + componentId.ToString();
			}
			return text;
		}

		// Token: 0x0600AA94 RID: 43668 RVA: 0x00448F00 File Offset: 0x00447100
		private static SPClientSideComponentQueryResult GetQueryResult(Guid tenantId, Guid siteId, Guid componentId)
		{
			string text = SPClientSideCachedThirdPartyComponentProvider.GetCacheKey(siteId, componentId, true);
			ConcurrentDictionary<string, SPClientSideComponentQueryResult> tenantCache = SPClientSideCachedThirdPartyComponentProvider.GetTenantCache(tenantId);
			SPClientSideComponentQueryResult spclientSideComponentQueryResult;
			if (!tenantCache.TryGetValue(text, out spclientSideComponentQueryResult))
			{
				text = SPClientSideCachedThirdPartyComponentProvider.GetCacheKey(siteId, componentId, false);
				if (!tenantCache.TryGetValue(text, out spclientSideComponentQueryResult))
				{
					spclientSideComponentQueryResult = null;
				}
			}
			return spclientSideComponentQueryResult;
		}

		// Token: 0x0600AA95 RID: 43669 RVA: 0x00448F40 File Offset: 0x00447140
		private static void ClearCache(Guid tenantId)
		{
			SPClientSideCachedThirdPartyComponentProvider.GetTenantCache(tenantId).Clear();
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatTenantStorage) && SPClientSideCachedThirdPartyComponentProvider.CachedStorageEntities.ContainsKey(tenantId))
			{
				SPClientSideCachedThirdPartyComponentProvider.CachedStorageEntities[tenantId].Clear();
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatSiteCollectionAppCatalog) && SPClientSideCachedThirdPartyComponentProvider.CachedAllowSiteCollectionAppCatalogs.ContainsKey(tenantId))
			{
				SPClientSideCachedThirdPartyComponentProvider.CachedAllowSiteCollectionAppCatalogs[tenantId] = null;
			}
		}

		// Token: 0x170033D5 RID: 13269
		// (get) Token: 0x0600AA96 RID: 43670 RVA: 0x00448FB0 File Offset: 0x004471B0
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

		// Token: 0x0600AA97 RID: 43671 RVA: 0x00449004 File Offset: 0x00447204
		private static bool EnsureCacheIsValid(SPSiteSubscription subscription)
		{
			Guid id = subscription.Id.Id;
			bool flag = false;
			if (SPClientSideCachedThirdPartyComponentProvider.IsDisableCacheCookieSet)
			{
				ULS.SendTraceTag(22049217U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Not using third party cache because disable cookie is set");
				return false;
			}
			DateTime dateTime = SPClientSideCachedThirdPartyComponentProvider.TenantAppUpdateTime[id];
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(subscription);
			if (settings != null)
			{
				DateTime minValue;
				if (!settings.TryGetProperty("ClientSideAppUpdateTime", out minValue))
				{
					minValue = DateTime.MinValue;
				}
				if (minValue > dateTime)
				{
					SPClientSideCachedThirdPartyComponentProvider.ClearCache(id);
					SPClientSideCachedThirdPartyComponentProvider.TenantAppUpdateTime[id] = minValue;
				}
				else
				{
					flag = true;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(22049218U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Not using third party cache");
			}
			return flag;
		}

		// Token: 0x0600AA98 RID: 43672 RVA: 0x004490A8 File Offset: 0x004472A8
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
				return;
			}
			ULS.SendTraceTag(22049219U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot update last update time because site subscription is null");
		}

		// Token: 0x0600AA99 RID: 43673 RVA: 0x00449114 File Offset: 0x00447314
		internal static void AddQueryResultToCache(SPClientSideComponentQueryResult result, Guid tenantId, Guid siteId, bool isSiteCollectionProvider)
		{
			if (result != null)
			{
				SPClientSideComponentQueryResult spclientSideComponentQueryResult = result.DeepCopy();
				string cacheKey = SPClientSideCachedThirdPartyComponentProvider.GetCacheKey(siteId, spclientSideComponentQueryResult.IdGuid, isSiteCollectionProvider);
				SPClientSideCachedThirdPartyComponentProvider.GetTenantCache(tenantId)[cacheKey] = spclientSideComponentQueryResult;
				if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.LogInfoAboutNotFoundComponents, "2/21/2018", "Log not found component id info"))
				{
					ULS.SendTraceTag(36292380U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding cache key {0} to the cache", new object[] { cacheKey });
				}
			}
		}

		// Token: 0x0600AA9A RID: 43674 RVA: 0x00449180 File Offset: 0x00447380
		internal static void AddDisableCacheCookieToRequest()
		{
			if (HttpContext.Current != null && HttpContext.Current.Response != null && HttpContext.Current.Response.Cookies != null)
			{
				HttpCookie httpCookie = new HttpCookie("ClientSideDisableThirdPartyCache");
				httpCookie.Value = string.Empty;
				TimeSpan timeSpan = new TimeSpan(0, 0, 15, 0);
				httpCookie.Expires = DateTime.Now + timeSpan;
				HttpContext.Current.Response.Cookies.Add(httpCookie);
			}
		}

		// Token: 0x0600AA9B RID: 43675 RVA: 0x004491FC File Offset: 0x004473FC
		internal static int GetNotFoundComponents(SPClientSideComponentQueryResultCollection requests, SPSiteSubscription subscription, Guid siteId)
		{
			if (subscription != null)
			{
				Guid id = subscription.Id.Id;
				int num = 0;
				if (SPClientSideCachedThirdPartyComponentProvider.EnsureCacheIsValid(subscription))
				{
					new Dictionary<string, object>();
					foreach (Guid guid in requests.NotFoundComponents.ToArray<Guid>())
					{
						SPClientSideComponentQueryResult queryResult = SPClientSideCachedThirdPartyComponentProvider.GetQueryResult(id, siteId, guid);
						if (queryResult != null)
						{
							SPClientSideComponentQueryResult spclientSideComponentQueryResult = queryResult.DeepCopy();
							requests.SetQueryResult(spclientSideComponentQueryResult);
							num++;
						}
					}
				}
				return num;
			}
			ULS.SendTraceTag(22049220U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not using third party cache because the site subscription is null");
			return 0;
		}

		// Token: 0x170033D6 RID: 13270
		// (get) Token: 0x0600AA9C RID: 43676 RVA: 0x00449298 File Offset: 0x00447498
		private static SPVolatileCache<Guid, ConcurrentDictionary<Guid, string>> CachedStorageEntities
		{
			get
			{
				if (SPClientSideCachedThirdPartyComponentProvider.cachedStorageEntities == null)
				{
					lock (SPClientSideCachedThirdPartyComponentProvider.cachedStorageEntitiesLockObject)
					{
						if (SPClientSideCachedThirdPartyComponentProvider.cachedStorageEntities == null)
						{
							SPClientSideCachedThirdPartyComponentProvider.cachedStorageEntities = new SPVolatileCache<Guid, ConcurrentDictionary<Guid, string>>();
						}
					}
				}
				return SPClientSideCachedThirdPartyComponentProvider.cachedStorageEntities;
			}
		}

		// Token: 0x0600AA9D RID: 43677 RVA: 0x004492F0 File Offset: 0x004474F0
		internal static void SetStorageEntities(SPSiteSubscription subscription, Guid siteId, string storageEntities)
		{
			if (subscription != null)
			{
				Guid id = subscription.Id.Id;
				ConcurrentDictionary<Guid, string> concurrentDictionary = SPClientSideCachedThirdPartyComponentProvider.CachedStorageEntities[id];
				if (concurrentDictionary == null)
				{
					lock (SPClientSideCachedThirdPartyComponentProvider.cachedStorageEntitiesNewDictionaryLockObject)
					{
						concurrentDictionary = SPClientSideCachedThirdPartyComponentProvider.CachedStorageEntities[id];
						if (concurrentDictionary == null)
						{
							concurrentDictionary = new ConcurrentDictionary<Guid, string>();
							SPClientSideCachedThirdPartyComponentProvider.CachedStorageEntities[id] = concurrentDictionary;
						}
					}
				}
				concurrentDictionary[siteId] = storageEntities;
			}
		}

		// Token: 0x0600AA9E RID: 43678 RVA: 0x00449370 File Offset: 0x00447570
		internal static void SetTenantStorageEntities(SPSiteSubscription subscription, string storageEntities)
		{
			SPClientSideCachedThirdPartyComponentProvider.SetStorageEntities(subscription, SPClientSideCachedThirdPartyComponentProvider.TenantAppCatalogSiteGuid, storageEntities);
		}

		// Token: 0x0600AA9F RID: 43679 RVA: 0x00449380 File Offset: 0x00447580
		internal static bool GetStorageEntities(SPSiteSubscription subscription, Guid siteId, out string storageEntity)
		{
			storageEntity = string.Empty;
			if (subscription == null)
			{
				ULS.SendTraceTag(24511074U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not using third party cache because the site subscription is null");
				return false;
			}
			Guid id = subscription.Id.Id;
			if (!SPClientSideCachedThirdPartyComponentProvider.EnsureCacheIsValid(subscription))
			{
				return false;
			}
			if (SPClientSideCachedThirdPartyComponentProvider.CachedStorageEntities.ContainsKey(id) && SPClientSideCachedThirdPartyComponentProvider.CachedStorageEntities[id].ContainsKey(siteId))
			{
				storageEntity = SPClientSideCachedThirdPartyComponentProvider.CachedStorageEntities[id][siteId];
				return true;
			}
			ULS.SendTraceTag(24511075U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Tenant or site is not cached in storage entities cache");
			return false;
		}

		// Token: 0x0600AAA0 RID: 43680 RVA: 0x00449413 File Offset: 0x00447613
		internal static bool GetTenantStorageEntities(SPSiteSubscription subscription, out string storageEntity)
		{
			return SPClientSideCachedThirdPartyComponentProvider.GetStorageEntities(subscription, SPClientSideCachedThirdPartyComponentProvider.TenantAppCatalogSiteGuid, out storageEntity);
		}

		// Token: 0x0600AAA1 RID: 43681 RVA: 0x00449424 File Offset: 0x00447624
		internal static void SetAllowSiteCollectionAppCatalogs(SPSiteSubscription subscription, HashSet<Guid> allowedSiteIds)
		{
			if (subscription != null)
			{
				Guid id = subscription.Id.Id;
				if (SPClientSideCachedThirdPartyComponentProvider.EnsureCacheIsValid(subscription))
				{
					SPClientSideCachedThirdPartyComponentProvider.CachedAllowSiteCollectionAppCatalogs[id] = allowedSiteIds;
				}
				return;
			}
			ULS.SendTraceTag(25207508U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not using third party cache because the site subscription is null");
		}

		// Token: 0x0600AAA2 RID: 43682 RVA: 0x00449470 File Offset: 0x00447670
		internal static bool TryIsSiteCollectionAppCatalogEnabled(SPSiteSubscription subscription, Guid siteCollectionId, out bool enabled)
		{
			enabled = false;
			if (subscription != null)
			{
				Guid id = subscription.Id.Id;
				if (SPClientSideCachedThirdPartyComponentProvider.EnsureCacheIsValid(subscription) && SPClientSideCachedThirdPartyComponentProvider.CachedAllowSiteCollectionAppCatalogs.ContainsKey(id))
				{
					HashSet<Guid> hashSet = SPClientSideCachedThirdPartyComponentProvider.CachedAllowSiteCollectionAppCatalogs[id];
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
			ULS.SendTraceTag(25207509U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not using third party cache because the site subscription is null");
			return false;
		}

		// Token: 0x170033D7 RID: 13271
		// (get) Token: 0x0600AAA3 RID: 43683 RVA: 0x004494DC File Offset: 0x004476DC
		private static SPVolatileCache<Guid, HashSet<Guid>> CachedAllowSiteCollectionAppCatalogs
		{
			get
			{
				if (SPClientSideCachedThirdPartyComponentProvider.cachedAllowSiteCollectionAppCatalogs == null)
				{
					lock (SPClientSideCachedThirdPartyComponentProvider.cachedAllowSiteCollectionAppCatalogsLockObject)
					{
						if (SPClientSideCachedThirdPartyComponentProvider.cachedAllowSiteCollectionAppCatalogs == null)
						{
							SPClientSideCachedThirdPartyComponentProvider.cachedAllowSiteCollectionAppCatalogs = new SPVolatileCache<Guid, HashSet<Guid>>();
						}
					}
				}
				return SPClientSideCachedThirdPartyComponentProvider.cachedAllowSiteCollectionAppCatalogs;
			}
		}

		// Token: 0x040061C6 RID: 25030
		private const string ClientSideAppUpdateTime = "ClientSideAppUpdateTime";

		// Token: 0x040061C7 RID: 25031
		internal const string DisableCacheCookieId = "ClientSideDisableThirdPartyCache";

		// Token: 0x040061C8 RID: 25032
		private static object cachedQueryResultLockObject = new object();

		// Token: 0x040061C9 RID: 25033
		private static object cachedQueryNewDictionaryLockObject = new object();

		// Token: 0x040061CA RID: 25034
		private static SPVolatileCache<Guid, ConcurrentDictionary<string, SPClientSideComponentQueryResult>> cachedQueryResults;

		// Token: 0x040061CB RID: 25035
		private static object cachedAllowSiteCollectionAppCatalogsLockObject = new object();

		// Token: 0x040061CC RID: 25036
		private static SPVolatileCache<Guid, HashSet<Guid>> cachedAllowSiteCollectionAppCatalogs;

		// Token: 0x040061CD RID: 25037
		private static object tenantAppUpdateTimeLockObject = new object();

		// Token: 0x040061CE RID: 25038
		private static SPVolatileCache<Guid, DateTime> tenantAppUpdateTime;

		// Token: 0x040061CF RID: 25039
		private static object cachedStorageEntitiesLockObject = new object();

		// Token: 0x040061D0 RID: 25040
		private static object cachedStorageEntitiesNewDictionaryLockObject = new object();

		// Token: 0x040061D1 RID: 25041
		private static SPVolatileCache<Guid, ConcurrentDictionary<Guid, string>> cachedStorageEntities;

		// Token: 0x040061D2 RID: 25042
		private static readonly Guid TenantAppCatalogSiteGuid = new Guid("{1003737C-3C85-41E2-A68E-CA2D87F67AA1}");
	}
}

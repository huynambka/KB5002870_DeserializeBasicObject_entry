using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPSiteCache
{
	private static SPVolatileCache<Guid, SPVolatileCache<string, SPSiteLookupInfo>> s_LookupCache = new SPVolatileCache<Guid, SPVolatileCache<string, SPSiteLookupInfo>>("Site Lookup Cache");

	private static SPVolatileCache<Guid, SPSiteLookupInfo> s_LookupIdCache = new SPVolatileCache<Guid, SPSiteLookupInfo>("Site Id Lookup Cache");

	private static SPVolatileCache<string, SPSiteMultiUrlLookupInfo> s_HostHeaderLookupCache = new SPVolatileCache<string, SPSiteMultiUrlLookupInfo>("Host Header Site Lookup Cache");

	internal static bool s_ClearCachesOnNextAccess;

	private static SPSiteFileSystemCache fsCache = null;

	private static bool s_CacheInvalidatorsInitialized = false;

	private static SPSiteCachePerformanceCounter s_SPSiteCachePerformanceCounter = new SPSiteCachePerformanceCounter();

	internal static bool IsFileSystemCacheEnabled
	{
		get
		{
			if (!SPFarm.CheckFlag((ServerDebugFlags)10002))
			{
				return null != SPWebService.ContentService.SiteMapDatabase;
			}
			return false;
		}
	}

	internal static SPSiteFileSystemCache FSCache
	{
		get
		{
			if (fsCache == null)
			{
				fsCache = new SPSiteFileSystemCache();
				fsCache.Initialize();
			}
			return fsCache;
		}
	}

	internal static SPSiteLookupFileSystemCache SiteLookupFSCache => FSCache.SiteLookupCache;

	internal static SPSiteIdLookupFileSystemCache SiteIdLookupFSCache => FSCache.SiteIdLookupCache;

	internal static SPSiteMultiUrlLookupFileSystemCache SiteMultiUrlLookupFSCache => FSCache.SiteMultiUrlLookupCache;

	public static bool Enabled
	{
		set
		{
			s_HostHeaderLookupCache.Enabled = (s_LookupCache.Enabled = (s_LookupIdCache.Enabled = value));
			if (!value)
			{
				ClearAllCaches();
			}
		}
	}

	internal static event SPSiteCacheChangeEventHandler SiteCacheChanged;

	internal static event SPSiteCacheChangeEventHandler SiteCacheDeleted;

	public static bool Lookup(Uri requestUrl, SPWebApplication application, SPUrlZone zone, out SPSiteLookupInfo result, out string rootUrl, out string redirectUrl)
	{
		rootUrl = null;
		result = new SPSiteLookupInfo();
		redirectUrl = null;
		string text = HttpUtility.UrlDecode(requestUrl.AbsolutePath);
		bool flag = false;
		rootUrl = application.Prefixes.FindSiteRoot(text);
		if (rootUrl != null)
		{
			if (!application.Farm.ServerDebugFlags.Contains(25023) || SPAlternateUrl.LookupCore(requestUrl, application.Farm) != null || SPServer.IsLocalAddress(requestUrl.Host, tryDnsLookup: false))
			{
				flag = LookupInCacheAndDatabase(application, rootUrl, ref result);
			}
			else
			{
				ULS.SendTraceTag(6584149u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Medium, "Skipping SPSiteCache.Lookup of server-relative [{0}] for request [{1}] in [{2}]", rootUrl, requestUrl, application);
			}
		}
		if (!flag)
		{
			SPAlternateUrl redirectUrl2 = application.AlternateUrls.GetRedirectUrl(zone);
			if (redirectUrl2 != null)
			{
				StringBuilder stringBuilder = new StringBuilder(redirectUrl2.Uri.GetLeftPart(UriPartial.Authority));
				stringBuilder.Append(text);
				redirectUrl = stringBuilder.ToString();
			}
		}
		return flag;
	}

	public static bool InvalidateCacheEntry(Uri uri, Guid siteId)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		SPWebApplication sPWebApplication = SPWebApplication.Lookup(uri, fallbackToHttpContext: false, skipFillFileSystemCache: true);
		if (sPWebApplication != null)
		{
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(uri, sPWebApplication.Farm);
			string lookupString = GetLookupString(hostHeaderLookupKey, SPHostHeaderSiteUri.SchemeFromUri(uri));
			flag3 = ClearSiteMultiUrlCacheEntry(lookupString);
			if (!flag3 && Lookup(uri, sPWebApplication, SPUrlZone.Default, out var result, out var rootUrl, out var _))
			{
				SPVolatileCache<string, SPSiteLookupInfo> sPVolatileCache = s_LookupCache[sPWebApplication.Id];
				if (sPVolatileCache != null)
				{
					flag = sPVolatileCache.Invalidate(rootUrl);
					if (flag)
					{
						if (IsFileSystemCacheEnabled)
						{
							string combinedSitePathKey = SPSiteFileSystemCacheHelper.GetCombinedSitePathKey(sPWebApplication.Id, rootUrl);
							SiteLookupFSCache.Remove(combinedSitePathKey);
						}
						SPWeb sPWeb = SPControl.TryGetContextWeb(HttpContext.Current);
						if (sPWeb != null && sPWeb.Site.WebApplication.Id.Equals(sPWebApplication.Id))
						{
							sPWeb.Site.SiteId = result.SiteId;
							sPWeb.Site.ContentDatabaseId = result.DatabaseId;
						}
					}
				}
			}
		}
		flag2 = ClearLookupIdCacheEntry(siteId);
		if (!flag && !flag2)
		{
			return flag3;
		}
		return true;
	}

	internal static void InitializeCacheInvalidators()
	{
		if (s_CacheInvalidatorsInitialized)
		{
			return;
		}
		using (SPInitializeOnceLock.AcquireWriterLock())
		{
			if (!s_CacheInvalidatorsInitialized)
			{
				ULS.SendTraceTag(6304791u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Initializing SiteCache invalidators");
				SiteCacheChanged += InvalidateCache;
				SiteCacheDeleted += InvalidateCache;
				s_CacheInvalidatorsInitialized = true;
			}
		}
	}

	internal static void FireSiteCacheChangeEvent(string cacheFileFullPath, SPSiteCacheEntryChangeEvent evt)
	{
		SPSiteCacheChangeEventHandler sPSiteCacheChangeEventHandler = null;
		SPSiteCacheEntryChangeEvent sPSiteCacheEntryChangeEvent = SPSiteCacheEntryChangeEvent.Create;
		switch (evt)
		{
		case SPSiteCacheEntryChangeEvent.Change:
			sPSiteCacheChangeEventHandler = SPSiteCache.SiteCacheChanged;
			sPSiteCacheEntryChangeEvent = SPSiteCacheEntryChangeEvent.Change;
			break;
		case SPSiteCacheEntryChangeEvent.Delete:
			sPSiteCacheChangeEventHandler = SPSiteCache.SiteCacheDeleted;
			sPSiteCacheEntryChangeEvent = SPSiteCacheEntryChangeEvent.Delete;
			break;
		}
		if (sPSiteCacheChangeEventHandler != null)
		{
			string name = string.Format(CultureInfo.InvariantCulture, "FireSiteCacheChangeEvent {0} - {1}", new object[2] { cacheFileFullPath, sPSiteCacheEntryChangeEvent });
			using (new SPTaskUsageMonitoredScope(null, name, TraceSeverity.Verbose))
			{
				SPSiteCacheEntryChangeEventArgs e = new SPSiteCacheEntryChangeEventArgs(SPFarm.Local, cacheFileFullPath, sPSiteCacheEntryChangeEvent);
				sPSiteCacheChangeEventHandler(SPFarm.Local, e);
			}
		}
	}

	private static void InvalidateCache(object sender, SPSiteCacheEntryChangeEventArgs e)
	{
		if (IsFileSystemCacheEnabled)
		{
			ULS.SendTraceTag(6304792u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Invalidate file system site cache entry of type {0}", e.SubCacheType.ToString());
			if (e.SubCacheType == typeof(SPSiteLookupFileSystemCache))
			{
				s_LookupCache[(Guid)e.LookupKey[1]]?.Invalidate((string)e.LookupKey[0]);
			}
			else if (e.SubCacheType == typeof(SPSiteIdLookupFileSystemCache))
			{
				s_LookupIdCache.Invalidate((Guid)e.LookupKey[0]);
			}
			else if (e.SubCacheType == typeof(SPSiteMultiUrlLookupFileSystemCache))
			{
				s_HostHeaderLookupCache.Invalidate((string)e.LookupKey[0]);
			}
			else
			{
				ULS.ShipAssertTag(6304793u, ULSCat.msoulscat_WSS_Topology, false, "Unknown file system site cache type.");
			}
		}
	}

	public static bool LookupInCache(SPVolatileCache<string, SPSiteLookupInfo> cache, string serverRelativeUrl, ref SPSiteLookupInfo retval)
	{
		if (cache == null)
		{
			return false;
		}
		ULS.SendTraceTag(6678111u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "Looking up {0} in in-memory cache.", serverRelativeUrl);
		retval = cache[serverRelativeUrl];
		if (retval != null)
		{
			return retval.SiteId != Guid.Empty;
		}
		return false;
	}

	internal static bool LookupInFileSystemCache(SPWebApplication application, string serverRelativeUrl, ref SPSiteLookupInfo result)
	{
		string combinedSitePathKey = SPSiteFileSystemCacheHelper.GetCombinedSitePathKey(application.Id, serverRelativeUrl);
		ULS.SendTraceTag(6678112u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Looking up {0} with key {1} in file system cache.", serverRelativeUrl, combinedSitePathKey);
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870858u), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "SPSiteCache.LookupInFileSystemCache", new SPExecutionTimeCounter(5u), new SPCPUCycleCounter()))
		{
			result = SiteLookupFSCache[combinedSitePathKey];
		}
		return result != null;
	}

	public static bool LookupInDatabase(SPWebApplication application, string serverRelativeUrl, ref SPSiteLookupInfo result)
	{
		string text = null;
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			text = HttpContext.Current.Request.UserAgent;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "Unknown";
		}
		ULS.SendTraceTag(6678113u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "Looking up {0} in database. UserAgent: {1}", serverRelativeUrl, text);
		result = application.ConfigurationDatabase.LookupSite(application, serverRelativeUrl);
		return result != null;
	}

	public static bool LookupInCacheAndDatabase(SPWebApplication application, string rootUrl, ref SPSiteLookupInfo result)
	{
		SPVolatileCache<string, SPSiteLookupInfo> sPVolatileCache = s_LookupCache[application.Id];
		if (LookupInCache(sPVolatileCache, rootUrl, ref result) && application.ContentDatabases[result.DatabaseId] != null)
		{
			s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupInMemoryCacheHit();
			return true;
		}
		if (IsFileSystemCacheEnabled && LookupInFileSystemCache(application, rootUrl, ref result) && application.ContentDatabases[result.DatabaseId] != null)
		{
			s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupInMemoryCacheMiss();
			s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupFileSystemCacheHit();
			if (sPVolatileCache == null)
			{
				SPVolatileCache<string, SPSiteLookupInfo> sPVolatileCache2 = (s_LookupCache[application.Id] = new SPVolatileCache<string, SPSiteLookupInfo>("Site Lookup SubCache for " + application.Name));
				sPVolatileCache = sPVolatileCache2;
			}
			sPVolatileCache[rootUrl] = result;
			return true;
		}
		if (LookupInDatabase(application, rootUrl, ref result))
		{
			s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupInMemoryCacheMiss();
			s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupFileSystemCacheMiss();
			s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupDatabaseHit();
			if (sPVolatileCache == null)
			{
				SPVolatileCache<string, SPSiteLookupInfo> sPVolatileCache4 = (s_LookupCache[application.Id] = new SPVolatileCache<string, SPSiteLookupInfo>("Site Lookup SubCache for " + application.Name));
				sPVolatileCache = sPVolatileCache4;
			}
			sPVolatileCache[rootUrl] = result;
			if (IsFileSystemCacheEnabled)
			{
				string combinedSitePathKey = SPSiteFileSystemCacheHelper.GetCombinedSitePathKey(application.Id, rootUrl);
				SiteLookupFSCache[combinedSitePathKey] = result;
			}
			return true;
		}
		s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupDatabaseMiss();
		return false;
	}

	public static SPSiteLookupInfo LookupById(Guid id, SPFarm farm)
	{
		if (id == Guid.Empty)
		{
			ULS.SendTraceTag(20046337u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "Skipping the lookup for SPSite with ID null.");
			return null;
		}
		string text = "in-memory cache";
		SPSiteLookupInfo sPSiteLookupInfo = s_LookupIdCache[id];
		if (sPSiteLookupInfo == null)
		{
			if (farm == null)
			{
				throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm"));
			}
			if (IsFileSystemCacheEnabled)
			{
				text = "file-system cache";
				sPSiteLookupInfo = SiteIdLookupFSCache[id];
				if (sPSiteLookupInfo != null)
				{
					s_LookupIdCache[id] = sPSiteLookupInfo;
					s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheMiss();
					s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupFileSystemCacheHit();
				}
			}
			if (sPSiteLookupInfo == null)
			{
				text = "database";
				sPSiteLookupInfo = farm.ConfigurationDatabase.LookupSite(id);
				if (sPSiteLookupInfo != null)
				{
					s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheMiss();
					s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupFileSystemCacheMiss();
					s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupDatabaseHit();
					s_LookupIdCache[id] = sPSiteLookupInfo;
					if (IsFileSystemCacheEnabled)
					{
						SiteIdLookupFSCache[id] = sPSiteLookupInfo;
					}
				}
				else
				{
					s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupDatabaseMiss();
				}
			}
		}
		else
		{
			s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheHit();
		}
		if (sPSiteLookupInfo != null)
		{
			ULS.SendTraceTag(20046338u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "Found SPSite with ID {0}, in {1}. SiteSubscriptionId {2}.", sPSiteLookupInfo.SiteId, text, sPSiteLookupInfo.SiteSubscriptionId);
		}
		else
		{
			ULS.SendTraceTag(20046339u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Could not find SPSite with ID {0}", id);
		}
		return sPSiteLookupInfo;
	}

	internal static string GetLookupString(string hostHeaderLookupKey, SPHostHeaderSiteUriScheme scheme)
	{
		SPWebService contentService = SPWebService.ContentService;
		if (contentService == null)
		{
			throw new InvalidOperationException();
		}
		if (contentService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl)
		{
			return SPHostHeaderSiteUri.GetSchemeString(scheme) + Uri.SchemeDelimiter + hostHeaderLookupKey;
		}
		return hostHeaderLookupKey;
	}

	public static ISPSiteLookupInfo LookupHostHeaderSite(Uri requestUri, SPFarm farm)
	{
		return LookupHostHeaderSite(requestUri, farm, skipFillFileSystemCache: false);
	}

	internal static string GetNegativeSiteMapKeySuffix(Uri uri, SPFarm farm)
	{
		if (uri == null)
		{
			return null;
		}
		bool flag = false;
		string appSiteDomainPrefix = null;
		string subscriptionName = null;
		string appSiteDomainId = null;
		string appWebDomainId = null;
		string text = null;
		string text2 = null;
		SPHostHeaderSiteUriScheme scheme = SPHostHeaderSiteUri.SchemeFromUri(uri);
		text = SPSite.GetHostHeaderLookupKey(uri, farm);
		if (SPUtility.IsAppWebUrl(uri, SPUtility.AppWebUrlParsing.AppSiteDomainPrefix | SPUtility.AppWebUrlParsing.SubscriptionName, ref appSiteDomainPrefix, ref subscriptionName, ref appSiteDomainId, ref appWebDomainId, verifyAppDomain: true))
		{
			return GetLookupString(appSiteDomainPrefix, scheme);
		}
		if (text.Length > 128)
		{
			return null;
		}
		return GetLookupString(text, scheme);
	}

	internal static void RemoveNegativeSiteMapKey(string key)
	{
		try
		{
			if (HttpContext.Current != null && HttpContext.Current.Items.Contains(key))
			{
				ULS.SendTraceTag(20067296u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Removing per-request negative sitemap key '{0}'.", key);
				HttpContext.Current.Items.Remove(key);
				ULS.SendTraceTag(20067297u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Successfully removed per-request negative sitemap key '{0}'.", key);
			}
			else
			{
				ULS.SendTraceTag(20067298u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Could not find negative sitemap key '{0}'. HttpContext is null!", key);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20067299u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Unexpected, "RemoveNegativeSiteMapKey failed with error {0}.", ex.ToString());
		}
	}

	private static bool SkipLookupForUri(Uri requestUri)
	{
		if (!SPGlobal.IsSPO)
		{
			return false;
		}
		if (requestUri == null)
		{
			return true;
		}
		try
		{
			if (requestUri.ToString().StartsWith("urn:schemas-microsoft-com:sharepoint:service", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (requestUri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (requestUri.HostNameType == UriHostNameType.IPv4 || requestUri.HostNameType == UriHostNameType.IPv6)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21610954u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "SkipLookupForUri failed for request uri {0} Exception {1}.", requestUri.ToString(), ex.ToString());
		}
		return false;
	}

	internal static ISPSiteLookupInfo LookupHostHeaderSite(Uri requestUri, SPFarm farm, bool skipFillFileSystemCache)
	{
		if (requestUri == null || requestUri.Host.EndsWith(SPConstants.EdgeProbesURISuffix, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(20046340u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.VerboseEx, "Skipping lookups for Edge Probes.");
			return null;
		}
		if (SkipLookupForUri(requestUri))
		{
			ULS.SendTraceTag(21610955u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.VerboseEx, "Skipping lookups for request Uri {0}.", requestUri.ToString());
			return null;
		}
		Guid guid = Guid.Empty;
		SPSiteLookupInfo sPSiteLookupInfo = null;
		SPSiteMultiUrlLookupInfo sPSiteMultiUrlLookupInfo = null;
		SPHostHeaderSiteUriScheme scheme = SPHostHeaderSiteUri.SchemeFromUri(requestUri);
		SPAppSiteLookupInfoRequestContainer sPAppSiteLookupInfoRequestContainer = null;
		bool flag = false;
		string appSiteDomainPrefix = null;
		string subscriptionName = null;
		string appSiteDomainId = null;
		string appWebDomainId = null;
		string text = null;
		string text2 = null;
		string text3 = null;
		text = SPSite.GetHostHeaderLookupKey(requestUri, farm);
		flag = SPUtility.IsAppWebUrl(requestUri, SPUtility.AppWebUrlParsing.AppSiteDomainPrefix | SPUtility.AppWebUrlParsing.SubscriptionName, ref appSiteDomainPrefix, ref subscriptionName, ref appSiteDomainId, ref appWebDomainId, verifyAppDomain: true);
		if (flag)
		{
			text2 = GetLookupString(appSiteDomainPrefix, scheme);
		}
		else
		{
			if (text.Length > 128)
			{
				return null;
			}
			text2 = GetLookupString(text, scheme);
		}
		text3 = "NegativeSiteMap." + text2;
		if (SPGlobal.IsSPO)
		{
			if (HttpContext.Current != null && HttpContext.Current.Items.Contains(text3))
			{
				ULS.SendTraceTag(20067328u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Return early! Found negative sitemap key in the HttpContext for this Request Uri {0}.", requestUri.ToString());
				return null;
			}
			ULS.SendTraceTag(20067329u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.VerboseEx, "Could not find negative sitemap key in HttpContext for this Request Uri {0}.", requestUri.ToString());
		}
		bool flag2 = false;
		bool flag3 = false;
		string text4 = "in-memory cache";
		sPSiteMultiUrlLookupInfo = s_HostHeaderLookupCache[text2];
		if (sPSiteMultiUrlLookupInfo != null)
		{
			s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheHit();
			guid = sPSiteMultiUrlLookupInfo.SiteId;
			if (guid != Guid.Empty)
			{
				sPSiteLookupInfo = s_LookupIdCache[guid];
				if (sPSiteLookupInfo != null)
				{
					s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheHit();
					if (!flag)
					{
						ULS.SendTraceTag(20046343u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "LookupHostHeaderSite: found SPSiteLookupInfo with lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}.", text2, requestUri.ToString(), text4, sPSiteLookupInfo.SiteSubscriptionId);
						return sPSiteLookupInfo;
					}
					sPAppSiteLookupInfoRequestContainer = SPAppSiteLookupInfoRequestContainer.Create(farm, sPSiteLookupInfo, sPSiteMultiUrlLookupInfo, subscriptionName, requestUri);
					if (sPAppSiteLookupInfoRequestContainer != null)
					{
						SetAppRequestState(HttpContext.Current);
						ULS.SendTraceTag(20046341u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "LookupHostHeaderSite: found appLookupInfo with lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}.", text2, requestUri.ToString(), text4, sPAppSiteLookupInfoRequestContainer.SiteSubscriptionId);
						return sPAppSiteLookupInfoRequestContainer;
					}
					ClearLookupIdCacheEntry(guid);
					sPSiteLookupInfo = null;
					ULS.SendTraceTag(20046342u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: could not find appLookupInfo with lookup string {0} for request Uri {1} in {2}.", text2, requestUri.ToString(), text4);
				}
			}
		}
		else
		{
			flag2 = true;
		}
		if ((guid == Guid.Empty || sPSiteLookupInfo == null) && IsFileSystemCacheEnabled)
		{
			text4 = "File-system cache";
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870859u), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Looking up HostHeaderSite in file system cachee", new SPExecutionTimeCounter(5u), new SPCPUCycleCounter()))
			{
				sPSiteMultiUrlLookupInfo = SiteMultiUrlLookupFSCache[text2];
				if (sPSiteMultiUrlLookupInfo != null)
				{
					if (flag2)
					{
						s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
					}
					s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheHit();
					guid = sPSiteMultiUrlLookupInfo.SiteId;
					if (guid != Guid.Empty)
					{
						sPSiteLookupInfo = s_LookupIdCache[guid];
						if (sPSiteLookupInfo == null)
						{
							sPSiteLookupInfo = SiteIdLookupFSCache[guid];
							if (sPSiteLookupInfo != null)
							{
								s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheMiss();
								s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupFileSystemCacheHit();
								s_LookupIdCache[guid] = sPSiteLookupInfo;
							}
						}
						else
						{
							s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheHit();
						}
						if (sPSiteLookupInfo != null)
						{
							if (!flag)
							{
								if (sPSiteLookupInfo != null)
								{
									ULS.SendTraceTag(20046346u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "LookupHostHeaderSite: found SPSiteLookupInfo with lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}.", text2, ULSSanitizer.SanitizeAbsoluteUri(requestUri), text4, sPSiteLookupInfo.SiteSubscriptionId);
								}
								else
								{
									ULS.SendTraceTag(20046347u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: could not find SPSiteLookupInfo with lookup string {0} for request Uri {1} in {2}.", text2, ULSSanitizer.SanitizeAbsoluteUri(requestUri), text4);
								}
								return sPSiteLookupInfo;
							}
							sPAppSiteLookupInfoRequestContainer = SPAppSiteLookupInfoRequestContainer.Create(farm, sPSiteLookupInfo, sPSiteMultiUrlLookupInfo, subscriptionName, requestUri);
							if (sPAppSiteLookupInfoRequestContainer != null)
							{
								SetAppRequestState(HttpContext.Current);
								ULS.SendTraceTag(20046344u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: found appLookupInfo with lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}.", text2, ULSSanitizer.SanitizeAbsoluteUri(requestUri), text4, sPAppSiteLookupInfoRequestContainer.SiteSubscriptionId);
								return sPAppSiteLookupInfoRequestContainer;
							}
							ClearLookupIdCacheEntry(guid);
							sPSiteLookupInfo = null;
							ULS.SendTraceTag(20046345u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: could not find appLookupInfo with lookup string {0} for request Uri {1} in {2}.", text2, ULSSanitizer.SanitizeAbsoluteUri(requestUri), text4);
						}
					}
				}
				else
				{
					flag3 = true;
				}
			}
		}
		if (guid == Guid.Empty || sPSiteLookupInfo == null)
		{
			text4 = $"Database Using site lookup provider: {((farm == null || farm.ConfigurationDatabase == null || farm.ConfigurationDatabase.SiteLookupProvider == null) ? null : farm.ConfigurationDatabase.SiteLookupProvider)}";
			if (flag)
			{
				sPSiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookupAppSiteDomainPrefixSiteIdAndZone(appSiteDomainPrefix, scheme);
				if (sPSiteMultiUrlLookupInfo != null)
				{
					guid = sPSiteMultiUrlLookupInfo.SiteId;
					if (Guid.Empty != guid)
					{
						if (flag2)
						{
							s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
						}
						if (flag3)
						{
							s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
						}
						s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
						s_HostHeaderLookupCache[text2] = sPSiteMultiUrlLookupInfo;
						if (IsFileSystemCacheEnabled)
						{
							SiteMultiUrlLookupFSCache[text2] = sPSiteMultiUrlLookupInfo;
						}
						ClearLookupIdCacheEntry(guid);
					}
					else
					{
						s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseMiss();
					}
				}
			}
			else
			{
				SPWebService contentService = SPWebService.ContentService;
				if (contentService == null)
				{
					throw new InvalidOperationException();
				}
				if (contentService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl)
				{
					sPSiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookUpHostHeaderSiteIdAndZone(text, scheme);
					if (sPSiteMultiUrlLookupInfo != null)
					{
						guid = sPSiteMultiUrlLookupInfo.SiteId;
						if (Guid.Empty != guid)
						{
							if (flag2)
							{
								s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
							}
							if (flag3)
							{
								s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
							}
							s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
							s_HostHeaderLookupCache[text2] = sPSiteMultiUrlLookupInfo;
							if (IsFileSystemCacheEnabled)
							{
								SiteMultiUrlLookupFSCache[text2] = sPSiteMultiUrlLookupInfo;
							}
							ClearLookupIdCacheEntry(guid);
						}
						else
						{
							s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseMiss();
							string text5 = null;
							if (HttpContext.Current != null && HttpContext.Current.Request != null)
							{
								text5 = HttpContext.Current.Request.UserAgent;
							}
							if (string.IsNullOrEmpty(text5))
							{
								text5 = "Unknown";
							}
							ULS.SendTraceTag(20046348u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "LookupHostHeaderSite: could not find SPSiteLookupInfo for host-header site-based multi-url lookup string {0} for request Uri {1} in {2}. UserAgent: {3}", text2, ULSSanitizer.SanitizeAbsoluteUri(requestUri), text4, text5);
							if (SPGlobal.IsSPO)
							{
								if (HttpContext.Current != null)
								{
									HttpContext.Current.Items[text3] = string.Empty;
									ULS.SendTraceTag(20067330u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "Site not found in sitmap db! Setting negative sitemap key '{0}' for this Request Uri {1}.", text3, requestUri.ToString());
								}
								else
								{
									ULS.SendTraceTag(20067331u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "HttpContext is null! Could not set the negative sitemap key for Request Uri {0}.", requestUri.ToString());
								}
							}
							if (SPGlobal.IsSPO && HttpContext.Current != null && SPEdgeHeaderManager.IsRequestFromEdge(HttpContext.Current))
							{
								SPEdgeHeaderManager.HandleEdgeCacheFlushHeader(HttpContext.Current, requestUri);
							}
						}
					}
				}
				else
				{
					ULS.SendTraceTag(6624768u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LookupHostHeaderSite: Using site lookup provider {0} for multi-url lookup string {1} for request Uri {2}.", (farm == null || farm.ConfigurationDatabase == null || farm.ConfigurationDatabase.SiteLookupProvider == null || farm.ConfigurationDatabase.SiteLookupProviderMultiUrl == null) ? null : farm.ConfigurationDatabase.SiteLookupProviderMultiUrl, text2, ULSSanitizer.SanitizeAbsoluteUri(requestUri));
					sPSiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookupHostHeaderSiteInfo(text);
					if (sPSiteMultiUrlLookupInfo != null)
					{
						guid = sPSiteMultiUrlLookupInfo.SiteId;
						if (guid != Guid.Empty)
						{
							if (flag2)
							{
								s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
							}
							if (flag3)
							{
								s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
							}
							s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
							s_HostHeaderLookupCache[text2] = sPSiteMultiUrlLookupInfo;
							if (IsFileSystemCacheEnabled)
							{
								SiteMultiUrlLookupFSCache[text2] = sPSiteMultiUrlLookupInfo;
							}
							ClearLookupIdCacheEntry(guid);
						}
					}
					else
					{
						s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseMiss();
					}
				}
			}
		}
		if (guid != Guid.Empty)
		{
			sPSiteLookupInfo = LookupById(guid, farm);
			if (sPSiteLookupInfo != null && flag)
			{
				sPAppSiteLookupInfoRequestContainer = SPAppSiteLookupInfoRequestContainer.Create(farm, sPSiteLookupInfo, sPSiteMultiUrlLookupInfo, subscriptionName, requestUri);
			}
		}
		if (sPAppSiteLookupInfoRequestContainer != null)
		{
			SetAppRequestState(HttpContext.Current);
			ULS.SendTraceTag(20046349u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: found appLookupInfo for lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}", text2, ULSSanitizer.SanitizeAbsoluteUri(requestUri), text4, sPAppSiteLookupInfoRequestContainer.SiteSubscriptionId);
			return sPAppSiteLookupInfoRequestContainer;
		}
		if (sPSiteLookupInfo != null)
		{
			ULS.SendTraceTag(20046350u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: found SPSiteLookupInfo with lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}.", text2, ULSSanitizer.SanitizeAbsoluteUri(requestUri), text4, sPSiteLookupInfo.SiteSubscriptionId);
		}
		return sPSiteLookupInfo;
	}

	private static void SetAppRequestState(HttpContext httpContext)
	{
		if (httpContext != null && (httpContext.Request.FilePath.EndsWith(".htm", StringComparison.OrdinalIgnoreCase) || httpContext.Request.FilePath.EndsWith(".html", StringComparison.OrdinalIgnoreCase)))
		{
			httpContext.Items[SPRequestModule.AllowFramingFlag] = true;
		}
	}

	internal static SPUrlZone LookupZoneForAppIsolatedDomainForPathBasedSites(Uri requestUri)
	{
		SPUrlZone sPUrlZone = SPUrlZone.Default;
		if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains)
		{
			string host = requestUri.Host;
			int num = host.IndexOf('.');
			if (-1 == num || num + 1 >= host.Length)
			{
				throw new InvalidOperationException();
			}
			if (!SPUtility.IsConfiguredAppDomain(host.Substring(num + 1), requestUri.Port, out var isFarmAppDomain, out var appDomain))
			{
				throw new InvalidOperationException();
			}
			if (isFarmAppDomain)
			{
				return SPUrlZone.Default;
			}
			return appDomain.UrlZone;
		}
		return SPUrlZone.Default;
	}

	public static SPUrlZone LookupZoneForHostHeaderSite(Uri requestUri, SPFarm farm)
	{
		SPWebService contentService = SPWebService.ContentService;
		if (contentService.RequestRoutingMode != SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl && !contentService.SupportMultipleAppDomains)
		{
			return SPUrlZone.Default;
		}
		SPSiteMultiUrlLookupInfo multiUrlLookupInfoForHostHeaderSite = GetMultiUrlLookupInfoForHostHeaderSite(requestUri, farm);
		return multiUrlLookupInfoForHostHeaderSite.Zone;
	}

	public static SPSiteMultiUrlLookupInfo GetMultiUrlLookupInfoForHostHeaderSite(Uri requestUri, SPFarm farm)
	{
		SPSiteMultiUrlLookupInfo sPSiteMultiUrlLookupInfo = null;
		SPHostHeaderSiteUriScheme scheme = SPHostHeaderSiteUri.SchemeFromUri(requestUri);
		bool flag = false;
		string appSiteDomainPrefix = null;
		string text = null;
		string text2 = null;
		text = SPSite.GetHostHeaderLookupKey(requestUri, farm);
		flag = SPUtility.IsAppWebUrl2(requestUri, ref appSiteDomainPrefix);
		text2 = ((!flag) ? GetLookupString(text, scheme) : GetLookupString(appSiteDomainPrefix, scheme));
		sPSiteMultiUrlLookupInfo = s_HostHeaderLookupCache[text2];
		if (sPSiteMultiUrlLookupInfo != null)
		{
			s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheHit();
		}
		if (sPSiteMultiUrlLookupInfo == null && IsFileSystemCacheEnabled)
		{
			sPSiteMultiUrlLookupInfo = SiteMultiUrlLookupFSCache[text2];
			if (sPSiteMultiUrlLookupInfo != null)
			{
				s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
				s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheHit();
				s_HostHeaderLookupCache[text2] = sPSiteMultiUrlLookupInfo;
			}
		}
		if (sPSiteMultiUrlLookupInfo != null)
		{
			if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains && flag && sPSiteMultiUrlLookupInfo.SiteUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				sPSiteMultiUrlLookupInfo.Zone = LookupZoneForAppIsolatedDomainForPathBasedSites(requestUri);
			}
			return sPSiteMultiUrlLookupInfo;
		}
		if (flag)
		{
			sPSiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookupAppSiteDomainPrefixSiteIdAndZone(appSiteDomainPrefix, scheme);
			if (sPSiteMultiUrlLookupInfo != null && sPSiteMultiUrlLookupInfo.SiteId != Guid.Empty)
			{
				s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
				s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
				s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
				s_HostHeaderLookupCache[text2] = sPSiteMultiUrlLookupInfo;
				if (IsFileSystemCacheEnabled)
				{
					SiteMultiUrlLookupFSCache[text2] = sPSiteMultiUrlLookupInfo;
				}
				ClearLookupIdCacheEntry(sPSiteMultiUrlLookupInfo.SiteId);
				if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains && sPSiteMultiUrlLookupInfo.SiteUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					sPSiteMultiUrlLookupInfo.Zone = LookupZoneForAppIsolatedDomainForPathBasedSites(requestUri);
				}
				return sPSiteMultiUrlLookupInfo;
			}
		}
		else
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService == null)
			{
				throw new InvalidOperationException();
			}
			if (contentService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl)
			{
				sPSiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookUpHostHeaderSiteIdAndZone(text, scheme);
				if (sPSiteMultiUrlLookupInfo != null && sPSiteMultiUrlLookupInfo.SiteId != Guid.Empty)
				{
					s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
					s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
					s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
					s_HostHeaderLookupCache[text2] = sPSiteMultiUrlLookupInfo;
					if (IsFileSystemCacheEnabled)
					{
						SiteMultiUrlLookupFSCache[text2] = sPSiteMultiUrlLookupInfo;
					}
					ClearLookupIdCacheEntry(sPSiteMultiUrlLookupInfo.SiteId);
					return sPSiteMultiUrlLookupInfo;
				}
			}
			else
			{
				sPSiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookupHostHeaderSiteInfo(text);
				if (sPSiteMultiUrlLookupInfo != null && sPSiteMultiUrlLookupInfo.SiteId != Guid.Empty)
				{
					s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
					s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
					s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
					s_HostHeaderLookupCache[text2] = sPSiteMultiUrlLookupInfo;
					if (IsFileSystemCacheEnabled)
					{
						SiteMultiUrlLookupFSCache[text2] = sPSiteMultiUrlLookupInfo;
					}
					ClearLookupIdCacheEntry(sPSiteMultiUrlLookupInfo.SiteId);
					return sPSiteMultiUrlLookupInfo;
				}
			}
		}
		s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseMiss();
		throw new InvalidOperationException();
	}

	public static void ClearLookupCache()
	{
		ULS.SendTraceTag(4763905u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Lookup cache cleared.");
		s_LookupCache.Clear();
	}

	public static bool ClearLookupIdCacheEntry(Guid siteId)
	{
		bool flag = false;
		ULS.SendTraceTag(6678145u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Invalidating memory cache for SPSite with ID {0}.", siteId);
		flag = s_LookupIdCache.Invalidate(siteId);
		ULS.SendTraceTag(6678146u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "Invalidation result for memory cache for SPSite with ID {0} was {1}.", siteId, flag);
		if (IsFileSystemCacheEnabled)
		{
			ULS.SendTraceTag(6678147u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Invalidating file system cache for SPSite with ID {0}.", siteId);
			SiteIdLookupFSCache.Remove(siteId);
		}
		return flag;
	}

	public static bool ClearSiteMultiUrlCacheEntry(string lookupString)
	{
		bool flag = false;
		flag = s_HostHeaderLookupCache.Invalidate(lookupString);
		ULS.SendTraceTag(6907665u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "Invalidation result for MEMORY MultiUrl cache for entry {0} was {1}.", lookupString, flag);
		if (IsFileSystemCacheEnabled)
		{
			ULS.SendTraceTag(6907666u, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Invalidating FILE SYSTEM MultiUrl cache for entry {0}.", lookupString);
			SiteMultiUrlLookupFSCache.Remove(lookupString);
		}
		return flag;
	}

	public static void ClearLookupIdCache()
	{
		ULS.SendTraceTag(4763906u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LookupId cache cleared.");
		s_LookupIdCache.Clear();
	}

	public static void ClearAllLookupCaches()
	{
		ClearLookupCache();
		ClearLookupIdCache();
	}

	public static void ClearAllCaches()
	{
		ULS.SendTraceTag(4763907u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "All sitemap caches cleared.");
		ClearAllLookupCaches();
		s_HostHeaderLookupCache.Clear();
	}

	public static bool Validate()
	{
		if (s_ClearCachesOnNextAccess)
		{
			s_ClearCachesOnNextAccess = false;
			ClearAllLookupCaches();
		}
		return true;
	}

	internal static void BootstrapFileSystemSiteCache()
	{
	}

	internal static void GetPerformanceCounters(out long totalSiteIdLookupInMemoryCacheHit, out long totalSiteIdLookupInMemoryCacheMiss, out long totalSiteIdLookupFileSystemCacheHit, out long totalSiteIdLookupFileSystemCacheMiss, out long totalSiteIdLookupDatabaseHit, out long totalSiteIdLookupDatabaseMiss, out long totalWebAppIdLookupInMemoryCacheHit, out long totalWebAppIdLookupInMemoryCacheMiss, out long totalWebAppIdLookupFileSystemCacheHit, out long totalWebAppIdLookupFileSystemCacheMiss, out long totalWebAppIdLookupDatabaseHit, out long totalWebAppIdLookupDatabaseMiss, out long totalHNSCLookupInMemoryCacheHit, out long totalHNSCLookupInMemoryCacheMiss, out long totalHNSCLookupFileSystemCacheHit, out long totalHNSCLookupFileSystemCacheMiss, out long totalHNSCLookupDatabaseHit, out long totalHNSCLookupDatabaseMiss)
	{
		totalSiteIdLookupInMemoryCacheHit = s_SPSiteCachePerformanceCounter.TotalSiteIdLookupInMemoryCacheHit;
		totalSiteIdLookupInMemoryCacheMiss = s_SPSiteCachePerformanceCounter.TotalSiteIdLookupInMemoryCacheMiss;
		totalSiteIdLookupFileSystemCacheHit = s_SPSiteCachePerformanceCounter.TotalSiteIdLookupFileSystemCacheHit;
		totalSiteIdLookupFileSystemCacheMiss = s_SPSiteCachePerformanceCounter.TotalSiteIdLookupFileSystemCacheMiss;
		totalSiteIdLookupDatabaseHit = s_SPSiteCachePerformanceCounter.TotalSiteIdLookupDatabaseHit;
		totalSiteIdLookupDatabaseMiss = s_SPSiteCachePerformanceCounter.TotalSiteIdLookupDatabaseMiss;
		totalWebAppIdLookupInMemoryCacheHit = s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupInMemoryCacheHit;
		totalWebAppIdLookupInMemoryCacheMiss = s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupInMemoryCacheMiss;
		totalWebAppIdLookupFileSystemCacheHit = s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupFileSystemCacheHit;
		totalWebAppIdLookupFileSystemCacheMiss = s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupFileSystemCacheMiss;
		totalWebAppIdLookupDatabaseHit = s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupDatabaseHit;
		totalWebAppIdLookupDatabaseMiss = s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupDatabaseMiss;
		totalHNSCLookupInMemoryCacheHit = s_SPSiteCachePerformanceCounter.TotalHNSCLookupInMemoryCacheHit;
		totalHNSCLookupInMemoryCacheMiss = s_SPSiteCachePerformanceCounter.TotalHNSCLookupInMemoryCacheMiss;
		totalHNSCLookupFileSystemCacheHit = s_SPSiteCachePerformanceCounter.TotalHNSCLookupFileSystemCacheHit;
		totalHNSCLookupFileSystemCacheMiss = s_SPSiteCachePerformanceCounter.TotalHNSCLookupFileSystemCacheMiss;
		totalHNSCLookupDatabaseHit = s_SPSiteCachePerformanceCounter.TotalHNSCLookupDatabaseHit;
		totalHNSCLookupDatabaseMiss = s_SPSiteCachePerformanceCounter.TotalHNSCLookupDatabaseMiss;
	}
}

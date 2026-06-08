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

namespace Microsoft.SharePoint
{
	// Token: 0x0200166D RID: 5741
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class SPSiteCache
	{
		// Token: 0x17004732 RID: 18226
		// (get) Token: 0x0600E903 RID: 59651 RVA: 0x005B2154 File Offset: 0x005B0354
		internal static bool IsFileSystemCacheEnabled
		{
			get
			{
				return !SPFarm.CheckFlag(ServerDebugFlags.DisableFileSystemSiteCache) && null != SPWebService.ContentService.SiteMapDatabase;
			}
		}

		// Token: 0x17004733 RID: 18227
		// (get) Token: 0x0600E904 RID: 59652 RVA: 0x005B2174 File Offset: 0x005B0374
		internal static SPSiteFileSystemCache FSCache
		{
			get
			{
				if (SPSiteCache.fsCache == null)
				{
					SPSiteCache.fsCache = new SPSiteFileSystemCache();
					SPSiteCache.fsCache.Initialize();
				}
				return SPSiteCache.fsCache;
			}
		}

		// Token: 0x17004734 RID: 18228
		// (get) Token: 0x0600E905 RID: 59653 RVA: 0x005B2196 File Offset: 0x005B0396
		internal static SPSiteLookupFileSystemCache SiteLookupFSCache
		{
			get
			{
				return SPSiteCache.FSCache.SiteLookupCache;
			}
		}

		// Token: 0x17004735 RID: 18229
		// (get) Token: 0x0600E906 RID: 59654 RVA: 0x005B21A2 File Offset: 0x005B03A2
		internal static SPSiteIdLookupFileSystemCache SiteIdLookupFSCache
		{
			get
			{
				return SPSiteCache.FSCache.SiteIdLookupCache;
			}
		}

		// Token: 0x17004736 RID: 18230
		// (get) Token: 0x0600E907 RID: 59655 RVA: 0x005B21AE File Offset: 0x005B03AE
		internal static SPSiteMultiUrlLookupFileSystemCache SiteMultiUrlLookupFSCache
		{
			get
			{
				return SPSiteCache.FSCache.SiteMultiUrlLookupCache;
			}
		}

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x0600E908 RID: 59656 RVA: 0x005B21BC File Offset: 0x005B03BC
		// (remove) Token: 0x0600E909 RID: 59657 RVA: 0x005B21F0 File Offset: 0x005B03F0
		internal static event SPSiteCacheChangeEventHandler SiteCacheChanged;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x0600E90A RID: 59658 RVA: 0x005B2224 File Offset: 0x005B0424
		// (remove) Token: 0x0600E90B RID: 59659 RVA: 0x005B2258 File Offset: 0x005B0458
		internal static event SPSiteCacheChangeEventHandler SiteCacheDeleted;

		// Token: 0x0600E90C RID: 59660 RVA: 0x005B228C File Offset: 0x005B048C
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
				if (!application.Farm.ServerDebugFlags.Contains(25023) || SPAlternateUrl.LookupCore(requestUrl, application.Farm) != null || SPServer.IsLocalAddress(requestUrl.Host, false))
				{
					flag = SPSiteCache.LookupInCacheAndDatabase(application, rootUrl, ref result);
				}
				else
				{
					ULS.SendTraceTag(6584149U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Medium, "Skipping SPSiteCache.Lookup of server-relative [{0}] for request [{1}] in [{2}]", new object[] { rootUrl, requestUrl, application });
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

		// Token: 0x0600E90D RID: 59661 RVA: 0x005B2374 File Offset: 0x005B0574
		public static bool InvalidateCacheEntry(Uri uri, Guid siteId)
		{
			bool flag = false;
			bool flag2 = false;
			SPWebApplication spwebApplication = SPWebApplication.Lookup(uri, false, true);
			if (spwebApplication != null)
			{
				string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(uri, spwebApplication.Farm);
				string lookupString = SPSiteCache.GetLookupString(hostHeaderLookupKey, SPHostHeaderSiteUri.SchemeFromUri(uri));
				flag2 = SPSiteCache.ClearSiteMultiUrlCacheEntry(lookupString);
				SPSiteLookupInfo spsiteLookupInfo;
				string text;
				string text2;
				if (!flag2 && SPSiteCache.Lookup(uri, spwebApplication, SPUrlZone.Default, out spsiteLookupInfo, out text, out text2))
				{
					SPVolatileCache<string, SPSiteLookupInfo> spvolatileCache = SPSiteCache.s_LookupCache[spwebApplication.Id];
					if (spvolatileCache != null)
					{
						flag = spvolatileCache.Invalidate(text);
						if (flag)
						{
							if (SPSiteCache.IsFileSystemCacheEnabled)
							{
								string combinedSitePathKey = SPSiteFileSystemCacheHelper.GetCombinedSitePathKey(spwebApplication.Id, text);
								SPSiteCache.SiteLookupFSCache.Remove(combinedSitePathKey);
							}
							SPWeb spweb = SPControl.TryGetContextWeb(HttpContext.Current);
							if (spweb != null && spweb.Site.WebApplication.Id.Equals(spwebApplication.Id))
							{
								spweb.Site.SiteId = spsiteLookupInfo.SiteId;
								spweb.Site.ContentDatabaseId = spsiteLookupInfo.DatabaseId;
							}
						}
					}
				}
			}
			bool flag3 = SPSiteCache.ClearLookupIdCacheEntry(siteId);
			return flag || flag3 || flag2;
		}

		// Token: 0x0600E90E RID: 59662 RVA: 0x005B248C File Offset: 0x005B068C
		internal static void InitializeCacheInvalidators()
		{
			if (!SPSiteCache.s_CacheInvalidatorsInitialized)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (!SPSiteCache.s_CacheInvalidatorsInitialized)
					{
						ULS.SendTraceTag(6304791U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Initializing SiteCache invalidators");
						SPSiteCache.SiteCacheChanged += SPSiteCache.InvalidateCache;
						SPSiteCache.SiteCacheDeleted += SPSiteCache.InvalidateCache;
						SPSiteCache.s_CacheInvalidatorsInitialized = true;
					}
				}
			}
		}

		// Token: 0x0600E90F RID: 59663 RVA: 0x005B2508 File Offset: 0x005B0708
		internal static void FireSiteCacheChangeEvent(string cacheFileFullPath, SPSiteCacheEntryChangeEvent evt)
		{
			SPSiteCacheChangeEventHandler spsiteCacheChangeEventHandler = null;
			SPSiteCacheEntryChangeEvent spsiteCacheEntryChangeEvent = SPSiteCacheEntryChangeEvent.Create;
			switch (evt)
			{
			case SPSiteCacheEntryChangeEvent.Change:
				spsiteCacheChangeEventHandler = SPSiteCache.SiteCacheChanged;
				spsiteCacheEntryChangeEvent = SPSiteCacheEntryChangeEvent.Change;
				break;
			case SPSiteCacheEntryChangeEvent.Delete:
				spsiteCacheChangeEventHandler = SPSiteCache.SiteCacheDeleted;
				spsiteCacheEntryChangeEvent = SPSiteCacheEntryChangeEvent.Delete;
				break;
			}
			if (spsiteCacheChangeEventHandler != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "FireSiteCacheChangeEvent {0} - {1}", new object[] { cacheFileFullPath, spsiteCacheEntryChangeEvent });
				using (new SPTaskUsageMonitoredScope(null, text, TraceSeverity.Verbose))
				{
					SPSiteCacheEntryChangeEventArgs e = new SPSiteCacheEntryChangeEventArgs(SPFarm.Local, cacheFileFullPath, spsiteCacheEntryChangeEvent);
					spsiteCacheChangeEventHandler(SPFarm.Local, e);
				}
			}
		}

		// Token: 0x0600E910 RID: 59664 RVA: 0x005B25B0 File Offset: 0x005B07B0
		private static void InvalidateCache(object sender, SPSiteCacheEntryChangeEventArgs e)
		{
			if (SPSiteCache.IsFileSystemCacheEnabled)
			{
				ULS.SendTraceTag(6304792U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Invalidate file system site cache entry of type {0}", new object[] { e.SubCacheType.ToString() });
				if (e.SubCacheType == typeof(SPSiteLookupFileSystemCache))
				{
					SPVolatileCache<string, SPSiteLookupInfo> spvolatileCache = SPSiteCache.s_LookupCache[(Guid)e.LookupKey[1]];
					if (spvolatileCache != null)
					{
						spvolatileCache.Invalidate((string)e.LookupKey[0]);
						return;
					}
				}
				else
				{
					if (e.SubCacheType == typeof(SPSiteIdLookupFileSystemCache))
					{
						SPSiteCache.s_LookupIdCache.Invalidate((Guid)e.LookupKey[0]);
						return;
					}
					if (e.SubCacheType == typeof(SPSiteMultiUrlLookupFileSystemCache))
					{
						SPSiteCache.s_HostHeaderLookupCache.Invalidate((string)e.LookupKey[0]);
						return;
					}
					ULS.ShipAssertTag(6304793U, ULSCat.msoulscat_WSS_Topology, false, "Unknown file system site cache type.", new object[0]);
				}
			}
		}

		// Token: 0x0600E911 RID: 59665 RVA: 0x005B26B8 File Offset: 0x005B08B8
		public static bool LookupInCache(SPVolatileCache<string, SPSiteLookupInfo> cache, string serverRelativeUrl, ref SPSiteLookupInfo retval)
		{
			if (cache == null)
			{
				return false;
			}
			ULS.SendTraceTag(6678111U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "Looking up {0} in in-memory cache.", new object[] { serverRelativeUrl });
			retval = cache[serverRelativeUrl];
			return retval != null && retval.SiteId != Guid.Empty;
		}

		// Token: 0x0600E912 RID: 59666 RVA: 0x005B270C File Offset: 0x005B090C
		internal static bool LookupInFileSystemCache(SPWebApplication application, string serverRelativeUrl, ref SPSiteLookupInfo result)
		{
			string combinedSitePathKey = SPSiteFileSystemCacheHelper.GetCombinedSitePathKey(application.Id, serverRelativeUrl);
			ULS.SendTraceTag(6678112U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Looking up {0} with key {1} in file system cache.", new object[] { serverRelativeUrl, combinedSitePathKey });
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870858U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "SPSiteCache.LookupInFileSystemCache", new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(5U),
				new SPCPUCycleCounter()
			}))
			{
				result = SPSiteCache.SiteLookupFSCache[combinedSitePathKey];
			}
			return result != null;
		}

		// Token: 0x0600E913 RID: 59667 RVA: 0x005B27B4 File Offset: 0x005B09B4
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
			ULS.SendTraceTag(6678113U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "Looking up {0} in database. UserAgent: {1}", new object[] { serverRelativeUrl, text });
			result = application.ConfigurationDatabase.LookupSite(application, serverRelativeUrl);
			return result != null;
		}

		// Token: 0x0600E914 RID: 59668 RVA: 0x005B2834 File Offset: 0x005B0A34
		public static bool LookupInCacheAndDatabase(SPWebApplication application, string rootUrl, ref SPSiteLookupInfo result)
		{
			SPVolatileCache<string, SPSiteLookupInfo> spvolatileCache = SPSiteCache.s_LookupCache[application.Id];
			if (SPSiteCache.LookupInCache(spvolatileCache, rootUrl, ref result) && application.ContentDatabases[result.DatabaseId] != null)
			{
				SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupInMemoryCacheHit();
				return true;
			}
			if (SPSiteCache.IsFileSystemCacheEnabled && SPSiteCache.LookupInFileSystemCache(application, rootUrl, ref result) && application.ContentDatabases[result.DatabaseId] != null)
			{
				SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupInMemoryCacheMiss();
				SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupFileSystemCacheHit();
				if (spvolatileCache == null)
				{
					spvolatileCache = (SPSiteCache.s_LookupCache[application.Id] = new SPVolatileCache<string, SPSiteLookupInfo>("Site Lookup SubCache for " + application.Name));
				}
				spvolatileCache[rootUrl] = result;
				return true;
			}
			if (SPSiteCache.LookupInDatabase(application, rootUrl, ref result))
			{
				SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupInMemoryCacheMiss();
				SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupFileSystemCacheMiss();
				SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupDatabaseHit();
				if (spvolatileCache == null)
				{
					spvolatileCache = (SPSiteCache.s_LookupCache[application.Id] = new SPVolatileCache<string, SPSiteLookupInfo>("Site Lookup SubCache for " + application.Name));
				}
				spvolatileCache[rootUrl] = result;
				if (SPSiteCache.IsFileSystemCacheEnabled)
				{
					string combinedSitePathKey = SPSiteFileSystemCacheHelper.GetCombinedSitePathKey(application.Id, rootUrl);
					SPSiteCache.SiteLookupFSCache[combinedSitePathKey] = result;
				}
				return true;
			}
			SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalWebAppIdLookupDatabaseMiss();
			return false;
		}

		// Token: 0x0600E915 RID: 59669 RVA: 0x005B2984 File Offset: 0x005B0B84
		public static SPSiteLookupInfo LookupById(Guid id, SPFarm farm)
		{
			if (id == Guid.Empty)
			{
				ULS.SendTraceTag(20046337U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "Skipping the lookup for SPSite with ID null.");
				return null;
			}
			string text = "in-memory cache";
			SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.s_LookupIdCache[id];
			if (spsiteLookupInfo == null)
			{
				if (farm == null)
				{
					throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm", new object[0]));
				}
				if (SPSiteCache.IsFileSystemCacheEnabled)
				{
					text = "file-system cache";
					spsiteLookupInfo = SPSiteCache.SiteIdLookupFSCache[id];
					if (spsiteLookupInfo != null)
					{
						SPSiteCache.s_LookupIdCache[id] = spsiteLookupInfo;
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheMiss();
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupFileSystemCacheHit();
					}
				}
				if (spsiteLookupInfo == null)
				{
					text = "database";
					spsiteLookupInfo = farm.ConfigurationDatabase.LookupSite(id);
					if (spsiteLookupInfo != null)
					{
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheMiss();
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupFileSystemCacheMiss();
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupDatabaseHit();
						SPSiteCache.s_LookupIdCache[id] = spsiteLookupInfo;
						if (SPSiteCache.IsFileSystemCacheEnabled)
						{
							SPSiteCache.SiteIdLookupFSCache[id] = spsiteLookupInfo;
						}
					}
					else
					{
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupDatabaseMiss();
					}
				}
			}
			else
			{
				SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheHit();
			}
			if (spsiteLookupInfo != null)
			{
				ULS.SendTraceTag(20046338U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "Found SPSite with ID {0}, in {1}. SiteSubscriptionId {2}.", new object[] { spsiteLookupInfo.SiteId, text, spsiteLookupInfo.SiteSubscriptionId });
			}
			else
			{
				ULS.SendTraceTag(20046339U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Could not find SPSite with ID {0}", new object[] { id });
			}
			return spsiteLookupInfo;
		}

		// Token: 0x0600E916 RID: 59670 RVA: 0x005B2B04 File Offset: 0x005B0D04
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

		// Token: 0x0600E917 RID: 59671 RVA: 0x005B2B42 File Offset: 0x005B0D42
		public static ISPSiteLookupInfo LookupHostHeaderSite(Uri requestUri, SPFarm farm)
		{
			return SPSiteCache.LookupHostHeaderSite(requestUri, farm, false);
		}

		// Token: 0x0600E918 RID: 59672 RVA: 0x005B2B4C File Offset: 0x005B0D4C
		internal static string GetNegativeSiteMapKeySuffix(Uri uri, SPFarm farm)
		{
			if (uri == null)
			{
				return null;
			}
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(uri);
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(uri, farm);
			bool flag = SPUtility.IsAppWebUrl(uri, SPUtility.AppWebUrlParsing.AppSiteDomainPrefix | SPUtility.AppWebUrlParsing.SubscriptionName, ref text, ref text2, ref text3, ref text4, true);
			string text5;
			if (flag)
			{
				text5 = SPSiteCache.GetLookupString(text, sphostHeaderSiteUriScheme);
			}
			else
			{
				if (hostHeaderLookupKey.Length > 128)
				{
					return null;
				}
				text5 = SPSiteCache.GetLookupString(hostHeaderLookupKey, sphostHeaderSiteUriScheme);
			}
			return text5;
		}

		// Token: 0x0600E919 RID: 59673 RVA: 0x005B2BC4 File Offset: 0x005B0DC4
		internal static void RemoveNegativeSiteMapKey(string key)
		{
			try
			{
				if (HttpContext.Current != null && HttpContext.Current.Items.Contains(key))
				{
					ULS.SendTraceTag(20067296U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Removing per-request negative sitemap key '{0}'.", new object[] { key });
					HttpContext.Current.Items.Remove(key);
					ULS.SendTraceTag(20067297U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Successfully removed per-request negative sitemap key '{0}'.", new object[] { key });
				}
				else
				{
					ULS.SendTraceTag(20067298U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Could not find negative sitemap key '{0}'. HttpContext is null!", new object[] { key });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20067299U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Unexpected, "RemoveNegativeSiteMapKey failed with error {0}.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600E91A RID: 59674 RVA: 0x005B2CA4 File Offset: 0x005B0EA4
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
				ULS.SendTraceTag(21610954U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "SkipLookupForUri failed for request uri {0} Exception {1}.", new object[]
				{
					requestUri.ToString(),
					ex.ToString()
				});
			}
			return false;
		}

		// Token: 0x0600E91B RID: 59675 RVA: 0x005B2D54 File Offset: 0x005B0F54
		internal static ISPSiteLookupInfo LookupHostHeaderSite(Uri requestUri, SPFarm farm, bool skipFillFileSystemCache)
		{
			if (requestUri == null || requestUri.Host.EndsWith(SPConstants.EdgeProbesURISuffix, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(20046340U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.VerboseEx, "Skipping lookups for Edge Probes.");
				return null;
			}
			if (SPSiteCache.SkipLookupForUri(requestUri))
			{
				ULS.SendTraceTag(21610955U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.VerboseEx, "Skipping lookups for request Uri {0}.", new object[] { requestUri.ToString() });
				return null;
			}
			Guid guid = Guid.Empty;
			SPSiteLookupInfo spsiteLookupInfo = null;
			SPSiteMultiUrlLookupInfo spsiteMultiUrlLookupInfo = null;
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(requestUri);
			SPAppSiteLookupInfoRequestContainer spappSiteLookupInfoRequestContainer = null;
			bool flag = false;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			string text7 = null;
			text5 = SPSite.GetHostHeaderLookupKey(requestUri, farm);
			flag = SPUtility.IsAppWebUrl(requestUri, SPUtility.AppWebUrlParsing.AppSiteDomainPrefix | SPUtility.AppWebUrlParsing.SubscriptionName, ref text, ref text2, ref text3, ref text4, true);
			if (flag)
			{
				text6 = SPSiteCache.GetLookupString(text, sphostHeaderSiteUriScheme);
			}
			else
			{
				if (text5.Length > 128)
				{
					return null;
				}
				text6 = SPSiteCache.GetLookupString(text5, sphostHeaderSiteUriScheme);
			}
			text7 = "NegativeSiteMap." + text6;
			if (SPGlobal.IsSPO)
			{
				if (HttpContext.Current != null && HttpContext.Current.Items.Contains(text7))
				{
					ULS.SendTraceTag(20067328U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Return early! Found negative sitemap key in the HttpContext for this Request Uri {0}.", new object[] { requestUri.ToString() });
					return null;
				}
				ULS.SendTraceTag(20067329U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.VerboseEx, "Could not find negative sitemap key in HttpContext for this Request Uri {0}.", new object[] { requestUri.ToString() });
			}
			bool flag2 = false;
			bool flag3 = false;
			string text8 = "in-memory cache";
			spsiteMultiUrlLookupInfo = SPSiteCache.s_HostHeaderLookupCache[text6];
			if (spsiteMultiUrlLookupInfo != null)
			{
				SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheHit();
				guid = spsiteMultiUrlLookupInfo.SiteId;
				if (guid != Guid.Empty)
				{
					spsiteLookupInfo = SPSiteCache.s_LookupIdCache[guid];
					if (spsiteLookupInfo != null)
					{
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheHit();
						if (!flag)
						{
							ULS.SendTraceTag(20046343U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "LookupHostHeaderSite: found SPSiteLookupInfo with lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}.", new object[]
							{
								text6,
								requestUri.ToString(),
								text8,
								spsiteLookupInfo.SiteSubscriptionId
							});
							return spsiteLookupInfo;
						}
						spappSiteLookupInfoRequestContainer = SPAppSiteLookupInfoRequestContainer.Create(farm, spsiteLookupInfo, spsiteMultiUrlLookupInfo, text2, requestUri);
						if (spappSiteLookupInfoRequestContainer != null)
						{
							SPSiteCache.SetAppRequestState(HttpContext.Current);
							ULS.SendTraceTag(20046341U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "LookupHostHeaderSite: found appLookupInfo with lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}.", new object[]
							{
								text6,
								requestUri.ToString(),
								text8,
								spappSiteLookupInfoRequestContainer.SiteSubscriptionId
							});
							return spappSiteLookupInfoRequestContainer;
						}
						SPSiteCache.ClearLookupIdCacheEntry(guid);
						spsiteLookupInfo = null;
						ULS.SendTraceTag(20046342U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: could not find appLookupInfo with lookup string {0} for request Uri {1} in {2}.", new object[]
						{
							text6,
							requestUri.ToString(),
							text8
						});
					}
				}
			}
			else
			{
				flag2 = true;
			}
			if ((guid == Guid.Empty || spsiteLookupInfo == null) && SPSiteCache.IsFileSystemCacheEnabled)
			{
				text8 = "File-system cache";
				using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870859U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Looking up HostHeaderSite in file system cachee", new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(5U),
					new SPCPUCycleCounter()
				}))
				{
					spsiteMultiUrlLookupInfo = SPSiteCache.SiteMultiUrlLookupFSCache[text6];
					if (spsiteMultiUrlLookupInfo != null)
					{
						if (flag2)
						{
							SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
						}
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheHit();
						guid = spsiteMultiUrlLookupInfo.SiteId;
						if (guid != Guid.Empty)
						{
							spsiteLookupInfo = SPSiteCache.s_LookupIdCache[guid];
							if (spsiteLookupInfo == null)
							{
								spsiteLookupInfo = SPSiteCache.SiteIdLookupFSCache[guid];
								if (spsiteLookupInfo != null)
								{
									SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheMiss();
									SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupFileSystemCacheHit();
									SPSiteCache.s_LookupIdCache[guid] = spsiteLookupInfo;
								}
							}
							else
							{
								SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalSiteIdLookupInMemoryCacheHit();
							}
							if (spsiteLookupInfo != null)
							{
								if (!flag)
								{
									if (spsiteLookupInfo != null)
									{
										ULS.SendTraceTag(20046346U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "LookupHostHeaderSite: found SPSiteLookupInfo with lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}.", new object[]
										{
											text6,
											ULSSanitizer.SanitizeAbsoluteUri(requestUri),
											text8,
											spsiteLookupInfo.SiteSubscriptionId
										});
									}
									else
									{
										ULS.SendTraceTag(20046347U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: could not find SPSiteLookupInfo with lookup string {0} for request Uri {1} in {2}.", new object[]
										{
											text6,
											ULSSanitizer.SanitizeAbsoluteUri(requestUri),
											text8
										});
									}
									return spsiteLookupInfo;
								}
								spappSiteLookupInfoRequestContainer = SPAppSiteLookupInfoRequestContainer.Create(farm, spsiteLookupInfo, spsiteMultiUrlLookupInfo, text2, requestUri);
								if (spappSiteLookupInfoRequestContainer != null)
								{
									SPSiteCache.SetAppRequestState(HttpContext.Current);
									ULS.SendTraceTag(20046344U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: found appLookupInfo with lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}.", new object[]
									{
										text6,
										ULSSanitizer.SanitizeAbsoluteUri(requestUri),
										text8,
										spappSiteLookupInfoRequestContainer.SiteSubscriptionId
									});
									return spappSiteLookupInfoRequestContainer;
								}
								SPSiteCache.ClearLookupIdCacheEntry(guid);
								spsiteLookupInfo = null;
								ULS.SendTraceTag(20046345U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: could not find appLookupInfo with lookup string {0} for request Uri {1} in {2}.", new object[]
								{
									text6,
									ULSSanitizer.SanitizeAbsoluteUri(requestUri),
									text8
								});
							}
						}
					}
					else
					{
						flag3 = true;
					}
				}
			}
			if (guid == Guid.Empty || spsiteLookupInfo == null)
			{
				text8 = string.Format("Database Using site lookup provider: {0}", (farm == null || farm.ConfigurationDatabase == null || farm.ConfigurationDatabase.SiteLookupProvider == null) ? null : farm.ConfigurationDatabase.SiteLookupProvider);
				if (flag)
				{
					spsiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookupAppSiteDomainPrefixSiteIdAndZone(text, sphostHeaderSiteUriScheme);
					if (spsiteMultiUrlLookupInfo != null)
					{
						guid = spsiteMultiUrlLookupInfo.SiteId;
						if (Guid.Empty != guid)
						{
							if (flag2)
							{
								SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
							}
							if (flag3)
							{
								SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
							}
							SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
							SPSiteCache.s_HostHeaderLookupCache[text6] = spsiteMultiUrlLookupInfo;
							if (SPSiteCache.IsFileSystemCacheEnabled)
							{
								SPSiteCache.SiteMultiUrlLookupFSCache[text6] = spsiteMultiUrlLookupInfo;
							}
							SPSiteCache.ClearLookupIdCacheEntry(guid);
						}
						else
						{
							SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseMiss();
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
						spsiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookUpHostHeaderSiteIdAndZone(text5, sphostHeaderSiteUriScheme);
						if (spsiteMultiUrlLookupInfo != null)
						{
							guid = spsiteMultiUrlLookupInfo.SiteId;
							if (Guid.Empty != guid)
							{
								if (flag2)
								{
									SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
								}
								if (flag3)
								{
									SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
								}
								SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
								SPSiteCache.s_HostHeaderLookupCache[text6] = spsiteMultiUrlLookupInfo;
								if (SPSiteCache.IsFileSystemCacheEnabled)
								{
									SPSiteCache.SiteMultiUrlLookupFSCache[text6] = spsiteMultiUrlLookupInfo;
								}
								SPSiteCache.ClearLookupIdCacheEntry(guid);
							}
							else
							{
								SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseMiss();
								string text9 = null;
								if (HttpContext.Current != null && HttpContext.Current.Request != null)
								{
									text9 = HttpContext.Current.Request.UserAgent;
								}
								if (string.IsNullOrEmpty(text9))
								{
									text9 = "Unknown";
								}
								ULS.SendTraceTag(20046348U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "LookupHostHeaderSite: could not find SPSiteLookupInfo for host-header site-based multi-url lookup string {0} for request Uri {1} in {2}. UserAgent: {3}", new object[]
								{
									text6,
									ULSSanitizer.SanitizeAbsoluteUri(requestUri),
									text8,
									text9
								});
								if (SPGlobal.IsSPO)
								{
									if (HttpContext.Current != null)
									{
										HttpContext.Current.Items[text7] = string.Empty;
										ULS.SendTraceTag(20067330U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "Site not found in sitmap db! Setting negative sitemap key '{0}' for this Request Uri {1}.", new object[]
										{
											text7,
											requestUri.ToString()
										});
									}
									else
									{
										ULS.SendTraceTag(20067331U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "HttpContext is null! Could not set the negative sitemap key for Request Uri {0}.", new object[] { requestUri.ToString() });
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
						ULS.SendTraceTag(6624768U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LookupHostHeaderSite: Using site lookup provider {0} for multi-url lookup string {1} for request Uri {2}.", new object[]
						{
							(farm == null || farm.ConfigurationDatabase == null || farm.ConfigurationDatabase.SiteLookupProvider == null || farm.ConfigurationDatabase.SiteLookupProviderMultiUrl == null) ? null : farm.ConfigurationDatabase.SiteLookupProviderMultiUrl,
							text6,
							ULSSanitizer.SanitizeAbsoluteUri(requestUri)
						});
						spsiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookupHostHeaderSiteInfo(text5);
						if (spsiteMultiUrlLookupInfo != null)
						{
							guid = spsiteMultiUrlLookupInfo.SiteId;
							if (guid != Guid.Empty)
							{
								if (flag2)
								{
									SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
								}
								if (flag3)
								{
									SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
								}
								SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
								SPSiteCache.s_HostHeaderLookupCache[text6] = spsiteMultiUrlLookupInfo;
								if (SPSiteCache.IsFileSystemCacheEnabled)
								{
									SPSiteCache.SiteMultiUrlLookupFSCache[text6] = spsiteMultiUrlLookupInfo;
								}
								SPSiteCache.ClearLookupIdCacheEntry(guid);
							}
						}
						else
						{
							SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseMiss();
						}
					}
				}
			}
			if (guid != Guid.Empty)
			{
				spsiteLookupInfo = SPSiteCache.LookupById(guid, farm);
				if (spsiteLookupInfo != null && flag)
				{
					spappSiteLookupInfoRequestContainer = SPAppSiteLookupInfoRequestContainer.Create(farm, spsiteLookupInfo, spsiteMultiUrlLookupInfo, text2, requestUri);
				}
			}
			if (spappSiteLookupInfoRequestContainer != null)
			{
				SPSiteCache.SetAppRequestState(HttpContext.Current);
				ULS.SendTraceTag(20046349U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: found appLookupInfo for lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}", new object[]
				{
					text6,
					ULSSanitizer.SanitizeAbsoluteUri(requestUri),
					text8,
					spappSiteLookupInfoRequestContainer.SiteSubscriptionId
				});
				return spappSiteLookupInfoRequestContainer;
			}
			if (spsiteLookupInfo != null)
			{
				ULS.SendTraceTag(20046350U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "LookupHostHeaderSite: found SPSiteLookupInfo with lookup string {0} for request Uri {1} in {2}. SiteSubscriptionId {3}.", new object[]
				{
					text6,
					ULSSanitizer.SanitizeAbsoluteUri(requestUri),
					text8,
					spsiteLookupInfo.SiteSubscriptionId
				});
			}
			return spsiteLookupInfo;
		}

		// Token: 0x0600E91C RID: 59676 RVA: 0x005B36E8 File Offset: 0x005B18E8
		private static void SetAppRequestState(HttpContext httpContext)
		{
			if (httpContext == null)
			{
				return;
			}
			if (httpContext.Request.FilePath.EndsWith(".htm", StringComparison.OrdinalIgnoreCase) || httpContext.Request.FilePath.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
			{
				httpContext.Items[SPRequestModule.AllowFramingFlag] = true;
			}
		}

		// Token: 0x0600E91D RID: 59677 RVA: 0x005B3740 File Offset: 0x005B1940
		internal static SPUrlZone LookupZoneForAppIsolatedDomainForPathBasedSites(Uri requestUri)
		{
			SPUrlZone spurlZone;
			if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains)
			{
				string host = requestUri.Host;
				int num = host.IndexOf('.');
				if (-1 == num || num + 1 >= host.Length)
				{
					throw new InvalidOperationException();
				}
				bool flag;
				SPAppDomain spappDomain;
				if (!SPUtility.IsConfiguredAppDomain(host.Substring(num + 1), requestUri.Port, out flag, out spappDomain))
				{
					throw new InvalidOperationException();
				}
				if (flag)
				{
					spurlZone = SPUrlZone.Default;
				}
				else
				{
					spurlZone = spappDomain.UrlZone;
				}
			}
			else
			{
				spurlZone = SPUrlZone.Default;
			}
			return spurlZone;
		}

		// Token: 0x0600E91E RID: 59678 RVA: 0x005B37C4 File Offset: 0x005B19C4
		public static SPUrlZone LookupZoneForHostHeaderSite(Uri requestUri, SPFarm farm)
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService.RequestRoutingMode != SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl && !contentService.SupportMultipleAppDomains)
			{
				return SPUrlZone.Default;
			}
			SPSiteMultiUrlLookupInfo multiUrlLookupInfoForHostHeaderSite = SPSiteCache.GetMultiUrlLookupInfoForHostHeaderSite(requestUri, farm);
			return multiUrlLookupInfoForHostHeaderSite.Zone;
		}

		// Token: 0x0600E91F RID: 59679 RVA: 0x005B37F8 File Offset: 0x005B19F8
		public static SPSiteMultiUrlLookupInfo GetMultiUrlLookupInfoForHostHeaderSite(Uri requestUri, SPFarm farm)
		{
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(requestUri);
			string text = null;
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(requestUri, farm);
			bool flag = SPUtility.IsAppWebUrl2(requestUri, ref text);
			string text2;
			if (flag)
			{
				text2 = SPSiteCache.GetLookupString(text, sphostHeaderSiteUriScheme);
			}
			else
			{
				text2 = SPSiteCache.GetLookupString(hostHeaderLookupKey, sphostHeaderSiteUriScheme);
			}
			SPSiteMultiUrlLookupInfo spsiteMultiUrlLookupInfo = SPSiteCache.s_HostHeaderLookupCache[text2];
			if (spsiteMultiUrlLookupInfo != null)
			{
				SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheHit();
			}
			if (spsiteMultiUrlLookupInfo == null && SPSiteCache.IsFileSystemCacheEnabled)
			{
				spsiteMultiUrlLookupInfo = SPSiteCache.SiteMultiUrlLookupFSCache[text2];
				if (spsiteMultiUrlLookupInfo != null)
				{
					SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
					SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheHit();
					SPSiteCache.s_HostHeaderLookupCache[text2] = spsiteMultiUrlLookupInfo;
				}
			}
			if (spsiteMultiUrlLookupInfo != null)
			{
				if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains && flag && spsiteMultiUrlLookupInfo.SiteUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					spsiteMultiUrlLookupInfo.Zone = SPSiteCache.LookupZoneForAppIsolatedDomainForPathBasedSites(requestUri);
				}
				return spsiteMultiUrlLookupInfo;
			}
			if (flag)
			{
				spsiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookupAppSiteDomainPrefixSiteIdAndZone(text, sphostHeaderSiteUriScheme);
				if (spsiteMultiUrlLookupInfo != null && spsiteMultiUrlLookupInfo.SiteId != Guid.Empty)
				{
					SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
					SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
					SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
					SPSiteCache.s_HostHeaderLookupCache[text2] = spsiteMultiUrlLookupInfo;
					if (SPSiteCache.IsFileSystemCacheEnabled)
					{
						SPSiteCache.SiteMultiUrlLookupFSCache[text2] = spsiteMultiUrlLookupInfo;
					}
					SPSiteCache.ClearLookupIdCacheEntry(spsiteMultiUrlLookupInfo.SiteId);
					if (SPWebService.ContentService != null && SPWebService.ContentService.SupportMultipleAppDomains && spsiteMultiUrlLookupInfo.SiteUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						spsiteMultiUrlLookupInfo.Zone = SPSiteCache.LookupZoneForAppIsolatedDomainForPathBasedSites(requestUri);
					}
					return spsiteMultiUrlLookupInfo;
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
					spsiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookUpHostHeaderSiteIdAndZone(hostHeaderLookupKey, sphostHeaderSiteUriScheme);
					if (spsiteMultiUrlLookupInfo != null && spsiteMultiUrlLookupInfo.SiteId != Guid.Empty)
					{
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
						SPSiteCache.s_HostHeaderLookupCache[text2] = spsiteMultiUrlLookupInfo;
						if (SPSiteCache.IsFileSystemCacheEnabled)
						{
							SPSiteCache.SiteMultiUrlLookupFSCache[text2] = spsiteMultiUrlLookupInfo;
						}
						SPSiteCache.ClearLookupIdCacheEntry(spsiteMultiUrlLookupInfo.SiteId);
						return spsiteMultiUrlLookupInfo;
					}
				}
				else
				{
					spsiteMultiUrlLookupInfo = farm.ConfigurationDatabase.LookupHostHeaderSiteInfo(hostHeaderLookupKey);
					if (spsiteMultiUrlLookupInfo != null && spsiteMultiUrlLookupInfo.SiteId != Guid.Empty)
					{
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupInMemoryCacheMiss();
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupFileSystemCacheMiss();
						SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseHit();
						SPSiteCache.s_HostHeaderLookupCache[text2] = spsiteMultiUrlLookupInfo;
						if (SPSiteCache.IsFileSystemCacheEnabled)
						{
							SPSiteCache.SiteMultiUrlLookupFSCache[text2] = spsiteMultiUrlLookupInfo;
						}
						SPSiteCache.ClearLookupIdCacheEntry(spsiteMultiUrlLookupInfo.SiteId);
						return spsiteMultiUrlLookupInfo;
					}
				}
			}
			SPSiteCache.s_SPSiteCachePerformanceCounter.IncrementTotalHNSCLookupDatabaseMiss();
			throw new InvalidOperationException();
		}

		// Token: 0x0600E920 RID: 59680 RVA: 0x005B3AA2 File Offset: 0x005B1CA2
		public static void ClearLookupCache()
		{
			ULS.SendTraceTag(4763905U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Lookup cache cleared.");
			SPSiteCache.s_LookupCache.Clear();
		}

		// Token: 0x0600E921 RID: 59681 RVA: 0x005B3AC4 File Offset: 0x005B1CC4
		public static bool ClearLookupIdCacheEntry(Guid siteId)
		{
			ULS.SendTraceTag(6678145U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Invalidating memory cache for SPSite with ID {0}.", new object[] { siteId });
			bool flag = SPSiteCache.s_LookupIdCache.Invalidate(siteId);
			ULS.SendTraceTag(6678146U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "Invalidation result for memory cache for SPSite with ID {0} was {1}.", new object[] { siteId, flag });
			if (SPSiteCache.IsFileSystemCacheEnabled)
			{
				ULS.SendTraceTag(6678147U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Invalidating file system cache for SPSite with ID {0}.", new object[] { siteId });
				SPSiteCache.SiteIdLookupFSCache.Remove(siteId);
			}
			return flag;
		}

		// Token: 0x0600E922 RID: 59682 RVA: 0x005B3B74 File Offset: 0x005B1D74
		public static bool ClearSiteMultiUrlCacheEntry(string lookupString)
		{
			bool flag = SPSiteCache.s_HostHeaderLookupCache.Invalidate(lookupString);
			ULS.SendTraceTag(6907665U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "Invalidation result for MEMORY MultiUrl cache for entry {0} was {1}.", new object[] { lookupString, flag });
			if (SPSiteCache.IsFileSystemCacheEnabled)
			{
				ULS.SendTraceTag(6907666U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Invalidating FILE SYSTEM MultiUrl cache for entry {0}.", new object[] { lookupString });
				SPSiteCache.SiteMultiUrlLookupFSCache.Remove(lookupString);
			}
			return flag;
		}

		// Token: 0x0600E923 RID: 59683 RVA: 0x005B3BF0 File Offset: 0x005B1DF0
		public static void ClearLookupIdCache()
		{
			ULS.SendTraceTag(4763906U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LookupId cache cleared.");
			SPSiteCache.s_LookupIdCache.Clear();
		}

		// Token: 0x0600E924 RID: 59684 RVA: 0x005B3C12 File Offset: 0x005B1E12
		public static void ClearAllLookupCaches()
		{
			SPSiteCache.ClearLookupCache();
			SPSiteCache.ClearLookupIdCache();
		}

		// Token: 0x0600E925 RID: 59685 RVA: 0x005B3C1E File Offset: 0x005B1E1E
		public static void ClearAllCaches()
		{
			ULS.SendTraceTag(4763907U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "All sitemap caches cleared.");
			SPSiteCache.ClearAllLookupCaches();
			SPSiteCache.s_HostHeaderLookupCache.Clear();
		}

		// Token: 0x17004737 RID: 18231
		// (set) Token: 0x0600E926 RID: 59686 RVA: 0x005B3C48 File Offset: 0x005B1E48
		public static bool Enabled
		{
			set
			{
				SPCache<string, SPSiteMultiUrlLookupInfo> spcache = SPSiteCache.s_HostHeaderLookupCache;
				SPCache<Guid, SPVolatileCache<string, SPSiteLookupInfo>> spcache2 = SPSiteCache.s_LookupCache;
				SPSiteCache.s_LookupIdCache.Enabled = value;
				spcache2.Enabled = value;
				spcache.Enabled = value;
				if (!value)
				{
					SPSiteCache.ClearAllCaches();
				}
			}
		}

		// Token: 0x0600E927 RID: 59687 RVA: 0x005B3C82 File Offset: 0x005B1E82
		public static bool Validate()
		{
			if (SPSiteCache.s_ClearCachesOnNextAccess)
			{
				SPSiteCache.s_ClearCachesOnNextAccess = false;
				SPSiteCache.ClearAllLookupCaches();
			}
			return true;
		}

		// Token: 0x0600E928 RID: 59688 RVA: 0x005B3C97 File Offset: 0x005B1E97
		internal static void BootstrapFileSystemSiteCache()
		{
		}

		// Token: 0x0600E929 RID: 59689 RVA: 0x005B3C9C File Offset: 0x005B1E9C
		internal static void GetPerformanceCounters(out long totalSiteIdLookupInMemoryCacheHit, out long totalSiteIdLookupInMemoryCacheMiss, out long totalSiteIdLookupFileSystemCacheHit, out long totalSiteIdLookupFileSystemCacheMiss, out long totalSiteIdLookupDatabaseHit, out long totalSiteIdLookupDatabaseMiss, out long totalWebAppIdLookupInMemoryCacheHit, out long totalWebAppIdLookupInMemoryCacheMiss, out long totalWebAppIdLookupFileSystemCacheHit, out long totalWebAppIdLookupFileSystemCacheMiss, out long totalWebAppIdLookupDatabaseHit, out long totalWebAppIdLookupDatabaseMiss, out long totalHNSCLookupInMemoryCacheHit, out long totalHNSCLookupInMemoryCacheMiss, out long totalHNSCLookupFileSystemCacheHit, out long totalHNSCLookupFileSystemCacheMiss, out long totalHNSCLookupDatabaseHit, out long totalHNSCLookupDatabaseMiss)
		{
			totalSiteIdLookupInMemoryCacheHit = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalSiteIdLookupInMemoryCacheHit;
			totalSiteIdLookupInMemoryCacheMiss = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalSiteIdLookupInMemoryCacheMiss;
			totalSiteIdLookupFileSystemCacheHit = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalSiteIdLookupFileSystemCacheHit;
			totalSiteIdLookupFileSystemCacheMiss = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalSiteIdLookupFileSystemCacheMiss;
			totalSiteIdLookupDatabaseHit = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalSiteIdLookupDatabaseHit;
			totalSiteIdLookupDatabaseMiss = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalSiteIdLookupDatabaseMiss;
			totalWebAppIdLookupInMemoryCacheHit = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupInMemoryCacheHit;
			totalWebAppIdLookupInMemoryCacheMiss = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupInMemoryCacheMiss;
			totalWebAppIdLookupFileSystemCacheHit = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupFileSystemCacheHit;
			totalWebAppIdLookupFileSystemCacheMiss = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupFileSystemCacheMiss;
			totalWebAppIdLookupDatabaseHit = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupDatabaseHit;
			totalWebAppIdLookupDatabaseMiss = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalWebAppIdLookupDatabaseMiss;
			totalHNSCLookupInMemoryCacheHit = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalHNSCLookupInMemoryCacheHit;
			totalHNSCLookupInMemoryCacheMiss = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalHNSCLookupInMemoryCacheMiss;
			totalHNSCLookupFileSystemCacheHit = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalHNSCLookupFileSystemCacheHit;
			totalHNSCLookupFileSystemCacheMiss = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalHNSCLookupFileSystemCacheMiss;
			totalHNSCLookupDatabaseHit = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalHNSCLookupDatabaseHit;
			totalHNSCLookupDatabaseMiss = SPSiteCache.s_SPSiteCachePerformanceCounter.TotalHNSCLookupDatabaseMiss;
		}

		// Token: 0x04009285 RID: 37509
		private static SPVolatileCache<Guid, SPVolatileCache<string, SPSiteLookupInfo>> s_LookupCache = new SPVolatileCache<Guid, SPVolatileCache<string, SPSiteLookupInfo>>("Site Lookup Cache");

		// Token: 0x04009286 RID: 37510
		private static SPVolatileCache<Guid, SPSiteLookupInfo> s_LookupIdCache = new SPVolatileCache<Guid, SPSiteLookupInfo>("Site Id Lookup Cache");

		// Token: 0x04009287 RID: 37511
		private static SPVolatileCache<string, SPSiteMultiUrlLookupInfo> s_HostHeaderLookupCache = new SPVolatileCache<string, SPSiteMultiUrlLookupInfo>("Host Header Site Lookup Cache");

		// Token: 0x04009288 RID: 37512
		internal static bool s_ClearCachesOnNextAccess;

		// Token: 0x04009289 RID: 37513
		private static SPSiteFileSystemCache fsCache = null;

		// Token: 0x0400928A RID: 37514
		private static bool s_CacheInvalidatorsInitialized = false;

		// Token: 0x0400928B RID: 37515
		private static SPSiteCachePerformanceCounter s_SPSiteCachePerformanceCounter = new SPSiteCachePerformanceCounter();
	}
}

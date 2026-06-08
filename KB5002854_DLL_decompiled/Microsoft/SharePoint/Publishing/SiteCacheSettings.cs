using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SiteCacheSettings
{
	internal const string PropNamePrefix = "SCS__";

	internal const string PropNameEnableCache = "EnableCache";

	internal const string PropNameEnableDebuggingOutput = "EnableDebuggingOutput";

	internal const string PropNameAllowAreaPageOverrides = "AllowAreaPageOverrides";

	internal const string PropNameAllowLayoutPageOverrides = "AllowLayoutPageOverrides";

	internal const string PropNameAnonymousPageCacheProfileUrl = "AnonymousPageCacheProfileUrl";

	internal const string PropNameAuthenticatedPageCacheProfileUrl = "AuthenticatedPageCacheProfileUrl";

	internal const string PropNameMaxObjectCacheSize = "MaxObjectCacheSize";

	internal const string PropNameCreateCachePerRequest = "CreateCachePerRequest";

	internal const string PropNameObjectCacheFlushCount = "ObjectCacheFlushCount";

	internal const string PropNameBlobCacheFlushCount = "blobcacheflushcount";

	internal const string PropNameIsImportInProgress = "IsImportInProgress";

	internal const string PropNameLastImportStatusUpdateTicks = "LastImportStatusUpdateTicks";

	internal const string PropNameCBQFlushOnSiteChange = "CBQFlushOnSiteChange";

	internal const string PropNameCBQFlushOnTimeChange = "CBQFlushOnTimeChange";

	internal const string PropNameCBQTimeToLive = "CBQTimeToLive";

	internal const string PropNameCBQMultiplier = "CBQMultiplier";

	private bool enableCache;

	private bool enableDebuggingOutput;

	private bool allowAreaPageOverrides;

	private bool allowLayoutPageOverrides;

	private string anonymousPageCacheProfileUrl = "";

	private string authenticatedPageCacheProfileUrl = "";

	private int objectCacheSize = 10000;

	private bool createCachePerRequest;

	private bool isImportInProgress;

	private long lastImportStatusUpdateTicks;

	private int farmCacheFlushCount;

	private int farmBlobCacheFlushCount;

	private bool cbqFlushOnSiteChange;

	private bool cbqFlushOnTimeChange = true;

	private int cbqTimeToLive = 60;

	private int cbqMultiplier = 3;

	private static readonly long ImportCacheThrashPreventionFactor = TimeSpan.FromMinutes(5.0).Ticks;

	private static readonly long ImportStatusUpdateTimeoutThreshold = TimeSpan.FromMinutes(10.0).Ticks;

	public bool EnableCache => enableCache;

	public bool EnableDebuggingOutput => enableDebuggingOutput;

	public bool AllowPublishingWebPageOverrides => allowAreaPageOverrides;

	public bool AllowLayoutPageOverrides => allowLayoutPageOverrides;

	internal bool CreateCachePerRequest => createCachePerRequest;

	public int ObjectCacheSize => objectCacheSize;

	internal int FarmCacheFlushCount => farmCacheFlushCount;

	internal int FarmBlobCacheFlushCount => farmBlobCacheFlushCount;

	public bool IsImportInProgress => isImportInProgress;

	internal long LastImportStatusUpdateTicks => lastImportStatusUpdateTicks;

	public bool CbqFlushOnSiteChange => cbqFlushOnSiteChange;

	public bool CbqFlushOnTimeChange => cbqFlushOnTimeChange;

	public int CbqTimeToLive => cbqTimeToLive;

	public int CbqMultiplier => cbqMultiplier;

	internal long ImportCacheThrashPreventionFactorInTicks
	{
		get
		{
			if (IsImportInProgress)
			{
				if (checked(LastImportStatusUpdateTicks + ImportStatusUpdateTimeoutThreshold) < DateTime.UtcNow.Ticks)
				{
					ULS.SendTraceTag(926443116u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "SiteCacheSettings.IsImportInProgress flag is set to true, but import status has not been updated for a long time. ");
					return 0L;
				}
				return ImportCacheThrashPreventionFactor;
			}
			return 0L;
		}
	}

	private SiteCacheSettings()
	{
	}

	internal SiteCacheSettings(SPSite site)
	{
		Hashtable allProperties = site.RootWeb.AllProperties;
		Initialize(site, allProperties);
	}

	internal SiteCacheSettings(SPSite site, Hashtable properties)
	{
		Initialize(site, properties);
	}

	private void Initialize(SPSite site, Hashtable properties)
	{
		enableCache = CommonUtilities.GetBooleanProperty(properties, "EnableCache", defaultValue: false);
		enableDebuggingOutput = CommonUtilities.GetBooleanProperty(properties, "EnableDebuggingOutput", defaultValue: false);
		allowAreaPageOverrides = CommonUtilities.GetBooleanProperty(properties, "AllowAreaPageOverrides", defaultValue: false);
		allowLayoutPageOverrides = CommonUtilities.GetBooleanProperty(properties, "AllowLayoutPageOverrides", defaultValue: false);
		anonymousPageCacheProfileUrl = CommonUtilities.GetStringProperty(properties, "AnonymousPageCacheProfileUrl", null);
		authenticatedPageCacheProfileUrl = CommonUtilities.GetStringProperty(properties, "AuthenticatedPageCacheProfileUrl", null);
		objectCacheSize = CommonUtilities.GetIntProperty(properties, "MaxObjectCacheSize", 100);
		createCachePerRequest = CommonUtilities.GetBooleanProperty(properties, "CreateCachePerRequest", defaultValue: false);
		farmCacheFlushCount = CommonUtilities.GetIntProperty(properties, "ObjectCacheFlushCount", 0);
		farmBlobCacheFlushCount = CommonUtilities.GetIntProperty(((SPPersistedObject)site.WebApplication).Properties, "blobcacheflushcount", 0);
		isImportInProgress = CommonUtilities.GetBooleanProperty(properties, "IsImportInProgress", defaultValue: false);
		lastImportStatusUpdateTicks = CommonUtilities.GetLongProperty(properties, "LastImportStatusUpdateTicks", 0L);
		cbqFlushOnSiteChange = CommonUtilities.GetBooleanProperty(properties, "CBQFlushOnSiteChange", defaultValue: false);
		cbqFlushOnTimeChange = CommonUtilities.GetBooleanProperty(properties, "CBQFlushOnTimeChange", defaultValue: true);
		cbqMultiplier = CommonUtilities.GetIntProperty(properties, "CBQMultiplier", 3);
		cbqTimeToLive = CommonUtilities.GetIntProperty(properties, "CBQTimeToLive", 60);
	}

	public static SiteCacheSettings GetSiteCacheSettings(SPSite site)
	{
		return GetSiteCacheSettings(CacheManagerFactory.GetManager(site));
	}

	internal static SiteCacheSettings GetSiteCacheSettingsWithElevatedSPSite(SPSite elevatedSite, ICacheManager manager)
	{
		string siteCacheSettingsKey = GetSiteCacheSettingsKey(manager.SiteId);
		SiteCacheSettings siteCacheSettings = manager.RootWebItemCache[siteCacheSettingsKey] as SiteCacheSettings;
		if (siteCacheSettings == null)
		{
			siteCacheSettings = new SiteCacheSettings(elevatedSite, elevatedSite.RootWeb.AllProperties);
			manager.RootWebItemCache[siteCacheSettingsKey] = siteCacheSettings;
		}
		return siteCacheSettings;
	}

	internal static SiteCacheSettings GetSiteCacheSettings(ICacheManager cacheManager)
	{
		string siteCacheSettingsKey = GetSiteCacheSettingsKey(cacheManager.SiteId);
		SiteCacheSettings siteCacheSettings = (siteCacheSettings = cacheManager.RootWebItemCache[siteCacheSettingsKey] as SiteCacheSettings);
		if (siteCacheSettings == null)
		{
			SPSite val = null;
			try
			{
				val = cacheManager.ObjectFactory.SuperUserSite;
				siteCacheSettings = new SiteCacheSettings(val, val.RootWeb.AllProperties);
				cacheManager.RootWebItemCache[siteCacheSettingsKey] = siteCacheSettings;
			}
			catch (COMException ex)
			{
				using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SiteCacheSettings-GetSiteCacheSettings", TaggingUtilities.ReserveTag(8943203u), TaggingUtilities.ReserveTag(8943232u), TaggingUtilities.ReserveTag(8943233u), (SPLogType)0))
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8943234u), ex);
				}
				throw;
			}
			finally
			{
				CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val);
			}
		}
		return siteCacheSettings;
	}

	private static string GetSiteCacheSettingsKey(Guid siteId)
	{
		return "SCS__" + siteId.ToString();
	}

	public int GetAnonymousPageCacheProfileId(SPSite site)
	{
		return CacheProfileFactory.GetCacheProfileIdFromUrl(site, anonymousPageCacheProfileUrl);
	}

	public int GetAuthenticatedPageCacheProfileId(SPSite site)
	{
		return CacheProfileFactory.GetCacheProfileIdFromUrl(site, authenticatedPageCacheProfileUrl);
	}
}

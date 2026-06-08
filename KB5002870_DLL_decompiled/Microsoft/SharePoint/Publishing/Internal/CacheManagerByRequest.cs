using System;
using System.Collections.Concurrent;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Navigation;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CacheManagerByRequest : ICacheManager, IDisposable
{
	private const string rootWebTime = "RootWebTime";

	private const string cacheManagerKey = "CahceManagerBR";

	private const string contextManagerKey = "ContextCacheManager";

	private const string privateContextSiteManagerKey = "PrivateContextSiteManagerKey";

	private const int FlushCacheThreshold = 1000;

	internal static ConcurrentDictionary<Guid, int> cacheNavigationCheckTime = new ConcurrentDictionary<Guid, int>();

	internal static ConcurrentDictionary<Guid, int> cacheNavigationCheckProcessLock = new ConcurrentDictionary<Guid, int>();

	internal static ConcurrentDictionary<Guid, SPChangeToken> cacheNavigationChangeToken = new ConcurrentDictionary<Guid, SPChangeToken>();

	private IMobileCache mobileCache;

	private CachedObjectFactoryByRequest objectFactory;

	private Guid? siteId = null;

	private Guid? subscriptionId = null;

	private ThreadSafeCache<string, object> rootWebCache;

	private ThreadSafeCache<string, object> masterPageGalleryCache;

	private ThreadSafeCache<string, object> cacheProfilesCache;

	private IAclCache aclCache;

	private string siteUrl;

	internal SPSite Site { get; private set; }

	public IMobileCache MobileCache
	{
		get
		{
			if (mobileCache == null)
			{
				mobileCache = ObjectFactory.CreateMobileCache(Site);
			}
			return mobileCache;
		}
	}

	public ICachedObjectFactory ObjectFactory
	{
		get
		{
			if (objectFactory == null)
			{
				objectFactory = new CachedObjectFactoryByRequest(this, Site.Url);
			}
			return objectFactory;
		}
	}

	public Guid SiteId
	{
		get
		{
			if (!siteId.HasValue)
			{
				siteId = Site.ID;
			}
			return siteId.Value;
		}
	}

	public ThreadSafeCache<string, object> RootWebItemCache
	{
		get
		{
			if (rootWebCache == null)
			{
				rootWebCache = new ThreadSafeCache<string, object>();
				rootWebCache["RootWebTime"] = DateTime.Now;
			}
			return rootWebCache;
		}
	}

	public ThreadSafeCache<string, object> MasterPageGalleryCache
	{
		get
		{
			if (masterPageGalleryCache == null)
			{
				masterPageGalleryCache = new ThreadSafeCache<string, object>();
			}
			return masterPageGalleryCache;
		}
	}

	public IAclCache AclCache
	{
		get
		{
			if (aclCache == null)
			{
				aclCache = new AclCacheByRequest(this);
			}
			return aclCache;
		}
	}

	public DateTime RootWebTime => (DateTime)RootWebItemCache["RootWebTime"];

	public string SiteUrl
	{
		get
		{
			if (siteUrl == null)
			{
				siteUrl = Site.Url;
			}
			return siteUrl;
		}
	}

	public Guid SubscriptionId
	{
		get
		{
			if (!subscriptionId.HasValue)
			{
				subscriptionId = CommonUtilities.GetSubscriptionIdForSite(Site);
			}
			return subscriptionId.Value;
		}
	}

	public ThreadSafeCache<string, object> CacheProfilesListCache
	{
		get
		{
			if (cacheProfilesCache == null)
			{
				cacheProfilesCache = new ThreadSafeCache<string, object>();
			}
			return cacheProfilesCache;
		}
	}

	public CacheManagerByRequest(SPSite site)
	{
		Site = site;
		CheckForNavigationChanges();
	}

	public void FlushCache(bool logFlush)
	{
	}

	public void CheckForChanges(SPSite site, bool forceGetChanges)
	{
	}

	private void CheckForNavigationChanges()
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Invalid comparison between Unknown and I4
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPubCacheNavUnexperiment))
		{
			return;
		}
		int tickCount = Environment.TickCount;
		if (Math.Abs(tickCount - cacheNavigationCheckTime.GetOrAdd(Site.ID, 0)) < 30000)
		{
			return;
		}
		lock (cacheNavigationCheckProcessLock)
		{
			int orAdd = cacheNavigationCheckProcessLock.GetOrAdd(Site.ID, 0);
			if (orAdd == 1)
			{
				return;
			}
			cacheNavigationCheckProcessLock[Site.ID] = 1;
		}
		SPChangeToken orAdd2 = cacheNavigationChangeToken.GetOrAdd(Site.ID, (SPChangeToken)null);
		if (orAdd2 == (SPChangeToken)null)
		{
			ULS.SendTraceTag(9212611u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to retrieve last checked token. Setting to current token");
			cacheNavigationChangeToken[Site.ID] = GetCurrentToken();
			cacheNavigationCheckProcessLock[Site.ID] = 0;
			return;
		}
		SPChangeCollection changes = GetChanges(orAdd2);
		if (changes == null)
		{
			ULS.SendTraceTag(9212612u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "GetChanges returned null: '{0}'", orAdd2);
			cacheNavigationCheckProcessLock[Site.ID] = 0;
			return;
		}
		foreach (SPChange item in (SPBaseCollection)changes)
		{
			SPChange val = item;
			SPChangeWeb val2 = (SPChangeWeb)(object)((val is SPChangeWeb) ? val : null);
			if (val2 != null && (int)((SPChange)val2).ChangeType == 16)
			{
				TaxonomyNavigation.FlushWebFromCacheWithoutSecurityCheck(SubscriptionId, Site.ID, val2.Id);
			}
		}
		if (changes.LastChangeToken != (SPChangeToken)null)
		{
			cacheNavigationChangeToken[Site.ID] = changes.LastChangeToken;
		}
		cacheNavigationCheckTime[Site.ID] = tickCount;
		cacheNavigationCheckProcessLock[Site.ID] = 0;
	}

	private SPChangeToken GetCurrentToken()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			return Site.CurrentChangeToken;
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(9212613u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Current user : {0} does not have rights to run site.CurrentChangeToken.");
			SPSite superUserSite = ObjectFactory.SuperUserSite;
			return superUserSite.CurrentChangeToken;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private SPChangeCollection GetChanges(SPChangeToken previousToken)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		bool flag = true;
		bool threwException = false;
		SPChangeCollection result = null;
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			result = GetChanges(Site, previousToken, out threwException);
		}
		catch (UnauthorizedAccessException)
		{
			flag = false;
			ULS.SendTraceTag(9212614u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Current user : {0} does not have rights to run site.GetChanges.");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!flag)
		{
			SPSite superUserSite = ObjectFactory.SuperUserSite;
			result = GetChanges(superUserSite, previousToken, out threwException);
		}
		return result;
	}

	private SPChangeCollection GetChanges(SPSite site, SPChangeToken previousToken, out bool threwException)
	{
		//IL_0088: Expected O, but got Unknown
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		SPChangeCollection result = null;
		try
		{
			SPChangeQuery val = new SPChangeQuery(true, true);
			val.Group = false;
			val.Item = false;
			val.List = false;
			val.SecurityPolicy = false;
			val.RoleAssignmentAdd = false;
			val.RoleAssignmentDelete = false;
			val.RoleDefinitionAdd = false;
			val.RoleDefinitionDelete = false;
			val.RoleDefinitionUpdate = false;
			val.Site = false;
			val.User = false;
			val.View = false;
			val.Web = true;
			SPChangeQuery val2 = val;
			val2.ChangeTokenStart = previousToken;
			val2.FetchLimit = 1000L;
			result = site.GetChanges(val2);
			threwException = false;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			threwException = true;
			ULS.SendTraceTag(9212615u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Exception occurred while getting changes. Flushing the cache. Start ChangeToken: '{0}'. Exception : {1}", (previousToken == (SPChangeToken)null) ? "null" : ((object)previousToken).ToString(), ((object)ex2).ToString());
		}
		return result;
	}

	public static ICacheManager GetManager(SPSite site)
	{
		return GetManager(site, createIfNoneExist: true);
	}

	public static ICacheManager GetManager(SPSite site, bool createIfNoneExist)
	{
		ICacheManager cacheManager = null;
		bool flag = false;
		if (HttpContext.Current != null)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ObjectCachePerRequestGlobal))
			{
				SPSite privateContextSite = CacheManagerUtils.PrivateContextSite.GetPrivateContextSite();
				if (privateContextSite != null && privateContextSite.ID == site.ID)
				{
					cacheManager = HttpContext.Current.Items["PrivateContextSiteManagerKey"] as ICacheManager;
					site = privateContextSite;
				}
				else if (site == null)
				{
					cacheManager = HttpContext.Current.Items["ContextCacheManager"] as ICacheManager;
					flag = true;
					site = CacheManagerUtils.SPContext.Site;
				}
				else
				{
					cacheManager = HttpContext.Current.Items["CahceManagerBR" + site.ID] as ICacheManager;
				}
			}
			else if (site == null)
			{
				cacheManager = HttpContext.Current.Items["ContextCacheManager"] as ICacheManager;
				flag = true;
				site = CacheManagerUtils.SPContext.Site;
			}
			else
			{
				cacheManager = HttpContext.Current.Items["CahceManagerBR" + site.ID] as ICacheManager;
			}
		}
		if (cacheManager == null && createIfNoneExist)
		{
			cacheManager = new CacheManagerByRequest(site);
			if (HttpContext.Current != null)
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ObjectCachePerRequestGlobal) && CacheManagerUtils.PrivateContextSite.HasPrivateSiteContext())
				{
					HttpContext.Current.Items["PrivateContextSiteManagerKey"] = cacheManager;
				}
				if (flag)
				{
					HttpContext.Current.Items["ContextCacheManager"] = cacheManager;
				}
				HttpContext.Current.Items["CahceManagerBR" + site.ID] = cacheManager;
			}
		}
		return cacheManager;
	}

	public void Dispose()
	{
		if (objectFactory != null)
		{
			objectFactory.Dispose();
			objectFactory = null;
		}
	}
}

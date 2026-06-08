using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedAreaByRequest : CachedObjectByRequest, ICachedArea, ICachedObject, IDisposable, ICacheAble
{
	private string id;

	private string parentID;

	private SPWeb elevatedWeb;

	private SPSite elevatedSite;

	private CachedUserResource titleResource;

	private string description;

	private string audience;

	private bool? isArea = null;

	private bool? includeInCurrentNavigation = null;

	private bool? includeInGlobalNavigation = null;

	private string availablePageLayouts;

	private string effectiveDefaultPageLayoutString;

	private string effectiveNewPageUrlToken;

	private int? authenticatedPageCacheProfileId = null;

	private Guid? pagesListId = null;

	private string pagesListName;

	private Hashtable properties;

	private int? anonymousPageCacheProfileId = null;

	private string variationGroupId;

	private ThreadSafeCache<string, CachedCatalogInfo> catalogSettingsCache;

	private List<string> catalogQueryProperties;

	private IDictionary<Guid, ICachedList> childListsByGuid = new Dictionary<Guid, ICachedList>();

	private bool? isMarkedAsInVariationSourceHierarchy = null;

	private int? variationLocaleLcid = null;

	private string locale;

	private Dictionary<Guid, AddinSettings> siteServicesAddinsSettingsCache;

	private Dictionary<Guid, bool> globalNavigationExcludes;

	private Dictionary<Guid, bool> currentNavigationExcludes;

	private string publicSiteUrl;

	private string defaultPageUrl;

	private int? localeLcid = null;

	private int? languageLcid = null;

	private IDictionary<string, ICachedList> childListsByUrl = new Dictionary<string, ICachedList>();

	private IDictionary<string, ICachedList> childListsByName = new Dictionary<string, ICachedList>();

	private string[] childWebNames;

	private bool? inheritCurrentNavigation = null;

	private bool? inheritGlobalNavigation = null;

	private bool? navigationShowSiblings = null;

	private bool? currentNavigationIncludeSubSites = null;

	private bool? currentNavigationIncludePages = null;

	private bool? globalNavigationIncludePages = null;

	private bool? globalNavigationIncludeSubSites = null;

	private int? globalNavigationDynamicChildLimit = null;

	private int? currentNavigationDynamicChildLimit = null;

	private AutomaticSortingMethod? navigationAutomaticSortingMethod = null;

	private OrderingMethod? navigationOrderingMethod = null;

	private bool? navigationSortAscending = null;

	private int? collationLCID = null;

	private ICachedObject parent;

	private bool beingDisposed;

	internal PublishingWeb Area { get; private set; }

	internal SPSite ElevatedSite
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected O, but got Unknown
			if (elevatedSite == null)
			{
				elevatedSite = new SPSite(Area.Web.Site.ID, Area.Web.Site.Zone, SPUserToken.SystemAccount);
			}
			return elevatedSite;
		}
	}

	private SPWeb ElevatedWeb
	{
		get
		{
			if (elevatedWeb == null)
			{
				elevatedWeb = base.ObjectFactory.OpenWebFromSuperUserSite(Area.Web.ID);
			}
			return elevatedWeb;
		}
	}

	public override string ParentID
	{
		get
		{
			if (parentID == null && !Area.Web.ParentWebId.Equals(Guid.Empty))
			{
				parentID = CachedAreaUtils.GetAreaId(base.ObjectFactory.OpenWebFromSuperUserSite(Parent.ID));
			}
			return parentID;
		}
	}

	public override ICachedObject Parent
	{
		get
		{
			if (parent == null)
			{
				if (Area.Web.ParentWebId.Equals(Guid.Empty))
				{
					return null;
				}
				parent = base.ObjectFactory.CreateWebFromWebId(Area.Web.ParentWebId);
			}
			return parent;
		}
	}

	public override SPResourcePath Path => Area.Web.ServerRelativePath;

	public override Guid UniqueId => Area.Web.ID;

	public override Guid ScopeId => ((SPSecurableObject)Area.Web).RoleAssignments.Id;

	public override string Title => TitleResource.Resource;

	public override CachedUserResource TitleResource
	{
		get
		{
			if (titleResource == null)
			{
				titleResource = new CachedUserResource(Area.Web.TitleResource, Area.Web.UICulture, base.Url);
			}
			return titleResource;
		}
	}

	public override NodeTypes Type => NodeTypes.Area;

	public override string Description
	{
		get
		{
			if (description == null)
			{
				description = new CachedUserResource(Area.Web.DescriptionResource, Area.Web.UICulture, "").Resource;
			}
			return description;
		}
	}

	public override DateTime LastModifiedDate => Area.LastModifiedDate;

	public override string ID
	{
		get
		{
			if (id == null)
			{
				id = CachedAreaUtils.GetAreaId(Area.Web);
			}
			return id;
		}
	}

	public override DateTime CreatedDate => Area.CreatedDate;

	internal Dictionary<Guid, bool> GlobalNavigationExcludes
	{
		get
		{
			if (globalNavigationExcludes == null)
			{
				globalNavigationExcludes = Area.Navigation.GlobalNavigationExcludes;
			}
			return globalNavigationExcludes;
		}
	}

	internal Dictionary<Guid, bool> CurrentNavigationExcludes
	{
		get
		{
			if (currentNavigationExcludes == null)
			{
				currentNavigationExcludes = Area.Navigation.CurrentNavigationExcludes;
			}
			return currentNavigationExcludes;
		}
	}

	public override string Audience
	{
		get
		{
			if (audience == null && IsArea && !string.IsNullOrEmpty(DefaultPageUrl))
			{
				ICachedPage cachedPage = base.ObjectFactory.CreatePageFromUrl(CommonUtilities.ConcatUrls(base.Url, DefaultPageUrl), Area.Web, base.WebId);
				if (cachedPage != null)
				{
					audience = cachedPage.Audience;
				}
				else
				{
					audience = string.Empty;
				}
			}
			return audience;
		}
	}

	public override bool IncludeInCurrentNavigation
	{
		get
		{
			if (!includeInCurrentNavigation.HasValue)
			{
				includeInCurrentNavigation = CachedObjectFactoryUtils.IgnoreUnauthorizedAccessException(() => Area.IncludeInCurrentNavigation, defaultValue: false);
			}
			return includeInCurrentNavigation.Value;
		}
	}

	public override bool IncludeInGlobalNavigation
	{
		get
		{
			if (!includeInGlobalNavigation.HasValue)
			{
				includeInGlobalNavigation = CachedObjectFactoryUtils.IgnoreUnauthorizedAccessException(() => Area.IncludeInGlobalNavigation, defaultValue: false);
			}
			return includeInGlobalNavigation.Value;
		}
	}

	public bool IsArea
	{
		get
		{
			if (!isArea.HasValue)
			{
				isArea = Area.GetBooleanProperty("__PublishingFeatureActivated", defaultValue: false);
			}
			return isArea.Value;
		}
	}

	public int AuthenticatedPageCacheProfileId
	{
		get
		{
			if (!authenticatedPageCacheProfileId.HasValue)
			{
				authenticatedPageCacheProfileId = Area.AuthenticatedPageCacheProfileId;
			}
			return authenticatedPageCacheProfileId.Value;
		}
	}

	public Guid PagesListId
	{
		get
		{
			if (!pagesListId.HasValue)
			{
				pagesListId = Area.GetGuidProperty("__PagesListId", Guid.Empty);
			}
			return pagesListId.Value;
		}
	}

	public string PagesListName
	{
		get
		{
			if (pagesListName == null)
			{
				pagesListName = PageUtility.GetPagesListName(Area.Web);
			}
			return pagesListName;
		}
	}

	public Hashtable Properties
	{
		get
		{
			if (properties == null)
			{
				properties = new Hashtable(Area.Web.AllProperties);
			}
			return properties;
		}
	}

	public int AnonymousPageCacheProfileId
	{
		get
		{
			if (!anonymousPageCacheProfileId.HasValue)
			{
				anonymousPageCacheProfileId = Area.AnonymousPageCacheProfileId;
			}
			return anonymousPageCacheProfileId.Value;
		}
	}

	public string VariationGroupId
	{
		get
		{
			if (variationGroupId == null)
			{
				variationGroupId = Area.GetStringProperty("Variation Group Id", "");
			}
			return variationGroupId;
		}
	}

	public ThreadSafeCache<string, CachedCatalogInfo> CatalogSettingsCache
	{
		get
		{
			if (catalogSettingsCache == null)
			{
				PopulateCatalogCache();
			}
			return catalogSettingsCache;
		}
	}

	public List<string> CatalogQueryProperties
	{
		get
		{
			if (catalogSettingsCache == null)
			{
				PopulateCatalogCache();
			}
			return catalogQueryProperties;
		}
	}

	public bool IsMarkedAsInVariationSourceHierarchy
	{
		get
		{
			if (!isMarkedAsInVariationSourceHierarchy.HasValue)
			{
				isMarkedAsInVariationSourceHierarchy = Area.IsMarkedAsInVariationSourceHierarchy;
			}
			return isMarkedAsInVariationSourceHierarchy.Value;
		}
	}

	public int VariationLocaleLcid
	{
		get
		{
			if (!variationLocaleLcid.HasValue)
			{
				variationLocaleLcid = -1;
				if (Area.Label != null && int.TryParse(Area.Label.Locale, out var result))
				{
					variationLocaleLcid = result;
				}
			}
			return variationLocaleLcid.Value;
		}
	}

	public string Locale
	{
		get
		{
			if (locale == null)
			{
				locale = Area.Web.Locale.Name;
			}
			return locale;
		}
	}

	public Dictionary<Guid, AddinSettings> SiteServicesAddinsSettingsCache
	{
		get
		{
			if (siteServicesAddinsSettingsCache == null)
			{
				siteServicesAddinsSettingsCache = new Dictionary<Guid, AddinSettings>();
				IEnumerable<AddinSettings> enumerable = SiteServicesAddins.ReadFromPropertyBag(Properties, Area.Web.Url);
				if (enumerable != null)
				{
					foreach (AddinSettings item in enumerable)
					{
						siteServicesAddinsSettingsCache.Add(item.Id, item);
					}
				}
			}
			return siteServicesAddinsSettingsCache;
		}
	}

	public string PublicSiteUrl
	{
		get
		{
			if (publicSiteUrl == null)
			{
				publicSiteUrl = SeoSettings.GetPublicSiteUrl(Area.Web.Site);
			}
			return publicSiteUrl;
		}
	}

	public string DefaultPageUrl
	{
		get
		{
			if (defaultPageUrl == null)
			{
				try
				{
					SPWeb web = base.ObjectFactory.OpenWebFromSuperUserSite(Area.Web.ID);
					PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
					defaultPageUrl = publishingWeb.DefaultPageUrl;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6923733u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to get defaultPageUrl for: '{0}', Exception: {1}", Area.Web.ID, ex.ToString());
				}
			}
			return defaultPageUrl;
		}
	}

	public int LocaleLcid
	{
		get
		{
			if (!localeLcid.HasValue)
			{
				localeLcid = Area.Web.Locale.LCID;
			}
			return localeLcid.Value;
		}
	}

	public int LanguageLcid
	{
		get
		{
			if (!languageLcid.HasValue)
			{
				languageLcid = checked((int)Area.Web.Language);
			}
			return languageLcid.Value;
		}
	}

	public string[] ChildWebNames
	{
		get
		{
			if (childWebNames == null)
			{
				try
				{
					SPWeb val = base.ObjectFactory.OpenWebFromSuperUserSite(Area.Web.ID);
					childWebNames = val.Webs.Names;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6369490u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to get Area ChildWebNames: '{0}', Exception: {1}", Area.Url, ex.ToString());
					childWebNames = new string[0];
				}
			}
			return childWebNames;
		}
	}

	public bool InheritCurrentNavigation
	{
		get
		{
			if (!inheritCurrentNavigation.HasValue)
			{
				inheritCurrentNavigation = Area.Navigation.InheritCurrent;
			}
			return inheritCurrentNavigation.Value;
		}
	}

	public bool InheritGlobalNavigation
	{
		get
		{
			if (!inheritGlobalNavigation.HasValue)
			{
				inheritGlobalNavigation = Area.Navigation.InheritGlobal;
			}
			return inheritGlobalNavigation.Value;
		}
	}

	public bool NavigationShowSiblings
	{
		get
		{
			if (!navigationShowSiblings.HasValue)
			{
				navigationShowSiblings = Area.Navigation.ShowSiblings;
			}
			return navigationShowSiblings.Value;
		}
	}

	public bool CurrentNavigationIncludeSubSites
	{
		get
		{
			if (!currentNavigationIncludeSubSites.HasValue)
			{
				currentNavigationIncludeSubSites = Area.Navigation.CurrentIncludeSubSites;
			}
			return currentNavigationIncludeSubSites.Value;
		}
	}

	public bool CurrentNavigationIncludePages
	{
		get
		{
			if (!currentNavigationIncludePages.HasValue)
			{
				currentNavigationIncludePages = Area.Navigation.CurrentIncludePages;
			}
			return currentNavigationIncludePages.Value;
		}
	}

	public bool GlobalNavigationIncludePages
	{
		get
		{
			if (!globalNavigationIncludePages.HasValue)
			{
				globalNavigationIncludePages = Area.Navigation.GlobalIncludePages;
			}
			return globalNavigationIncludePages.Value;
		}
	}

	public bool GlobalNavigationIncludeSubSites
	{
		get
		{
			if (!globalNavigationIncludeSubSites.HasValue)
			{
				globalNavigationIncludeSubSites = Area.Navigation.GlobalIncludeSubSites;
			}
			return globalNavigationIncludeSubSites.Value;
		}
	}

	public int GlobalNavigationDynamicChildLimit
	{
		get
		{
			if (!globalNavigationDynamicChildLimit.HasValue)
			{
				globalNavigationDynamicChildLimit = Area.Navigation.GlobalDynamicChildLimit;
			}
			return globalNavigationDynamicChildLimit.Value;
		}
	}

	public int CurrentNavigationDynamicChildLimit
	{
		get
		{
			if (!currentNavigationDynamicChildLimit.HasValue)
			{
				currentNavigationDynamicChildLimit = Area.Navigation.CurrentDynamicChildLimit;
			}
			return currentNavigationDynamicChildLimit.Value;
		}
	}

	public AutomaticSortingMethod NavigationAutomaticSortingMethod
	{
		get
		{
			if (!navigationAutomaticSortingMethod.HasValue)
			{
				navigationAutomaticSortingMethod = Area.Navigation.AutomaticSortingMethod;
			}
			return navigationAutomaticSortingMethod.Value;
		}
	}

	public OrderingMethod NavigationOrderingMethod
	{
		get
		{
			if (!navigationOrderingMethod.HasValue)
			{
				navigationOrderingMethod = Area.Navigation.OrderingMethod;
			}
			return navigationOrderingMethod.Value;
		}
	}

	public bool NavigationSortAscending
	{
		get
		{
			if (!navigationSortAscending.HasValue)
			{
				navigationSortAscending = Area.Navigation.SortAscending;
			}
			return navigationSortAscending.Value;
		}
	}

	public int CollationLCID
	{
		get
		{
			if (!collationLCID.HasValue)
			{
				collationLCID = checked((int)Area.Web.RegionalSettings.CollationLCID);
			}
			return collationLCID.Value;
		}
	}

	public CachedAreaByRequest(ICachedObjectFactory factory, PublishingWeb area)
		: base(factory, area.Web)
	{
		Area = area;
	}

	public override void Dispose()
	{
		if (beingDisposed)
		{
			return;
		}
		beingDisposed = true;
		if (elevatedSite != null)
		{
			elevatedSite.Dispose();
			elevatedSite = null;
		}
		if (childListsByGuid != null)
		{
			foreach (ICachedList value in childListsByGuid.Values)
			{
				value?.Dispose();
			}
			childListsByGuid = null;
			childListsByUrl = null;
		}
		beingDisposed = false;
	}

	public override SPBasePermissions GetEffectivePermissions(SPWeb contextWeb)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!SPKillSwitch.IsActivated(new Guid("{F54FA5B0-D59A-48A5-99B7-F84139EA3EBC}"), "3/30/2017", "ByRequestPermCheck"))
		{
			return ((SPSecurableObject)Area.Web).EffectiveBasePermissions;
		}
		return base.GetEffectivePermissions(contextWeb);
	}

	public override PortalSiteMapNode CreateSiteMapNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode)
	{
		return new PortalWebSiteMapNode(provider, this);
	}

	public void SetParent(ICachedArea parentArea)
	{
		if (parentArea != null)
		{
			parentID = parentArea.AreaId;
			parent = parentArea;
			if (parentArea is CachedAreaByRequest cachedAreaByRequest)
			{
				Area.ParentPublishingWeb = cachedAreaByRequest.Area;
			}
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "17354053-2D88-4234-BADC-7D5BCC34FB07" })]
	public string GetEffectiveAvailablePageLayoutsString(ICachedObjectFactory factory)
	{
		if (availablePageLayouts == null)
		{
			ICachedArea cachedArea = this;
			do
			{
				if (cachedArea.Properties.ContainsKey("__PageLayouts"))
				{
					availablePageLayouts = cachedArea.Properties["__PageLayouts"] as string;
				}
				else
				{
					availablePageLayouts = "";
				}
				cachedArea = ((!PublishingWeb.IsPropertyInherited(availablePageLayouts) || cachedArea.ParentID == null) ? null : (factory.CreateObjectFromID(cachedArea.ParentID, NodeTypes.Area, null) as ICachedArea));
			}
			while (cachedArea != null);
		}
		return availablePageLayouts;
	}

	public string GetEffectiveDefaultPageLayoutString()
	{
		if (effectiveDefaultPageLayoutString == null)
		{
			effectiveDefaultPageLayoutString = GetAreaProperty("__DefaultPageLayout", "");
		}
		return effectiveDefaultPageLayoutString;
	}

	public string GetEffectiveNewPageUrlToken()
	{
		if (effectiveNewPageUrlToken == null)
		{
			effectiveNewPageUrlToken = GetAreaProperty("__NewPageUrlToken", "NewPage");
		}
		return effectiveNewPageUrlToken;
	}

	private string GetAreaProperty(string propertyName, string defaultValue)
	{
		ICachedArea cachedArea = this;
		string text = null;
		if (cachedArea.Properties.ContainsKey(propertyName))
		{
			text = cachedArea.Properties[propertyName] as string;
		}
		while (PublishingWeb.IsPropertyInherited(text) && cachedArea.Parent != null)
		{
			cachedArea = cachedArea.Parent as ICachedArea;
			text = ((!cachedArea.Properties.ContainsKey(propertyName)) ? string.Empty : (cachedArea.Properties[propertyName] as string));
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return defaultValue;
	}

	private void PopulateCatalogCache()
	{
		catalogSettingsCache = new ThreadSafeCache<string, CachedCatalogInfo>();
		catalogQueryProperties = new List<string>();
		List<CatalogConnectionSettings> list = (List<CatalogConnectionSettings>)CatalogConnectionManager.ReadFromPropertyBag(Properties, Area.Web.Url);
		if (list == null || list.Count <= 0)
		{
			return;
		}
		foreach (CatalogConnectionSettings item in list)
		{
			CachedCatalogInfo cachedCatalogInfo = new CachedCatalogInfo();
			string cacheKey = CachedCatalogInfo.GetCacheKey(item);
			if (!item.RewriteCatalogItemUrls || string.IsNullOrEmpty(cacheKey))
			{
				continue;
			}
			if (string.IsNullOrWhiteSpace(item.CatalogItemUrlRewriteTemplate))
			{
				ULS.SendTraceTag(6369486u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Incorrect configuration for connection {0}. Rewrite was specified but no rewrite template was provided", item.CatalogUrl);
				continue;
			}
			string empty = string.Empty;
			string text = (string.IsNullOrEmpty(item.ConnectedWebServerRelativeUrl) ? CatalogUrlRewriter.contextToken : item.ConnectedWebServerRelativeUrl.TrimEnd('/'));
			empty = ((!string.IsNullOrEmpty(item.CatalogTaxonomyManagedProperty) && !item.IsManualCatalogItemUrlRewriteTemplate) ? string.Format(CultureInfo.InvariantCulture, CatalogUrlRewriter.FriendlyUrlFormat, new object[3]
			{
				text,
				item.CatalogTaxonomyManagedProperty,
				item.CatalogItemUrlRewriteTemplate.Trim('/')
			}) : string.Format(CultureInfo.InvariantCulture, CatalogUrlRewriter.RegularUrlFormat, new object[2]
			{
				text,
				item.CatalogItemUrlRewriteTemplate.Trim('/')
			}));
			cachedCatalogInfo.CatalogUrlTemplate = empty;
			cachedCatalogInfo.NavWebUrlCacheId = (string.IsNullOrEmpty(item.ConnectedWebServerRelativeUrl) ? CatalogUrlRewriter.contextToken : text.ToUpperInvariant());
			cachedCatalogInfo.ResultSourceId = item.ResultSourceId;
			cachedCatalogInfo.CatalogUrl = item.CatalogUrl;
			catalogSettingsCache[cacheKey] = cachedCatalogInfo;
			AdjustEstimatedSize(cachedCatalogInfo);
			if (catalogQueryProperties == null)
			{
				catalogQueryProperties = new List<string>(CatalogConnectionManager.RequiredCatalogProperties);
			}
			catalogQueryProperties.AddRange(item.GetCatalogItemPrimaryKeyProperties(getManualRuleProperties: true));
			catalogQueryProperties.Add(item.CatalogTaxonomyManagedProperty);
		}
	}

	public ICachedList GetChildListByGuid(Guid listIdGuid)
	{
		ICachedList value = null;
		if (!childListsByGuid.TryGetValue(listIdGuid, out value))
		{
			if (!SPKillSwitch.IsActivated(new Guid("{0EE1C9CB-6551-414E-A692-EE1FE0B7AEB3}"), "3/30/2017", "BetterListFetch") && SPContext.IsCurrentContextInitialized && SPContext.Current != null && SPContext.Current.Web.ID == Area.Web.ID && SPContext.Current.List != null && SPContext.Current.List.ID == listIdGuid)
			{
				value = new CachedListByRequest(base.ObjectFactory, SPContext.Current.List);
			}
			if (value == null)
			{
				value = GetAndPopulateListByDelegate(delegate
				{
					SPList list = null;
					CommonUtilities.TryGetListByID(Area.Web, listIdGuid, attemptCleanup: false, out list);
					return list;
				});
			}
			if (value == null)
			{
				childListsByGuid[listIdGuid] = null;
			}
		}
		return value;
	}

	private ICachedList GetAndPopulateListByDelegate(CachedObjectFactoryUtils.SuppressUnauthorizedAccessCommand<SPList> getCachedListCommand)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ICachedList cachedList = null;
		SPMonitoredScope val = new SPMonitoredScope("CachedAreaByRequest.GetAndPopulateListByDelegate.", 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			SPList val2 = CachedObjectFactoryUtils.IgnoreUnauthorizedAccessException(getCachedListCommand);
			if (val2 != null)
			{
				cachedList = new CachedListByRequest(base.ObjectFactory, val2);
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			ULS.SendTraceTag(6369487u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to get list by GetCachedListCommand delegate: {0}.", base.Url);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(6369488u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to get list by GetCachedListCommand delegate: {0}.", base.Url);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(6369489u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to get list by GetCachedListCommand delegate: {0}.", base.Url);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (cachedList != null)
		{
			childListsByGuid[cachedList.ListID] = cachedList;
			childListsByUrl[cachedList.Url] = cachedList;
			childListsByName[cachedList.Title] = cachedList;
		}
		return cachedList;
	}

	public SiteDataResults GetCrossListQueryResults(SPSiteDataQuery query, SPWeb currentContext, bool onlyPopulateCache, bool useSpQueryOnList, int localLcid)
	{
		SPWeb val = null;
		if (SPContext.IsCurrentContextInitialized && SPContext.Current.Site != null)
		{
			if (base.ObjectFactory is CachedObjectFactoryByRequest cachedObjectFactoryByRequest)
			{
				val = cachedObjectFactoryByRequest.CreateWebFromUrl(SPContext.Current.Site, Area.Web.ServerRelativeUrl);
			}
			else
			{
				ULS.SendTraceTag(8442003u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "ObjectFactory is of invalid type: {0}", base.ObjectFactory.GetType().ToString());
			}
		}
		if (val == null)
		{
			val = currentContext;
			ULS.SendTraceTag(8442004u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Web is null, falling back to context web: {0}", (currentContext != null) ? currentContext.ID.ToString() : "NULL");
		}
		if (val == null)
		{
			ULS.SendTraceTag(8442005u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Web is null, returning null for CBQ");
			return null;
		}
		return CachedAreaUtils.GetSiteData(val, query, useSpQueryOnList);
	}

	public ICachedList GetChildListByUrl(string listUrl)
	{
		ICachedList value = null;
		if (!childListsByUrl.TryGetValue(listUrl, out value))
		{
			value = GetAndPopulateListByDelegate(() => Area.Web.GetList(CommonUtilities.ConcatUrls(Area.Web.Url, listUrl)));
			childListsByUrl[listUrl] = value;
		}
		return value;
	}

	public List<ICachedListItem> GetChildForListByQuery(string listName, SPQuery query, SPWeb contextWeb, bool onlyPopulateCache, ref List<ICachedObjectWrapper> itemsFetched, bool skipIfThrottled = false)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		List<ICachedListItem> retVal = new List<ICachedListItem>();
		SPMonitoredScope val = new SPMonitoredScope("CachedAreaByRequest: Fetching data: " + listName + ", web: " + ID, 50u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			SPList val2 = Area.Web.Lists[listName];
			if (val2 == null)
			{
				ULS.SendTraceTag(6369491u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to find list, '{0}', '{1}', '{2}'", base.Url, listName, query.Query);
				return retVal;
			}
			int countItemsFetched = 0;
			Dictionary<Guid, SPListItem> itemMap = new Dictionary<Guid, SPListItem>();
			ContentIterator ci = new ContentIterator();
			ci.ProcessListItems(val2, query, checked(delegate(SPListItem listItem)
			{
				itemMap[listItem.UniqueId] = listItem;
				ICachedListItem item2 = base.ObjectFactory.CreateObject(listItem);
				retVal.Add(item2);
				countItemsFetched++;
				if (query.RowLimit != 0 && countItemsFetched >= query.RowLimit)
				{
					ci.Cancel = true;
				}
			}), (SPListItem val3, Exception e) => true);
			foreach (ICachedListItem item3 in retVal)
			{
				ICachedObjectWrapper item = base.ObjectFactory.CreateObject(item3);
				itemsFetched.Add(item);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return retVal;
	}

	public DataTable GetCrossListQuery(SPSiteDataQuery query, SPWeb currentContext, bool onlyPopulateCache, bool useSpQueryOnList, int localLcid = 0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetCrossListQuery: FetchingData, web: " + ID, 50u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			return currentContext.GetSiteData(query);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public ICachedList GetChildList(string listName)
	{
		ICachedList value = null;
		if (!childListsByName.TryGetValue(listName, out value))
		{
			value = GetAndPopulateListByDelegate(delegate
			{
				SPListCollection lists = Area.Web.Lists;
				SPList result = null;
				if (lists != null)
				{
					result = lists[listName];
				}
				return result;
			});
			if (value == null)
			{
				childListsByName[listName] = null;
			}
		}
		return value;
	}
}

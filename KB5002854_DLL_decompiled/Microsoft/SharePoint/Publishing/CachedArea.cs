using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal class CachedArea : CachedObject, ICachedArea, ICachedObject, IDisposable, ICacheAble
{
	private class CLQData
	{
		public int estimatedSize;

		public bool isError;

		public bool isPartial;

		public Exception exception;

		public List<string> orderByColumnHeaders;

		public List<SPFieldType> orderByColumnTypes;

		public List<bool> orderByColumnAsc;

		public DataTable superReaderRows;

		public DataTable superUserRows;

		public List<string> columnsToRemove;

		public DateTime siteLastModifiedTime;

		public DateTime timeCached;

		public List<string> majorIdsInSuperUserTable;

		public CLQData()
		{
			orderByColumnHeaders = new List<string>();
			checked
			{
				estimatedSize += 40;
				orderByColumnTypes = new List<SPFieldType>();
				estimatedSize += 40;
				orderByColumnAsc = new List<bool>();
				estimatedSize += 40;
				columnsToRemove = new List<string>();
				estimatedSize += 40;
				majorIdsInSuperUserTable = new List<string>();
				estimatedSize += 40;
				estimatedSize += CachedObjectUtils.EstimateSize(estimatedSize);
				estimatedSize += CachedObjectUtils.EstimateSize(isError);
				estimatedSize += CachedObjectUtils.EstimateSize(isPartial);
				estimatedSize += CachedObjectUtils.EstimateSize(siteLastModifiedTime);
				estimatedSize += CachedObjectUtils.EstimateSize(timeCached);
			}
		}
	}

	private delegate void RetryAble(PublishingWeb area);

	private enum ObjectVisibility
	{
		Both,
		SuperReader,
		SuperUser
	}

	private bool isArea;

	protected string defaultPageUrl;

	protected Hashtable webProperties;

	protected string publicSiteUrl;

	protected int anonymousPageCacheProfileId;

	protected int authenticatedPageCacheProfileId;

	protected bool inheritGlobalNavigation;

	protected bool inheritCurrentNavigation;

	protected bool navigationShowSiblings;

	protected bool globalNavigationIncludeSubSites;

	protected bool globalNavigationIncludePages;

	protected bool currentNavigationIncludeSubSites;

	protected bool currentNavigationIncludePages;

	protected int globalNavigationDynamicChildLimit;

	protected int currentNavigationDynamicChildLimit;

	protected OrderingMethod navigationOrderingMethod;

	protected AutomaticSortingMethod navigationAutomaticSortingMethod;

	protected bool navigationSortAscending;

	internal Dictionary<Guid, bool> globalNavigationExcludes;

	internal Dictionary<Guid, bool> currentNavigationExcludes;

	protected object crossListQueryLockObject = new object();

	protected Guid pagesListId;

	protected string pagesListName;

	protected int collationLCID;

	private string variationGroupId;

	private int variationLocaleLcid;

	private int languageLcid;

	private int localeLcid;

	private string locale;

	protected string[] childWebNames;

	private string webTemplate;

	private Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, ICachedList> childLists;

	private long childListsSize;

	private Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<SPResourcePath, ICachedList> childListsByUrl;

	private long childListsByUrlSize;

	private Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, ICachedList> childListsByGuid;

	private long childListsByGuidSize;

	private Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, StringCollection[]> childIdsForQuery;

	private Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, CLQData> childRowsForCrossListQuery;

	private Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, CachedCatalogInfo> catalogSettingsCache;

	private List<string> catalogQueryProperties;

	private Dictionary<Guid, AddinSettings> siteServicesAddinsSettingsCache;

	internal bool invalidateDependencies = true;

	private static readonly Guid ResourcePathKillSwitch = new Guid("26AD1F81-E90E-43F9-8192-59FA0DD26E68");

	private bool isDirty;

	public Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, CachedCatalogInfo> CatalogSettingsCache => catalogSettingsCache;

	public List<string> CatalogQueryProperties => catalogQueryProperties;

	public Dictionary<Guid, AddinSettings> SiteServicesAddinsSettingsCache => siteServicesAddinsSettingsCache;

	public bool IsDirty
	{
		get
		{
			return isDirty;
		}
		set
		{
			if (!isDirty)
			{
				isDirty = value;
			}
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "44047027-1014-4938-8051-BE807CE36546" })]
	public override string Audience
	{
		get
		{
			string result = null;
			if (IsArea && !string.IsNullOrEmpty(DefaultPageUrl))
			{
				ICachedPage cachedPage = factory.CreatePageFromUrl(CommonUtilities.ConcatUrls(base.Url, DefaultPageUrl), null, base.WebId);
				result = ((cachedPage == null) ? string.Empty : cachedPage.Audience);
			}
			return result;
		}
	}

	public bool IsArea => isArea;

	public bool IsMarkedAsInVariationSourceHierarchy
	{
		get
		{
			if (!webProperties.ContainsKey("__InSourceHierarchy"))
			{
				return false;
			}
			object obj = webProperties["__InSourceHierarchy"];
			if (obj != null)
			{
				return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
			}
			return false;
		}
	}

	public bool GlobalNavigationIncludeSubSites => globalNavigationIncludeSubSites;

	public bool GlobalNavigationIncludePages => globalNavigationIncludePages;

	public bool CurrentNavigationIncludeSubSites => currentNavigationIncludeSubSites;

	public bool CurrentNavigationIncludePages => currentNavigationIncludePages;

	public override bool IncludeInGlobalNavigation
	{
		get
		{
			if (parentId != null && factory.CreateWebFromUrl(parentId) is CachedArea cachedArea && cachedArea.globalNavigationExcludes.ContainsKey(uniqueId))
			{
				return !cachedArea.globalNavigationExcludes[uniqueId];
			}
			return true;
		}
	}

	public override bool IncludeInCurrentNavigation
	{
		get
		{
			if (parentId != null && factory.CreateWebFromUrl(parentId) is CachedArea cachedArea && cachedArea.currentNavigationExcludes.ContainsKey(uniqueId))
			{
				return !cachedArea.currentNavigationExcludes[uniqueId];
			}
			return true;
		}
	}

	public OrderingMethod NavigationOrderingMethod => navigationOrderingMethod;

	public AutomaticSortingMethod NavigationAutomaticSortingMethod => navigationAutomaticSortingMethod;

	public bool NavigationSortAscending => navigationSortAscending;

	public bool InheritGlobalNavigation => inheritGlobalNavigation;

	public bool InheritCurrentNavigation => inheritCurrentNavigation;

	public bool NavigationShowSiblings => navigationShowSiblings;

	public int GlobalNavigationDynamicChildLimit => globalNavigationDynamicChildLimit;

	public int CurrentNavigationDynamicChildLimit => currentNavigationDynamicChildLimit;

	public int AnonymousPageCacheProfileId => anonymousPageCacheProfileId;

	public int AuthenticatedPageCacheProfileId => authenticatedPageCacheProfileId;

	public Guid PagesListId => pagesListId;

	public string DefaultPageUrl => defaultPageUrl;

	public int CollationLCID => collationLCID;

	public string VariationGroupId => variationGroupId;

	public int VariationLocaleLcid => variationLocaleLcid;

	public int LanguageLcid => languageLcid;

	public int LocaleLcid => localeLcid;

	public string Locale => locale;

	public string[] ChildWebNames => childWebNames;

	public string WebTemplate => webTemplate;

	public Hashtable Properties => webProperties;

	public string PublicSiteUrl => publicSiteUrl;

	public string PagesListName => pagesListName;

	public static CachedArea CreateCachedArea(PublishingWeb area, ICachedObjectFactory factory, string parentId)
	{
		if (area.IsRoot)
		{
			parentId = null;
		}
		else if (parentId == null)
		{
			SPWeb val = null;
			try
			{
				val = factory.OpenWebFromSuperUserSite(area.Web.ParentWebId);
				parentId = CachedAreaUtils.GetAreaId(val);
			}
			finally
			{
				if (val != null)
				{
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val.Site);
				}
			}
		}
		CachedUserResource cachedUserResource = new CachedUserResource(area.Web.TitleResource, area.Web.UICulture, area.Web.ServerRelativePath.DecodedUrl);
		CachedUserResource cachedUserResource2 = new CachedUserResource(area.Web.DescriptionResource, area.Web.UICulture, "");
		return new CachedArea(area, CachedAreaUtils.GetAreaId(area.Web), parentId, cachedUserResource, area.Web.ServerRelativePath, cachedUserResource2, factory);
	}

	private CachedArea(PublishingWeb area, string id, string parentId, CachedUserResource title, SPResourcePath path, CachedUserResource description, ICachedObjectFactory factory)
		: base(factory, area.Web, NodeTypes.Area, id, parentId, title, path, description)
	{
		uniqueId = area.Web.ID;
		scopeId = ((SPSecurableObject)area.Web).RoleAssignments.Id;
		createdDate = area.CreatedDate;
		lastModifiedDate = area.LastModifiedDate;
		childLists = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, ICachedList>();
		AdjustEstimatedSize(250L, updateCacheTotal: false);
		childListsByUrl = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<SPResourcePath, ICachedList>();
		AdjustEstimatedSize(250L, updateCacheTotal: false);
		childListsByGuid = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, ICachedList>();
		AdjustEstimatedSize(250L, updateCacheTotal: false);
		childIdsForQuery = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, StringCollection[]>();
		AdjustEstimatedSize(250L, updateCacheTotal: false);
		childRowsForCrossListQuery = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, CLQData>();
		AdjustEstimatedSize(250L, updateCacheTotal: false);
		isArea = PublishingWeb.ReturnIsPublishingWebProperty(area.Web);
		AdjustEstimatedSize(isArea);
		webProperties = new Hashtable(area.Web.AllProperties);
		AdjustEstimatedSize(50L, updateCacheTotal: false);
		publicSiteUrl = SeoSettings.GetPublicSiteUrl(area.Web.Site);
		AdjustEstimatedSize(publicSiteUrl);
		foreach (DictionaryEntry allProperty in area.Web.AllProperties)
		{
			AdjustEstimatedSize(allProperty.Value as string);
		}
		checked
		{
			AdjustEstimatedSize(webProperties.Count * 30, updateCacheTotal: false);
			catalogSettingsCache = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, CachedCatalogInfo>();
			AdjustEstimatedSize(250L, updateCacheTotal: false);
			PopulatedCatalogSettings(area.Web.Url);
			if (catalogQueryProperties != null)
			{
				foreach (string catalogQueryProperty in catalogQueryProperties)
				{
					AdjustEstimatedSize(catalogQueryProperty);
				}
			}
			siteServicesAddinsSettingsCache = new Dictionary<Guid, AddinSettings>();
			AdjustEstimatedSize(250L, updateCacheTotal: false);
			LoadSiteServicesAddinsSettings(area.Web.Url);
			collationLCID = (int)area.Web.RegionalSettings.CollationLCID;
			AdjustEstimatedSize(collationLCID);
			languageLcid = (int)area.Web.Language;
			AdjustEstimatedSize(languageLcid);
			localeLcid = area.Web.Locale.LCID;
			AdjustEstimatedSize(localeLcid);
			locale = area.Web.Locale.Name;
			AdjustEstimatedSize(locale);
			anonymousPageCacheProfileId = area.AnonymousPageCacheProfileId;
			AdjustEstimatedSize(anonymousPageCacheProfileId);
			authenticatedPageCacheProfileId = area.AuthenticatedPageCacheProfileId;
			AdjustEstimatedSize(authenticatedPageCacheProfileId);
			globalNavigationIncludeSubSites = area.Navigation.GlobalIncludeSubSites;
			AdjustEstimatedSize(globalNavigationIncludeSubSites);
			globalNavigationIncludePages = area.Navigation.GlobalIncludePages;
			AdjustEstimatedSize(globalNavigationIncludePages);
			currentNavigationIncludeSubSites = area.Navigation.CurrentIncludeSubSites;
			AdjustEstimatedSize(currentNavigationIncludeSubSites);
			currentNavigationIncludePages = area.Navigation.CurrentIncludePages;
			AdjustEstimatedSize(currentNavigationIncludePages);
			navigationOrderingMethod = area.Navigation.OrderingMethod;
			AdjustEstimatedSize(navigationOrderingMethod);
			navigationAutomaticSortingMethod = area.Navigation.AutomaticSortingMethod;
			AdjustEstimatedSize(navigationAutomaticSortingMethod);
			navigationSortAscending = area.Navigation.SortAscending;
			AdjustEstimatedSize(navigationSortAscending);
			inheritGlobalNavigation = area.Navigation.InheritGlobal;
			AdjustEstimatedSize(inheritGlobalNavigation);
			inheritCurrentNavigation = area.Navigation.InheritCurrent;
			AdjustEstimatedSize(inheritCurrentNavigation);
			navigationShowSiblings = area.Navigation.ShowSiblings;
			AdjustEstimatedSize(navigationShowSiblings);
			globalNavigationDynamicChildLimit = area.Navigation.GlobalDynamicChildLimit;
			AdjustEstimatedSize(globalNavigationDynamicChildLimit);
			currentNavigationDynamicChildLimit = area.Navigation.CurrentDynamicChildLimit;
			AdjustEstimatedSize(currentNavigationDynamicChildLimit);
			Dictionary<Guid, bool> dictionary = area.Navigation.GlobalNavigationExcludes;
			globalNavigationExcludes = new Dictionary<Guid, bool>(dictionary.Count);
			AdjustEstimatedSize(50L, updateCacheTotal: false);
			foreach (KeyValuePair<Guid, bool> item in dictionary)
			{
				globalNavigationExcludes[item.Key] = item.Value;
				AdjustEstimatedSize(item.Key);
				AdjustEstimatedSize(item.Value);
			}
			AdjustEstimatedSize(globalNavigationExcludes.Count * 30, updateCacheTotal: false);
			dictionary = area.Navigation.CurrentNavigationExcludes;
			currentNavigationExcludes = new Dictionary<Guid, bool>(dictionary.Count);
			AdjustEstimatedSize(50L, updateCacheTotal: false);
			foreach (KeyValuePair<Guid, bool> item2 in dictionary)
			{
				currentNavigationExcludes[item2.Key] = item2.Value;
				AdjustEstimatedSize(item2.Key);
				AdjustEstimatedSize(item2.Value);
			}
			AdjustEstimatedSize(currentNavigationExcludes.Count * 30, updateCacheTotal: false);
			variationGroupId = area.VariationGroupId;
			AdjustEstimatedSize(variationGroupId);
			variationLocaleLcid = -1;
			VariationLabel label = area.Label;
			if (label != null && int.TryParse(label.Locale, out var result))
			{
				variationLocaleLcid = result;
			}
			AdjustEstimatedSize(variationLocaleLcid);
			pagesListId = area.PagesListId;
			AdjustEstimatedSize(pagesListId);
			pagesListName = area.PagesListName;
			AdjustEstimatedSize(pagesListName);
			RetryAble retryAble = delegate(PublishingWeb areaForAction)
			{
				defaultPageUrl = areaForAction.DefaultPageUrl;
				childWebNames = areaForAction.Web.Webs.Names.ToArray();
				string[] array = childWebNames;
				foreach (string value in array)
				{
					AdjustEstimatedSize(value);
				}
				webTemplate = areaForAction.Web.WebTemplate;
				AdjustEstimatedSize(webTemplate);
			};
			bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
			area.Web.Site.CatchAccessDeniedException = false;
			try
			{
				retryAble(area);
			}
			catch (UnauthorizedAccessException)
			{
				SPSite superReaderSite = factory.SuperReaderSite;
				SPWeb superReaderIdentityWeb = GetSuperReaderIdentityWeb(superReaderSite);
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(superReaderIdentityWeb);
				if (base.ObjectFactory.CacheManager.AclCache is AclCache aclCache)
				{
					aclCache.AddAclIfNecessary(scopeId, (SPSecurableObject)(object)publishingWeb.Web);
				}
				try
				{
					retryAble(publishingWeb);
				}
				catch (InvalidPublishingWebException)
				{
					if (isArea)
					{
						ULS.SendTraceTag(6369553u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to get Area DefaultPageUrl.");
					}
				}
				finally
				{
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(superReaderIdentityWeb);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superReaderSite);
				}
			}
			catch (InvalidPublishingWebException)
			{
				if (IsArea)
				{
					ULS.SendTraceTag(6369554u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to get DefaultPageUrl.");
				}
			}
			finally
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			}
			AdjustEstimatedSize(defaultPageUrl);
			if (((SPSecurableObject)area.Web).DoesUserHavePermissions((SPBasePermissions)4611686018427387904L))
			{
				if (base.ObjectFactory.CacheManager.AclCache is AclCache aclCache2)
				{
					aclCache2.AddAclIfNecessary(scopeId, (SPSecurableObject)(object)area.Web);
				}
			}
			else
			{
				if (base.ObjectFactory.CacheManager.AclCache.GetAclForScope(scopeId) != null)
				{
					return;
				}
				SPSite superReaderSite2 = factory.SuperReaderSite;
				SPWeb val = null;
				try
				{
					val = GetSuperReaderIdentityWeb(superReaderSite2);
					if (base.ObjectFactory.CacheManager.AclCache is AclCache aclCache3)
					{
						aclCache3.AddAclIfNecessary(scopeId, (SPSecurableObject)(object)val);
					}
				}
				finally
				{
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superReaderSite2);
				}
			}
		}
	}

	public ICachedArea CreateRefreshedVersion(out List<ICachedObjectWrapper> newObjects)
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Expected O, but got Unknown
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Expected O, but got Unknown
		newObjects = new List<ICachedObjectWrapper>();
		if (IsDirty)
		{
			return null;
		}
		if (base.CacheVersion != factory.FlushCount)
		{
			return null;
		}
		IsDirty = true;
		CachedArea cachedArea = null;
		SPWeb val = null;
		SPSite superUserSite = factory.SuperUserSite;
		try
		{
			val = GetIdentityWeb(base.UniqueId, superUserSite, isSuperUser: true);
			if (val != null)
			{
				SiteCacheSettings siteCacheSettings = SiteCacheSettings.GetSiteCacheSettings(superUserSite);
				cachedArea = CreateCachedArea(PublishingWeb.GetPublishingWeb(val), factory, parentId);
				cachedArea.CacheVersion = base.CacheVersion;
				ArrayList arrayList = new ArrayList(childRowsForCrossListQuery.Keys);
				foreach (object item in arrayList)
				{
					string text = item as string;
					if (!childRowsForCrossListQuery.TryGetValue(text, out var value) || (siteCacheSettings.CbqFlushOnTimeChange && value.timeCached.AddSeconds(siteCacheSettings.CbqTimeToLive) < DateTime.Now))
					{
						if (string.IsNullOrEmpty(text))
						{
							continue;
						}
						bool result = false;
						string[] array = text.Split(new string[1] { "|" }, StringSplitOptions.None);
						if (array.Length == 8)
						{
							if (string.Equals(((object)superUserSite.Zone).ToString(), array[5], StringComparison.OrdinalIgnoreCase))
							{
								SPSiteDataQuery val2 = new SPSiteDataQuery();
								val2.Query = array[0];
								val2.Webs = array[1];
								val2.ViewFields = array[2];
								val2.Lists = array[3];
								val2.RowLimit = uint.Parse(array[4], CultureInfo.InvariantCulture);
								int localLcid = int.Parse(array[6], CultureInfo.InvariantCulture);
								bool.TryParse(array[7], out result);
								cachedArea.GetCrossListQuery(val2, val, onlyPopulateCache: true, result, localLcid);
							}
						}
						else
						{
							ULS.SendTraceTag(6369555u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "invalid format for cross list query key found in CreateRefreshedVersion.");
						}
					}
					else
					{
						cachedArea.childRowsForCrossListQuery[text] = value;
						cachedArea.AdjustEstimatedSize(value.estimatedSize, updateCacheTotal: false);
						cachedArea.AdjustEstimatedSize(35L, updateCacheTotal: true);
					}
				}
				foreach (KeyValuePair<PortalSiteMapProvider, PortalSiteMapNode> item2 in siteMapNodeCache)
				{
					if (item2.Value is PortalWebSiteMapNode portalWebSiteMapNode && (portalWebSiteMapNode.FetchedWebs || portalWebSiteMapNode.FetchedPages) && cachedArea.GetNavigationNode(item2.Key) is PortalWebSiteMapNode portalWebSiteMapNode2)
					{
						NodeTypes includedTypes = (NodeTypes)((portalWebSiteMapNode.FetchedWebs ? 1 : 0) | (portalWebSiteMapNode.FetchedPages ? 2 : 0));
						portalWebSiteMapNode2.PopulateNavigationChildren(includedTypes);
					}
				}
				if (childIdsForQuery != null)
				{
					foreach (object key4 in childIdsForQuery.Keys)
					{
						if (key4 is string text2)
						{
							string[] array2 = text2.Split(new string[1] { "|" }, StringSplitOptions.None);
							if (array2.Length == 3)
							{
								SPQuery val3 = new SPQuery();
								val3.Query = array2[1];
								val3.RowLimit = uint.Parse(array2[2], CultureInfo.InvariantCulture);
								cachedArea.GetChildForListByQuery(array2[0], val3, val, onlyPopulateCache: true, ref newObjects);
							}
							else
							{
								ULS.SendTraceTag(6369556u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "invalid format for list query key found in CreateRefreshedVersion.");
							}
						}
					}
				}
				if (childLists != null)
				{
					cachedArea.childLists = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, ICachedList>();
					foreach (string key5 in childLists.Keys)
					{
						cachedArea.childLists[key5] = childLists[key5];
					}
					cachedArea.AdjustEstimatedSize(childListsSize);
				}
				if (childListsByGuid != null)
				{
					cachedArea.childListsByGuid = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, ICachedList>();
					foreach (string key6 in childListsByGuid.Keys)
					{
						cachedArea.childListsByGuid[key6] = childListsByGuid[key6];
					}
					cachedArea.AdjustEstimatedSize(childListsByGuidSize);
				}
				if (childListsByUrl != null)
				{
					cachedArea.childListsByUrl = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<SPResourcePath, ICachedList>();
					foreach (SPResourcePath key7 in childListsByUrl.Keys)
					{
						SPResourcePath key3 = key7;
						cachedArea.childListsByUrl[key3] = childListsByUrl[key3];
					}
					cachedArea.AdjustEstimatedSize(childListsByUrlSize);
				}
			}
		}
		finally
		{
			CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val);
			CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superUserSite);
		}
		return cachedArea;
	}

	public void SetParent(ICachedArea parentArea)
	{
	}

	public override PortalSiteMapNode CreateSiteMapNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode)
	{
		return new PortalWebSiteMapNode(provider, this);
	}

	private static void NormalizeQuery(SPSiteDataQuery query, CLQData cachedResult)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml("<root>" + query.ViewFields + "</root>");
		string text = query.ViewFields;
		bool flag = false;
		if (xmlDocument.SelectSingleNode("root/FieldRef[@Name='ScopeId']") == null)
		{
			text += "<FieldRef Name=\"ScopeId\" />";
			flag = true;
			cachedResult.columnsToRemove.Add("ScopeId");
		}
		if (xmlDocument.SelectSingleNode("root/FieldRef[@Name='_Level']") == null)
		{
			text += "<FieldRef Name=\"_Level\" />";
			flag = true;
			cachedResult.columnsToRemove.Add("_Level");
		}
		if (xmlDocument.SelectSingleNode("root/FieldRef[@Name='UniqueId']") == null)
		{
			text += "<FieldRef Name=\"UniqueId\" />";
			flag = true;
			cachedResult.columnsToRemove.Add("UniqueId");
		}
		if (xmlDocument.SelectSingleNode("root/ListProperty[@Name='DraftVersionVisibility']") == null)
		{
			text += "<ListProperty Name=\"DraftVersionVisibility\" />";
			flag = true;
			cachedResult.columnsToRemove.Add("ListProperty.DraftVersionVisibility");
		}
		checked
		{
			if (query.Query.Contains("OrderBy"))
			{
				XmlDocument xmlDocument2 = new XmlDocument();
				xmlDocument2.LoadXml("<root>" + query.Query + "</root>");
				if (xmlDocument2.SelectSingleNode("root/OrderBy") is XmlElement xmlElement)
				{
					foreach (XmlNode childNode in xmlElement.ChildNodes)
					{
						if (childNode.Attributes["Ascending"] != null)
						{
							cachedResult.orderByColumnAsc.Add(bool.Parse(childNode.Attributes["Ascending"].Value));
						}
						else
						{
							cachedResult.orderByColumnAsc.Add(item: true);
						}
						cachedResult.estimatedSize += CachedObjectUtils.EstimateSize(true);
						cachedResult.estimatedSize += 10;
						if (childNode.Name == "FieldRef")
						{
							if (childNode.Attributes["Name"] != null)
							{
								string value = childNode.Attributes["Name"].Value;
								if (xmlDocument.SelectSingleNode("root/FieldRef[@Name='" + value + "']") == null)
								{
									text = text + "<FieldRef Name=\"" + value + "\" />";
									cachedResult.columnsToRemove.Add(value);
									flag = true;
								}
								cachedResult.orderByColumnHeaders.Add(value);
								cachedResult.estimatedSize += CachedObjectUtils.EstimateSize(value);
								cachedResult.estimatedSize += 10;
							}
							else if (childNode.Attributes["ID"] != null)
							{
								string value2 = childNode.Attributes["ID"].Value;
								if (xmlDocument.SelectSingleNode("root/FieldRef[@ID='" + value2 + "']") == null)
								{
									text = text + "<FieldRef ID=\"" + value2 + "\" />";
									cachedResult.columnsToRemove.Add(value2);
									flag = true;
								}
								cachedResult.orderByColumnHeaders.Add(value2);
								cachedResult.estimatedSize += CachedObjectUtils.EstimateSize(value2);
								cachedResult.estimatedSize += 10;
							}
						}
						else if (childNode.Name == "ListProperty")
						{
							string value3 = childNode.Attributes["Name"].Value;
							if (xmlDocument.SelectSingleNode("root/ListProperty[@Name='" + value3 + "']") == null)
							{
								text = text + "<ListProperty Name=\"" + value3 + "\" />";
								cachedResult.columnsToRemove.Add("ListProperty." + value3);
								flag = true;
							}
							cachedResult.orderByColumnHeaders.Add("ListProperty." + value3);
							cachedResult.estimatedSize += CachedObjectUtils.EstimateSize(value3);
							cachedResult.estimatedSize += 10;
						}
						else if (childNode.Name == "ProjectProperty")
						{
							string value4 = childNode.Attributes["Name"].Value;
							if (xmlDocument.SelectSingleNode("root/ProjectProperty[@Name='" + value4 + "']") == null)
							{
								text = text + "<ProjectProperty Name=\"" + value4 + "\" />";
								cachedResult.columnsToRemove.Add("ProjectProperty." + value4);
								flag = true;
							}
							cachedResult.orderByColumnHeaders.Add("ProjectProperty." + value4);
							cachedResult.estimatedSize += CachedObjectUtils.EstimateSize(value4);
							cachedResult.estimatedSize += 10;
						}
					}
				}
			}
			else
			{
				cachedResult.orderByColumnHeaders.Add("ID");
				cachedResult.orderByColumnAsc.Add(item: true);
				cachedResult.estimatedSize += CachedObjectUtils.EstimateSize("ID") + CachedObjectUtils.EstimateSize(true);
				cachedResult.estimatedSize += 20;
			}
			if (flag)
			{
				query.ViewFields = text;
			}
		}
	}

	private static void GetFieldSortInformation(DataTable resultSet, CLQData cachedResultSet, SPWeb elevatedWeb)
	{
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		string text = elevatedWeb.ID.ToString();
		bool flag = false;
		bool flag2 = false;
		foreach (string orderByColumnHeader in cachedResultSet.orderByColumnHeaders)
		{
			if (!orderByColumnHeader.StartsWith("ListProperty.", StringComparison.OrdinalIgnoreCase) && !orderByColumnHeader.StartsWith("ProjectProperty.", StringComparison.OrdinalIgnoreCase))
			{
				flag2 = true;
				break;
			}
		}
		checked
		{
			if (!flag2)
			{
				for (int i = 0; i < cachedResultSet.orderByColumnHeaders.Count; i++)
				{
					cachedResultSet.orderByColumnTypes.Add((SPFieldType)2);
					cachedResultSet.estimatedSize += CachedObjectUtils.EstimateSize((object)(SPFieldType)2);
					cachedResultSet.estimatedSize += 10;
				}
				return;
			}
			foreach (DataRow row in resultSet.Rows)
			{
				if (!(row["WebId"] as string == text))
				{
					continue;
				}
				flag = true;
				SPList val = elevatedWeb.Lists[new Guid(row["ListId"] as string)];
				foreach (string orderByColumnHeader2 in cachedResultSet.orderByColumnHeaders)
				{
					if (orderByColumnHeader2.StartsWith("ListProperty.", StringComparison.OrdinalIgnoreCase) || orderByColumnHeader2.StartsWith("ProjectProperty.", StringComparison.OrdinalIgnoreCase))
					{
						cachedResultSet.orderByColumnTypes.Add((SPFieldType)2);
						cachedResultSet.estimatedSize += CachedObjectUtils.EstimateSize((object)(SPFieldType)2);
						cachedResultSet.estimatedSize += 10;
						continue;
					}
					Guid result;
					if (val.Fields.ContainsField(orderByColumnHeader2))
					{
						cachedResultSet.orderByColumnTypes.Add(val.Fields.GetField(orderByColumnHeader2).Type);
					}
					else if (Guid.TryParse(orderByColumnHeader2, out result))
					{
						cachedResultSet.orderByColumnTypes.Add(val.Fields[result].Type);
					}
					else
					{
						ULS.SendTraceTag(6369557u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Couldn't find column{0} to sort by.", orderByColumnHeader2);
					}
					cachedResultSet.estimatedSize += CachedObjectUtils.EstimateSize((object)(SPFieldType)2);
					cachedResultSet.estimatedSize += 10;
				}
				break;
			}
			if (flag)
			{
				return;
			}
			SPWeb val2 = null;
			try
			{
				bool isSiteAdmin = elevatedWeb.CurrentUser.IsSiteAdmin;
				val2 = GetIdentityWeb(new Guid(resultSet.Rows[0]["WebId"] as string), elevatedWeb.Site, isSiteAdmin);
				SPList val3 = val2.Lists[new Guid(resultSet.Rows[0]["ListId"] as string)];
				foreach (string orderByColumnHeader3 in cachedResultSet.orderByColumnHeaders)
				{
					if (orderByColumnHeader3.StartsWith("ListProperty.", StringComparison.OrdinalIgnoreCase) || orderByColumnHeader3.StartsWith("ProjectProperty.", StringComparison.OrdinalIgnoreCase))
					{
						cachedResultSet.orderByColumnTypes.Add((SPFieldType)2);
						cachedResultSet.estimatedSize += CachedObjectUtils.EstimateSize((object)(SPFieldType)2);
						cachedResultSet.estimatedSize += 10;
						continue;
					}
					if (val3.Fields.ContainsField(orderByColumnHeader3))
					{
						cachedResultSet.orderByColumnTypes.Add(val3.Fields.GetField(orderByColumnHeader3).Type);
					}
					else
					{
						cachedResultSet.orderByColumnTypes.Add(val3.Fields[new Guid(orderByColumnHeader3)].Type);
					}
					cachedResultSet.estimatedSize += CachedObjectUtils.EstimateSize((object)(SPFieldType)2);
					cachedResultSet.estimatedSize += 10;
				}
			}
			finally
			{
				CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val2);
			}
		}
	}

	public DataTable GetCrossListQuery(SPSiteDataQuery query, SPWeb currentContext, bool onlyPopulateCache, bool useSpQueryOnList, int localLcid = 0)
	{
		return GetCrossListQueryResults(query, currentContext, onlyPopulateCache, useSpQueryOnList, localLcid)?.Data;
	}

	public SiteDataResults GetCrossListQueryResults(SPSiteDataQuery query, SPWeb currentContext, bool onlyPopulateCache, bool useSpQueryOnList, int localLcid)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		SiteCacheSettings siteCacheSettings = SiteCacheSettings.GetSiteCacheSettings(currentContext.Site);
		CLQData value = null;
		DataTable dataTable = null;
		DataTable dataTable2 = null;
		CultureInfo cultureInfo = null;
		if (localLcid == 0)
		{
			localLcid = CultureInfo.CurrentUICulture.LCID;
		}
		else
		{
			cultureInfo = CultureInfo.CurrentUICulture;
			Thread.CurrentThread.CurrentUICulture = new CultureInfo(localLcid);
		}
		checked
		{
			try
			{
				string key = query.Query + "|" + query.Webs + "|" + query.ViewFields + "|" + query.Lists + "|" + query.RowLimit.ToString(CultureInfo.InvariantCulture) + "|" + ((object)currentContext.Site.Zone).ToString() + "|" + localLcid.ToString(CultureInfo.InvariantCulture) + "|" + useSpQueryOnList;
				if (!childRowsForCrossListQuery.TryGetValue(key, out value) || (siteCacheSettings.CbqFlushOnSiteChange && value.siteLastModifiedTime != currentContext.Site.LastContentModifiedDate) || (siteCacheSettings.CbqFlushOnTimeChange && value.timeCached.AddSeconds(siteCacheSettings.CbqTimeToLive) < DateTime.Now) || (value.isError && value.timeCached.AddSeconds(10.0) < DateTime.Now))
				{
					lock (crossListQueryLockObject)
					{
						if (!childRowsForCrossListQuery.TryGetValue(key, out value) || (siteCacheSettings.CbqFlushOnSiteChange && value.siteLastModifiedTime != currentContext.Site.LastContentModifiedDate) || (siteCacheSettings.CbqFlushOnTimeChange && value.timeCached.AddSeconds(siteCacheSettings.CbqTimeToLive) < DateTime.Now) || (value.isError && value.timeCached.AddSeconds(10.0) < DateTime.Now))
						{
							value = new CLQData();
							value.siteLastModifiedTime = currentContext.Site.LastContentModifiedDate;
							value.timeCached = DateTime.Now;
							NormalizeQuery(query, value);
							SPSite site = null;
							SPSite site2 = null;
							SPWeb val = null;
							SPWeb val2 = null;
							try
							{
								site = factory.SuperUserSite;
								site2 = factory.SuperReaderSite;
								val = GetSuperUserIdentityWeb(site);
								val2 = GetSuperReaderIdentityWeb(site2);
								uint rowLimit = query.RowLimit;
								if (query.RowLimit != 0)
								{
									if (query.RowLimit < unchecked(uint.MaxValue / siteCacheSettings.CbqMultiplier))
									{
										query.RowLimit *= (uint)siteCacheSettings.CbqMultiplier;
									}
									else
									{
										query.RowLimit = uint.MaxValue;
									}
								}
								SiteDataResults siteData = CachedAreaUtils.GetSiteData(val2, query, useSpQueryOnList);
								SiteDataResults siteData2 = CachedAreaUtils.GetSiteData(val, query, useSpQueryOnList);
								value.isPartial = siteData.Partial || siteData2.Partial;
								dataTable2 = siteData2.Data;
								dataTable = siteData.Data;
								query.RowLimit = rowLimit;
								if (dataTable2.Rows.Count > 0)
								{
									GetFieldSortInformation(dataTable2, value, val);
								}
								else if (dataTable.Rows.Count > 0)
								{
									GetFieldSortInformation(dataTable, value, val2);
								}
								List<DataRow> list = new List<DataRow>();
								foreach (DataRow row in dataTable2.Rows)
								{
									if (int.Parse(row["_Level"] as string, CultureInfo.InvariantCulture) == 1)
									{
										list.Add(row);
										string text = row["UniqueId"] as string;
										value.majorIdsInSuperUserTable.Add(text);
										value.estimatedSize += CachedObjectUtils.EstimateSize(text);
										continue;
									}
									value.estimatedSize += 40;
									object[] itemArray = row.ItemArray;
									foreach (object value2 in itemArray)
									{
										value.estimatedSize += 10 + CachedObjectUtils.EstimateSize(value2);
									}
								}
								value.majorIdsInSuperUserTable.Sort();
								foreach (DataRow item in list)
								{
									item.Delete();
								}
								foreach (DataRow row2 in dataTable.Rows)
								{
									value.estimatedSize += 40;
									object[] itemArray2 = row2.ItemArray;
									foreach (object value3 in itemArray2)
									{
										value.estimatedSize += 10 + CachedObjectUtils.EstimateSize(value3);
									}
								}
								foreach (DataRow row3 in dataTable.Rows)
								{
									value.estimatedSize += 40;
									object[] itemArray3 = row3.ItemArray;
									foreach (object value4 in itemArray3)
									{
										value.estimatedSize += 10 + CachedObjectUtils.EstimateSize(value4);
									}
								}
								value.superUserRows = dataTable2;
								value.superReaderRows = dataTable;
								if (childRowsForCrossListQuery.ContainsKey(key))
								{
									AdjustEstimatedSize(-childRowsForCrossListQuery[key].estimatedSize, updateCacheTotal: false);
								}
								childRowsForCrossListQuery[key] = value;
								AdjustEstimatedSize(value.estimatedSize, updateCacheTotal: false);
								AdjustEstimatedSize(35L, updateCacheTotal: true);
							}
							catch (Exception exception)
							{
								value.isError = true;
								value.exception = exception;
								childRowsForCrossListQuery[key] = value;
								throw;
							}
							finally
							{
								CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val);
								CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val2);
								CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(site);
								CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(site2);
							}
						}
					}
				}
				if (onlyPopulateCache)
				{
					return null;
				}
				if (value.isError)
				{
					throw value.exception;
				}
				DataTable value5 = MergeDataTablesforCrossListQuery(value, currentContext, query.RowLimit);
				return new SiteDataResults(value5, value.isPartial);
			}
			finally
			{
				if (cultureInfo != null)
				{
					Thread.CurrentThread.CurrentUICulture = cultureInfo;
				}
			}
		}
	}

	private DataTable MergeDataTablesforCrossListQuery(CLQData cachedResult, SPWeb currentContext, uint rowLimit)
	{
		DataTable superUserRows = cachedResult.superUserRows;
		DataTable superReaderRows = cachedResult.superReaderRows;
		DataTable dataTable = new DataTable();
		dataTable.Locale = superUserRows.Locale;
		if (superUserRows.Rows.Count > 0)
		{
			foreach (DataColumn column in superUserRows.Columns)
			{
				dataTable.Columns.Add(column.ColumnName, column.DataType, column.Expression);
			}
			dataTable.Locale = superUserRows.Locale;
		}
		else
		{
			if (superReaderRows.Rows.Count <= 0)
			{
				return dataTable;
			}
			foreach (DataColumn column2 in superReaderRows.Columns)
			{
				dataTable.Columns.Add(column2.ColumnName, column2.DataType, column2.Expression);
			}
			dataTable.Locale = superReaderRows.Locale;
		}
		bool flag = false;
		Dictionary<string, DataRow> dictionary = null;
		if (superUserRows.Rows.Count > 0 && superReaderRows.Rows.Count > 0)
		{
			dictionary = new Dictionary<string, DataRow>();
			flag = true;
		}
		int num = 0;
		int num2 = 0;
		checked
		{
			while ((num < superUserRows.Rows.Count || num2 < superReaderRows.Rows.Count) && dataTable.Rows.Count < rowLimit)
			{
				if (num == superUserRows.Rows.Count)
				{
					DataRow dataRow = superReaderRows.Rows[num2++];
					if (!flag)
					{
						if (UserCanSeeRow(dataRow, currentContext, cachedResult.majorIdsInSuperUserTable))
						{
							dataTable.Rows.Add(dataRow.ItemArray);
						}
					}
					else if (!dictionary.ContainsKey(dataRow["UniqueId"] as string) && UserCanSeeRow(dataRow, currentContext, cachedResult.majorIdsInSuperUserTable))
					{
						dataTable.Rows.Add(dataRow.ItemArray);
					}
					continue;
				}
				if (num2 == superReaderRows.Rows.Count)
				{
					DataRow dataRow2 = superUserRows.Rows[num++];
					if (!flag)
					{
						if (UserCanSeeRow(dataRow2, currentContext, cachedResult.majorIdsInSuperUserTable))
						{
							dataTable.Rows.Add(dataRow2.ItemArray);
						}
						continue;
					}
					DataRow value = null;
					if (!dictionary.TryGetValue(dataRow2["UniqueId"] as string, out value))
					{
						if (UserCanSeeRow(dataRow2, currentContext, cachedResult.majorIdsInSuperUserTable))
						{
							dataTable.Rows.Add(dataRow2.ItemArray);
						}
					}
					else if (UserCanSeeRow(dataRow2, currentContext, cachedResult.majorIdsInSuperUserTable))
					{
						value.Delete();
						dataTable.Rows.Add(dataRow2.ItemArray);
					}
					continue;
				}
				DataRow dataRow3 = superUserRows.Rows[num];
				DataRow dataRow4 = superReaderRows.Rows[num2];
				if (SuperUserRowIsFirst(dataRow3, dataRow4, cachedResult))
				{
					if (UserCanSeeRow(dataRow3, currentContext, cachedResult.majorIdsInSuperUserTable))
					{
						DataRow value2 = null;
						bool flag2 = false;
						if (dictionary.TryGetValue(dataRow3["UniqueID"] as string, out value2))
						{
							value2.Delete();
						}
						else
						{
							flag2 = true;
						}
						dataTable.Rows.Add(dataRow3.ItemArray);
						if (flag2)
						{
							dictionary.Add(dataRow3["UniqueID"] as string, dataTable.Rows[dataTable.Rows.Count - 1]);
						}
					}
					num++;
				}
				else
				{
					if (UserCanSeeRow(dataRow4, currentContext, cachedResult.majorIdsInSuperUserTable) && !dictionary.ContainsKey(dataRow4["UniqueID"] as string))
					{
						dataTable.Rows.Add(dataRow4.ItemArray);
						dictionary.Add(dataRow4["UniqueID"] as string, dataTable.Rows[dataTable.Rows.Count - 1]);
					}
					num2++;
				}
			}
			foreach (string item in cachedResult.columnsToRemove)
			{
				dataTable.Columns.Remove(item);
			}
			return dataTable;
		}
	}

	private static int NormalizeIntCell(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		return int.Parse(value, CultureInfo.InvariantCulture);
	}

	private static bool NormalizeBoolCell(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		return bool.Parse(value);
	}

	private static double NormalizeDoubleCell(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0.0;
		}
		return double.Parse(value, CultureInfo.InvariantCulture);
	}

	private static DateTime NormalizeDateCell(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return DateTime.MinValue;
		}
		return DateTime.Parse(value, CultureInfo.InvariantCulture);
	}

	private static int CompareCell(string superUserCell, string superReaderCell, SPFieldType fieldType)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected I4, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		int result = 0;
		try
		{
			switch (fieldType - 1)
			{
			default:
				switch (fieldType - 19)
				{
				default:
					if ((int)fieldType == 29)
					{
						break;
					}
					goto end_IL_0009;
				case 0:
				case 2:
				case 3:
					break;
				case 1:
					goto end_IL_0009;
				}
				goto case 7;
			case 0:
			case 4:
			{
				int num3 = NormalizeIntCell(superUserCell);
				int num4 = NormalizeIntCell(superReaderCell);
				if (num3 < num4)
				{
					result = -1;
				}
				else
				{
					if (num3 != num4)
					{
						return 1;
					}
					result = 0;
				}
				goto end_IL_0002;
			}
			case 8:
			case 9:
			{
				double num = NormalizeDoubleCell(superUserCell);
				double num2 = NormalizeDoubleCell(superReaderCell);
				result = ((num < num2) ? (-1) : ((num != num2) ? 1 : 0));
				goto end_IL_0002;
			}
			case 7:
			{
				bool flag = NormalizeBoolCell(superUserCell);
				bool flag2 = NormalizeBoolCell(superReaderCell);
				result = ((flag != flag2) ? ((!flag) ? 1 : (-1)) : 0);
				goto end_IL_0002;
			}
			case 3:
			{
				DateTime t = NormalizeDateCell(superUserCell);
				DateTime t2 = NormalizeDateCell(superReaderCell);
				result = DateTime.Compare(t, t2);
				goto end_IL_0002;
			}
			case 1:
			case 2:
			case 5:
			case 6:
				break;
				end_IL_0009:
				break;
			}
			result = string.Compare(superUserCell, superReaderCell, StringComparison.OrdinalIgnoreCase);
			end_IL_0002:;
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(6369558u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Could not parse content for cells.  SuperUserCell = {0}, SuperReaderCell = {1}, contenttype = {2}.", superUserCell, superReaderCell, ((object)fieldType).ToString());
		}
		return result;
	}

	private static bool SuperUserRowIsFirst(DataRow superUserRow, DataRow superReaderRow, CLQData cacheResult)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			for (int i = 0; i < cacheResult.orderByColumnHeaders.Count; i++)
			{
				string columnName = cacheResult.orderByColumnHeaders[i];
				bool flag = cacheResult.orderByColumnAsc[i];
				SPFieldType fieldType = cacheResult.orderByColumnTypes[i];
				string text = superUserRow[columnName] as string;
				string text2 = superReaderRow[columnName] as string;
				if (text != null && text2 != null && text.Contains(";#"))
				{
					text = text.Substring(text.IndexOf(";#", StringComparison.OrdinalIgnoreCase) + 2);
					text2 = text2.Substring(text2.IndexOf(";#", StringComparison.OrdinalIgnoreCase) + 2);
				}
				int num = CompareCell(text, text2, fieldType);
				if (num != 0)
				{
					if (num < 0)
					{
						return flag;
					}
					return !flag;
				}
			}
			return true;
		}
	}

	private static SPBasePermissions PermissionToViewDraft(DraftVisibilityType draftVisibility)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected I4, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions result = (SPBasePermissions)1;
		switch ((int)draftVisibility)
		{
		case 2:
			result = (SPBasePermissions)16;
			break;
		case 1:
			result = (SPBasePermissions)4;
			break;
		case 0:
			result = (SPBasePermissions)1;
			break;
		}
		return result;
	}

	private bool UserCanSeeRow(DataRow row, SPWeb currentContext, List<string> majorIdsInSuperUserTable)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		ICacheManager cacheManager = base.ObjectFactory.CacheManager;
		string text = row["ScopeId"] as string;
		int num = text.IndexOf(";", StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			text = text.Substring(checked(num + 2));
		}
		try
		{
			Guid guid = new Guid(text);
			SPReusableAcl val = cacheManager.AclCache.GetAclForScope(guid);
			if (val == null)
			{
				SPSite superUserSite = factory.SuperUserSite;
				try
				{
					val = superUserSite.GetReusableAclForScope(guid);
				}
				finally
				{
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superUserSite);
				}
				cacheManager.AclCache[guid] = val;
			}
			if (val != null)
			{
				SPBasePermissions effectiveRightsForAcl = currentContext.Site.GetEffectiveRightsForAcl(val, currentContext);
				DraftVisibilityType draftVisibility = (DraftVisibilityType)int.Parse(row["ListProperty.DraftVersionVisibility"] as string, CultureInfo.InvariantCulture);
				SPFileLevel val2 = (SPFileLevel)checked((byte)int.Parse(row["_Level"] as string, CultureInfo.InvariantCulture));
				SPBasePermissions val3 = (SPBasePermissions)1;
				SPBasePermissions val4 = (SPBasePermissions)16;
				val4 = PermissionToViewDraft(draftVisibility);
				if ((int)val2 != 1)
				{
					val3 = val4;
				}
				if (val3 != val4 && (SPBasePermissions)(effectiveRightsForAcl & val4) == val4 && majorIdsInSuperUserTable.BinarySearch(row["UniqueId"] as string) < 0)
				{
					return false;
				}
				return (SPBasePermissions)(effectiveRightsForAcl & val3) == val3;
			}
		}
		catch (FormatException)
		{
		}
		catch (OverflowException)
		{
		}
		catch (ArgumentNullException)
		{
		}
		return true;
	}

	private static string BuildQueryDictionaryKey(string listName, SPQuery query)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(listName.ToUpperInvariant());
		stringBuilder.Append("|");
		stringBuilder.Append(query.Query);
		stringBuilder.Append("|");
		stringBuilder.Append(query.RowLimit.ToString(CultureInfo.InvariantCulture));
		if (!string.IsNullOrEmpty(query.ViewAttributes))
		{
			stringBuilder.Append("|");
			stringBuilder.Append(query.ViewAttributes);
		}
		if (query.Folder != null && !SPResourcePath.IsNullOrEmpty(query.Folder.ServerRelativePath))
		{
			stringBuilder.Append("|");
			stringBuilder.Append(query.Folder.ServerRelativePath.DecodedUrl);
		}
		return stringBuilder.ToString();
	}

	public List<ICachedListItem> GetChildForListByQuery(string listName, SPQuery query, SPWeb contextWeb, bool onlyPopulateCache, ref List<ICachedObjectWrapper> itemsFetched, bool skipIfThrottled = false)
	{
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		List<ICachedListItem> result = new List<ICachedListItem>();
		StringCollection[] value = null;
		StringCollection superReaderIDs = null;
		StringCollection superUserIDs = null;
		bool flag = true;
		Dictionary<string, CachedObjectWrapper> dictionary = new Dictionary<string, CachedObjectWrapper>();
		string text = BuildQueryDictionaryKey(listName, query);
		if (childIdsForQuery.TryGetValue(text, out value))
		{
			ULS.SendTraceTag(6369559u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Cache Hit for query Web - {0}, ListName - {1}, Query - {2}.", base.Path, listName, query.Query);
			superReaderIDs = value[0];
			superUserIDs = value[1];
			if (superUserIDs != null)
			{
				StringEnumerator enumerator = superUserIDs.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						if (!(factory.TryCreateListItemWrapperFromUrl(current) is CachedObjectWrapper cachedObjectWrapper))
						{
							flag = false;
							break;
						}
						dictionary[cachedObjectWrapper.ID] = cachedObjectWrapper;
					}
				}
				finally
				{
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			if (superReaderIDs != null && flag)
			{
				StringEnumerator enumerator2 = superReaderIDs.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						string current2 = enumerator2.Current;
						if (!(factory.TryCreateListItemWrapperFromUrl(current2) is CachedObjectWrapper cachedObjectWrapper2))
						{
							flag = false;
							break;
						}
						dictionary[cachedObjectWrapper2.ID] = cachedObjectWrapper2;
					}
				}
				finally
				{
					if (enumerator2 is IDisposable disposable2)
					{
						disposable2.Dispose();
					}
				}
			}
		}
		else
		{
			flag = false;
		}
		if (!flag)
		{
			ULS.SendTraceTag(6369560u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Cache miss for query Web (nor all entries not found) - {0}, ListName - {1}, Query - {2}.", base.Path, listName, query.Query);
			value = new StringCollection[2];
			dictionary.Clear();
			SPMonitoredScope val = new SPMonitoredScope("CachedArea: Caching SPQuery against against list: " + listName + ", web: " + base.ID, 50u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				SPSite superUserSite = factory.SuperUserSite;
				SPSite superReaderSite = factory.SuperReaderSite;
				SPWeb superUserIdentityWeb = GetSuperUserIdentityWeb(superUserSite);
				SPWeb val2 = null;
				Guid empty = Guid.Empty;
				try
				{
					superUserIDs = new StringCollection();
					superReaderIDs = new StringCollection();
					SPList val3 = superUserIdentityWeb.Lists[listName];
					if (val3 != null && (!skipIfThrottled || !val3.IsThrottled))
					{
						empty = val3.ID;
						checked
						{
							if (query.RowLimit != 0 && query.RowLimit < 200)
							{
								if (query.RowLimit < 66)
								{
									query.RowLimit *= 3;
								}
								else
								{
									query.RowLimit = 200u;
								}
							}
							ULS.SendTraceTag(6369561u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Fetching {0} items.", query.RowLimit);
							uint countItemsToFetch = 0u;
							uint countItemsFetched = 0u;
							if (query.RowLimit != 0 && query.RowLimit < uint.MaxValue)
							{
								countItemsToFetch = query.RowLimit;
								if (query.RowLimit > 200)
								{
									if (query.RowLimit > 200)
									{
										ULS.SendTraceTag(6369562u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "The caller is requesting '{0}' items which is more than the limit of '{0}'.", query.RowLimit, 200u);
									}
									query.RowLimit = 200u;
								}
							}
							else
							{
								query.RowLimit = 200u;
							}
							Dictionary<Guid, SPListItem> superUserItemMap = new Dictionary<Guid, SPListItem>();
							Dictionary<Guid, SPListItem> superReaderItemMap = new Dictionary<Guid, SPListItem>();
							bool enableMinorVersions = val3.EnableMinorVersions;
							ContentIterator ci = new ContentIterator();
							ULS.SendTraceTag(6369564u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Fetching super user items.");
							enableMinorVersions = true;
							ci.ProcessListItems(val3, query, delegate(SPListItem superUserItem)
							{
								superUserItemMap[superUserItem.UniqueId] = superUserItem;
								superUserIDs.Add(CachedListItemUtils.GetItemId(superUserItem));
								countItemsFetched++;
								if (countItemsToFetch != 0 && countItemsFetched >= countItemsToFetch)
								{
									ci.Cancel = true;
								}
							}, (SPListItem item, Exception e) => true);
							if (enableMinorVersions)
							{
								ULS.SendTraceTag(6369565u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Fetching SuperReader items.");
								countItemsFetched = 0u;
								val2 = GetSuperReaderIdentityWeb(superReaderSite);
								SPList list = val2.Lists[empty];
								ContentIterator readerIterator = new ContentIterator();
								query.ListItemCollectionPosition = null;
								readerIterator.ProcessListItems(list, query, delegate(SPListItem superReaderListItem)
								{
									superReaderItemMap[superReaderListItem.UniqueId] = superReaderListItem;
									superReaderIDs.Add(CachedListItemUtils.GetItemId(superReaderListItem));
									countItemsFetched++;
									if (countItemsToFetch != 0 && countItemsFetched >= countItemsToFetch)
									{
										readerIterator.Cancel = true;
									}
								}, (SPListItem item, Exception e) => true);
							}
							else
							{
								StringEnumerator enumerator3 = superUserIDs.GetEnumerator();
								try
								{
									while (enumerator3.MoveNext())
									{
										string current3 = enumerator3.Current;
										superReaderIDs.Add(current3);
									}
								}
								finally
								{
									if (enumerator3 is IDisposable disposable3)
									{
										disposable3.Dispose();
									}
								}
							}
							List<FieldMetaData> fieldInfo = null;
							foreach (Guid key in superUserItemMap.Keys)
							{
								SPListItem value2 = null;
								superUserItemMap.TryGetValue(key, out value2);
								SPListItem value3 = null;
								superReaderItemMap.TryGetValue(key, out value3);
								CachedObjectWrapper cachedObjectWrapper3 = factory.CreateWrappedObject(value2, value3, ref fieldInfo);
								if (cachedObjectWrapper3 != null)
								{
									dictionary[cachedObjectWrapper3.ID] = cachedObjectWrapper3;
									if (onlyPopulateCache)
									{
										itemsFetched.Add(cachedObjectWrapper3);
									}
								}
							}
							if (enableMinorVersions)
							{
								foreach (Guid key2 in superReaderItemMap.Keys)
								{
									if (!superUserItemMap.ContainsKey(key2))
									{
										CachedObjectWrapper cachedObjectWrapper4 = factory.CreateWrappedObject(null, superReaderItemMap[key2], ref fieldInfo);
										if (onlyPopulateCache)
										{
											itemsFetched.Add(cachedObjectWrapper4);
										}
										dictionary[cachedObjectWrapper4.ID] = cachedObjectWrapper4;
									}
								}
							}
							ULS.SendTraceTag(6369566u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Merging super user and super reader items.");
							value[0] = superReaderIDs;
							value[1] = superUserIDs;
						}
						if (query.RowLimit != 0 && query.RowLimit < uint.MaxValue)
						{
							query.RowLimit /= 3;
						}
					}
				}
				catch (ArgumentOutOfRangeException)
				{
				}
				catch (ArgumentException)
				{
				}
				finally
				{
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(superUserIdentityWeb);
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val2);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superUserSite);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superReaderSite);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			childIdsForQuery[text] = value;
			AdjustEstimatedSize(text);
			if (onlyPopulateCache)
			{
				return null;
			}
			if (value != null)
			{
				AdjustEstimatedSize(40L, updateCacheTotal: false);
				StringCollection[] array = value;
				foreach (StringCollection stringCollection in array)
				{
					if (stringCollection != null)
					{
						AdjustEstimatedSize(40L, updateCacheTotal: false);
						StringEnumerator enumerator6 = stringCollection.GetEnumerator();
						try
						{
							while (enumerator6.MoveNext())
							{
								string current6 = enumerator6.Current;
								AdjustEstimatedSize(current6);
								AdjustEstimatedSize(10);
							}
						}
						finally
						{
							if (enumerator6 is IDisposable disposable4)
							{
								disposable4.Dispose();
							}
						}
					}
					AdjustEstimatedSize(10);
				}
			}
			AdjustEstimatedSize(35L, updateCacheTotal: true);
		}
		ULS.SendTraceTag(6369567u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Creating result set.");
		StringCollection stringCollection2 = new StringCollection();
		if (superUserIDs != null)
		{
			ULS.SendTraceTag(6369568u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Adding super user IDs.");
			StringEnumerator enumerator7 = superUserIDs.GetEnumerator();
			try
			{
				while (enumerator7.MoveNext())
				{
					string current7 = enumerator7.Current;
					stringCollection2.Add(current7);
				}
			}
			finally
			{
				if (enumerator7 is IDisposable disposable5)
				{
					disposable5.Dispose();
				}
			}
		}
		StringCollection stringCollection3 = new StringCollection();
		if (superReaderIDs != null)
		{
			ULS.SendTraceTag(6369569u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Adding Super Reader IDs.");
			StringEnumerator enumerator8 = superReaderIDs.GetEnumerator();
			try
			{
				while (enumerator8.MoveNext())
				{
					string current8 = enumerator8.Current;
					stringCollection3.Add(current8);
				}
			}
			finally
			{
				if (enumerator8 is IDisposable disposable6)
				{
					disposable6.Dispose();
				}
			}
		}
		if (stringCollection3 == null || stringCollection3.Count == 0)
		{
			ULS.SendTraceTag(6369570u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Nothing from SuperReaders.");
			if (stringCollection2 != null)
			{
				result = CreateResultSetFromSuperUser(stringCollection2, dictionary, contextWeb, query);
			}
		}
		else if (stringCollection2 == null || stringCollection2.Count == 0)
		{
			ULS.SendTraceTag(6369571u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Nothing from SuperUsers.");
			if (stringCollection3 != null)
			{
				result = CreateResultSetFromSuperReader(stringCollection3, dictionary, contextWeb, query);
			}
		}
		else
		{
			ULS.SendTraceTag(6369600u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Content from SuperReaders and SuperUsers.  Merging.");
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<root>" + query.Query + "</root>");
			XmlElement xmlElement = xmlDocument.SelectSingleNode("root/OrderBy") as XmlElement;
			List<XmlElement> list2 = new List<XmlElement>();
			if (xmlElement != null)
			{
				foreach (XmlNode childNode in xmlElement.ChildNodes)
				{
					list2.Add(childNode as XmlElement);
				}
			}
			result = CreateResultSetFromSuperUserAndSuperReader(stringCollection3, stringCollection2, dictionary, contextWeb, query, list2, base.ObjectFactory);
		}
		return result;
	}

	private static bool IsLessThan(object lhs, object rhs)
	{
		if (rhs == null)
		{
			return false;
		}
		if (lhs == null)
		{
			return true;
		}
		string text = lhs as string;
		string text2 = rhs as string;
		if (text != null && text2 != null)
		{
			return string.Compare(text, text2, StringComparison.OrdinalIgnoreCase) < 0;
		}
		if (lhs is DateTime && rhs is DateTime)
		{
			return (DateTime)lhs < (DateTime)rhs;
		}
		if (lhs is int && rhs is int)
		{
			return (int)lhs < (int)rhs;
		}
		if (lhs is Guid && rhs is Guid)
		{
			return string.Compare(lhs.ToString(), rhs.ToString(), StringComparison.OrdinalIgnoreCase) < 0;
		}
		if (lhs is bool && rhs is bool)
		{
			if ((bool)lhs)
			{
				return true;
			}
			return false;
		}
		if (lhs is int && rhs is int)
		{
			return (int)lhs < (int)rhs;
		}
		if (lhs is double && rhs is double)
		{
			return (double)lhs < (double)rhs;
		}
		throw new InvalidOperationException();
	}

	private static bool IsBefore(ICachedListItem lhs, ICachedListItem rhs, List<XmlElement> fieldRefs)
	{
		if (fieldRefs.Count > 0)
		{
			foreach (XmlElement fieldRef in fieldRefs)
			{
				if (fieldRef.Attributes["Name"] != null)
				{
					string value = fieldRef.Attributes["Name"].Value;
					bool flag = true;
					if (fieldRef.Attributes["Ascending"] != null)
					{
						flag = bool.Parse(fieldRef.Attributes["Ascending"].Value);
					}
					if (IsLessThan(lhs[value], rhs[value]))
					{
						return flag;
					}
					if (!IsLessThan(lhs[value], rhs[value]))
					{
						return !flag;
					}
					continue;
				}
				throw new InvalidOperationException();
			}
			return true;
		}
		return lhs.ListItemId < rhs.ListItemId;
	}

	private static bool UserCanSee(CachedObjectWrapper wrapper, SPWeb contextWeb, ObjectVisibility visibility, out ICachedListItem correctItem)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		correctItem = null;
		if (wrapper.MajorVersion == null && visibility != ObjectVisibility.SuperReader)
		{
			if (wrapper.MinorVersion is CachedListItem cachedListItem && cachedListItem.UserHasRights(contextWeb, cachedListItem.DraftViewRightsRequired))
			{
				correctItem = wrapper.MinorVersion;
				return true;
			}
			return false;
		}
		if (wrapper.MinorVersion == null && visibility != ObjectVisibility.SuperUser)
		{
			if (wrapper.MajorVersion.UserHasRights(contextWeb, (SPBasePermissions)1))
			{
				correctItem = wrapper.MajorVersion as ICachedListItem;
				return true;
			}
			return false;
		}
		switch (visibility)
		{
		case ObjectVisibility.SuperUser:
			if (wrapper.MinorVersion is CachedListItem cachedListItem4 && cachedListItem4.UserHasRights(contextWeb, cachedListItem4.DraftViewRightsRequired))
			{
				correctItem = wrapper.MinorVersion;
				return true;
			}
			return false;
		case ObjectVisibility.SuperReader:
			if (wrapper.MinorVersion is CachedListItem cachedListItem3 && cachedListItem3.UserHasRights(contextWeb, cachedListItem3.DraftViewRightsRequired))
			{
				return false;
			}
			if (wrapper.MajorVersion != null && wrapper.MajorVersion.UserHasRights(contextWeb, (SPBasePermissions)1))
			{
				correctItem = wrapper.MajorVersion as ICachedListItem;
				return true;
			}
			return false;
		default:
			if (wrapper.MinorVersion is CachedListItem cachedListItem2 && cachedListItem2.UserHasRights(contextWeb, cachedListItem2.DraftViewRightsRequired))
			{
				correctItem = wrapper.MinorVersion;
				return true;
			}
			if (wrapper.MajorVersion.UserHasRights(contextWeb, (SPBasePermissions)1))
			{
				correctItem = wrapper.MajorVersion as ICachedListItem;
				return true;
			}
			return false;
		}
	}

	private static List<ICachedListItem> CreateResultSetFromSuperUserAndSuperReader(StringCollection superReaderItemIDs, StringCollection superUserItemIDs, Dictionary<string, CachedObjectWrapper> cachedObjects, SPWeb contextWeb, SPQuery query, List<XmlElement> fieldrefs, ICachedObjectFactory objectFactory)
	{
		int num = 0;
		uint num2 = query.RowLimit;
		if (num2 == 0)
		{
			num2 = uint.MaxValue;
		}
		List<ICachedListItem> list = new List<ICachedListItem>();
		int num3 = 0;
		int num4 = 0;
		StringCollection stringCollection = new StringCollection();
		StringCollection stringCollection2 = new StringCollection();
		StringEnumerator enumerator = superUserItemIDs.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				CachedObjectWrapper value = null;
				cachedObjects.TryGetValue(current, out value);
				if (value == null || (contextWeb.CurrentUser.UserToken != objectFactory.SuperUserSite.UserToken && !UserCanSee(value, contextWeb, ObjectVisibility.SuperUser, out var _)))
				{
					stringCollection.Add(current);
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		StringEnumerator enumerator2 = superReaderItemIDs.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				string current2 = enumerator2.Current;
				if (!UserCanSee(cachedObjects[current2], contextWeb, ObjectVisibility.SuperReader, out var _))
				{
					stringCollection2.Add(current2);
				}
			}
		}
		finally
		{
			if (enumerator2 is IDisposable disposable2)
			{
				disposable2.Dispose();
			}
		}
		StringEnumerator enumerator3 = stringCollection.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				string current3 = enumerator3.Current;
				superUserItemIDs.Remove(current3);
			}
		}
		finally
		{
			if (enumerator3 is IDisposable disposable3)
			{
				disposable3.Dispose();
			}
		}
		StringEnumerator enumerator4 = stringCollection2.GetEnumerator();
		try
		{
			while (enumerator4.MoveNext())
			{
				string current4 = enumerator4.Current;
				superReaderItemIDs.Remove(current4);
			}
		}
		finally
		{
			if (enumerator4 is IDisposable disposable4)
			{
				disposable4.Dispose();
			}
		}
		checked
		{
			while (num < num2 && (num3 < superReaderItemIDs.Count || num4 < superUserItemIDs.Count))
			{
				if (num3 == superReaderItemIDs.Count)
				{
					ICachedListItem correctItem3 = null;
					if (UserCanSee(cachedObjects[superUserItemIDs[num4]], contextWeb, ObjectVisibility.Both, out correctItem3))
					{
						list.Add(correctItem3);
					}
					num4++;
					continue;
				}
				if (num4 == superUserItemIDs.Count)
				{
					ICachedListItem correctItem4 = null;
					if (UserCanSee(cachedObjects[superReaderItemIDs[num3]], contextWeb, ObjectVisibility.SuperReader, out correctItem4))
					{
						list.Add(correctItem4);
					}
					num3++;
					continue;
				}
				ICachedListItem correctItem5 = null;
				ICachedListItem correctItem6 = null;
				if (UserCanSee(cachedObjects[superReaderItemIDs[num3]], contextWeb, ObjectVisibility.SuperReader, out correctItem5))
				{
					if (UserCanSee(cachedObjects[superUserItemIDs[num4]], contextWeb, ObjectVisibility.SuperUser, out correctItem6))
					{
						if (IsBefore(correctItem5, correctItem6, fieldrefs))
						{
							superUserItemIDs.Remove(correctItem5.ID);
							list.Add(correctItem5);
							num3++;
						}
						else
						{
							superReaderItemIDs.Remove(correctItem6.ID);
							list.Add(correctItem6);
							num4++;
						}
					}
					else
					{
						num4++;
					}
				}
				else
				{
					num3++;
				}
			}
			return list;
		}
	}

	private static List<ICachedListItem> CreateResultSetFromSuperReader(StringCollection superReaderItemIDs, Dictionary<string, CachedObjectWrapper> superReaderCachedObjects, SPWeb contextWeb, SPQuery query)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		List<ICachedListItem> list = new List<ICachedListItem>();
		StringEnumerator enumerator = superReaderItemIDs.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (!superReaderCachedObjects.TryGetValue(current, out var value))
				{
					continue;
				}
				CachedListItem cachedListItem = value.MinorVersion as CachedListItem;
				CachedListItem cachedListItem2 = value.MajorVersion as CachedListItem;
				if (((cachedListItem2 != null && cachedListItem2.UserHasRights(contextWeb)) || (cachedListItem != null && cachedListItem.UserHasRights(contextWeb, cachedListItem.DraftViewRightsRequired))) && (cachedListItem == null || !cachedListItem.UserHasRights(contextWeb, cachedListItem.DraftViewRightsRequired) || (cachedListItem2 == null && cachedListItem.UserHasRights(contextWeb, cachedListItem.DraftViewRightsRequired))))
				{
					if (cachedListItem2 != null)
					{
						list.Add(cachedListItem2);
					}
					else
					{
						list.Add(cachedListItem);
					}
					num = checked(num + 1);
					if (query.RowLimit != 0 && num == query.RowLimit)
					{
						break;
					}
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return list;
	}

	private static List<ICachedListItem> CreateResultSetFromSuperUser(StringCollection superUserItemIDs, Dictionary<string, CachedObjectWrapper> superUserCachedObjects, SPWeb contextWeb, SPQuery query)
	{
		int num = 0;
		List<ICachedListItem> list = new List<ICachedListItem>();
		if (superUserItemIDs != null)
		{
			StringEnumerator enumerator = superUserItemIDs.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if (superUserCachedObjects.TryGetValue(current, out var value) && value != null && value.GetCorrectVersionForUser(contextWeb) is ICachedListItem cachedListItem && cachedListItem.UserHasRights(contextWeb, (SPBasePermissions)1))
					{
						list.Add(cachedListItem);
						num = checked(num + 1);
						if (query.RowLimit != 0 && num == query.RowLimit)
						{
							break;
						}
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		return list;
	}

	[PoundPercentUnsafe(Message = "Use GetChildListByPath(SPResourcePath) instead", ID = "21EEBA2C-E56D-475F-A7A6-DC5D17E3D18D")]
	public ICachedList GetChildListByUrl(string listurl)
	{
		return GetChildListByPath(SPResourcePath.FromLegacyUrl(listurl));
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
	public ICachedList GetChildListByPath(SPResourcePath path)
	{
		ICachedList value = null;
		checked
		{
			if (!childListsByUrl.TryGetValue(path, out value))
			{
				SPSite superReaderSite = factory.SuperReaderSite;
				SPWeb superReaderIdentityWeb = GetSuperReaderIdentityWeb(superReaderSite);
				try
				{
					SPList val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/23/2016", "CachedAreaResourcePath")) ? superReaderIdentityWeb.GetList(CommonUtilities.ConcatUrls(superReaderIdentityWeb.Url, path.DecodedUrl)) : superReaderIdentityWeb.GetList(SPUrlUtility.CombineUrl(SPResourcePath.FromDecodedUrl(superReaderIdentityWeb.Url), path)));
					if (val != null)
					{
						value = new CachedList(val, factory);
					}
				}
				catch (ArgumentOutOfRangeException)
				{
					ULS.SendTraceTag(6369601u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to get List with URL {0} from web {1}.", path, base.Path);
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(6369602u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to get List with URL {0} from web {1}.", path, base.Path);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(6369603u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to get List with URL {0} from web {1}.", path, base.Path);
				}
				finally
				{
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(superReaderIdentityWeb);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superReaderSite);
				}
				childListsByUrl[path] = value;
				childListsByUrlSize += CachedObjectUtils.EstimateSize(path);
				AdjustEstimatedSize(path);
				if (value != null)
				{
					AdjustEstimatedSize(value.EstimatedSize, updateCacheTotal: false);
					childListsByUrlSize += value.EstimatedSize;
				}
				AdjustEstimatedSize(35L, updateCacheTotal: true);
				childListsByUrlSize += 35L;
			}
			return value;
		}
	}

	public ICachedList GetChildListByGuid(Guid listIdGuid)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		ICachedList value = null;
		string text = listIdGuid.ToString();
		checked
		{
			if (!childListsByGuid.TryGetValue(text.ToString(), out value))
			{
				SPMonitoredScope val = new SPMonitoredScope("Load ICachedList:" + text, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
				try
				{
					SPSite superReaderSite = factory.SuperReaderSite;
					SPWeb superReaderIdentityWeb = GetSuperReaderIdentityWeb(superReaderSite);
					try
					{
						SPList list = null;
						CommonUtilities.TryGetListByID(superReaderIdentityWeb, listIdGuid, attemptCleanup: false, out list);
						if (list != null)
						{
							value = new CachedList(list, factory);
						}
					}
					catch (ArgumentOutOfRangeException)
					{
						ULS.SendTraceTag(6369604u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to get List with ID {0} from web {1}.", text, base.Path);
					}
					catch (FileNotFoundException)
					{
						ULS.SendTraceTag(6369605u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to get List with ID {0} from web {1}.", text, base.Path);
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(6369606u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to get List with ID {0} from web {1}.", text, base.Path);
					}
					finally
					{
						CachedObjectFactoryUtils.DisposeOfWebIfNecessary(superReaderIdentityWeb);
						CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superReaderSite);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				childListsByGuid[text] = value;
				AdjustEstimatedSize(text);
				childListsByGuidSize += CachedObjectUtils.EstimateSize(text);
				if (value != null)
				{
					AdjustEstimatedSize(value.EstimatedSize, updateCacheTotal: false);
					childListsByGuidSize += value.EstimatedSize;
				}
				AdjustEstimatedSize(35L, updateCacheTotal: true);
				childListsByGuidSize += 35L;
			}
			return value;
		}
	}

	public ICachedList GetChildList(string listName)
	{
		ICachedList value = null;
		checked
		{
			if (!childLists.TryGetValue(listName, out value))
			{
				SPSite superReaderSite = factory.SuperReaderSite;
				SPWeb superReaderIdentityWeb = GetSuperReaderIdentityWeb(superReaderSite);
				try
				{
					SPListCollection lists = superReaderIdentityWeb.Lists;
					SPList val = null;
					if (lists != null)
					{
						val = lists[listName];
					}
					if (val != null)
					{
						value = new CachedList(val, factory);
					}
				}
				catch (ArgumentOutOfRangeException)
				{
					ULS.SendTraceTag(6369607u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to get List named {0} from web {1}.", listName, base.Path);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(6369608u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Unable to get List named {0} from web {1}.", listName, base.Path);
				}
				finally
				{
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(superReaderIdentityWeb);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superReaderSite);
				}
				childLists[listName] = value;
				AdjustEstimatedSize(listName);
				childListsSize += CachedObjectUtils.EstimateSize(listName);
				if (value != null)
				{
					AdjustEstimatedSize(value.EstimatedSize, updateCacheTotal: false);
					childListsSize += value.EstimatedSize;
				}
				AdjustEstimatedSize(35L, updateCacheTotal: true);
				childListsSize += 35L;
			}
			return value;
		}
	}

	public void RemoveListsFromWeb()
	{
		childLists = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, ICachedList>();
		checked
		{
			AdjustEstimatedSize(childListsSize * -1);
			childListsByGuid = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, ICachedList>();
			AdjustEstimatedSize(childListsByGuidSize * -1);
			childListsByUrl = new Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<SPResourcePath, ICachedList>();
			AdjustEstimatedSize(childListsByUrlSize * -1);
			ULS.SendTraceTag(6369609u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "RemoveListsFromWeb : Removing list from web with id = '{0}' url = '{1}'.", base.AreaId, base.Path);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "17354053-2D88-4234-BADC-7D5BCC34FB07" })]
	public string GetEffectiveAvailablePageLayoutsString(ICachedObjectFactory factory)
	{
		string empty = string.Empty;
		ICachedArea cachedArea = this;
		do
		{
			empty = ((!cachedArea.Properties.ContainsKey("__PageLayouts")) ? "" : (cachedArea.Properties["__PageLayouts"] as string));
			if (cachedArea.ParentID != null)
			{
				cachedArea = factory.CreateObjectFromID(cachedArea.ParentID, NodeTypes.Area, null) as CachedArea;
			}
		}
		while (cachedArea != null && PublishingWeb.IsPropertyInherited(empty));
		return empty;
	}

	public string GetEffectiveDefaultPageLayoutString()
	{
		ICachedArea cachedArea = this;
		string text = string.Empty;
		if (cachedArea.Properties.ContainsKey("__DefaultPageLayout"))
		{
			text = cachedArea.Properties["__DefaultPageLayout"] as string;
		}
		while (PublishingWeb.IsPropertyInherited(text) && cachedArea.Parent != null)
		{
			cachedArea = cachedArea.Parent as CachedArea;
			text = ((!cachedArea.Properties.ContainsKey("__DefaultPageLayout")) ? string.Empty : (cachedArea.Properties["__DefaultPageLayout"] as string));
		}
		return string.IsNullOrEmpty(text) ? "" : text;
	}

	public string GetEffectiveNewPageUrlToken()
	{
		ICachedArea cachedArea = this;
		string text = string.Empty;
		if (cachedArea.Properties.ContainsKey("__NewPageUrlToken"))
		{
			text = cachedArea.Properties["__NewPageUrlToken"] as string;
		}
		while (PublishingWeb.IsPropertyInherited(text) && cachedArea.Parent != null)
		{
			cachedArea = cachedArea.Parent as CachedArea;
			text = ((!cachedArea.Properties.ContainsKey("__NewPageUrlToken")) ? string.Empty : (cachedArea.Properties["__NewPageUrlToken"] as string));
		}
		return string.IsNullOrEmpty(text) ? "NewPage" : text;
	}

	internal static SPWeb GetIdentityWeb(Guid webId, SPSite elevatedSite, bool isSuperUser)
	{
		Hashtable hashtable = null;
		hashtable = ((!isSuperUser) ? CachedObjectFactory.SuperReaderSiteWebHashtableForRequest : CachedObjectFactory.SuperUserSiteWebHashtableForRequest);
		string key = webId.ToString() + elevatedSite.ID.ToString();
		object obj = hashtable[key];
		SPWeb val = (SPWeb)((obj is SPWeb) ? obj : null);
		if (val == null)
		{
			val = (SPWeb)(hashtable[key] = elevatedSite.OpenWeb(webId));
		}
		return val;
	}

	private SPWeb GetSuperReaderIdentityWeb(SPSite site)
	{
		return GetIdentityWeb(base.WebId, site, isSuperUser: false);
	}

	private SPWeb GetSuperUserIdentityWeb(SPSite site)
	{
		return GetIdentityWeb(base.WebId, site, isSuperUser: true);
	}

	private void PopulatedCatalogSettings(string url)
	{
		if (catalogSettingsCache == null)
		{
			return;
		}
		List<CatalogConnectionSettings> list = (List<CatalogConnectionSettings>)CatalogConnectionManager.ReadFromPropertyBag(webProperties, url);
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
				ULS.SendTraceTag(6369610u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Incorrect configuration for connection {0}. Rewrite was specified but no rewrite template was provided", item.CatalogUrl);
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

	private void LoadSiteServicesAddinsSettings(string url)
	{
		if (siteServicesAddinsSettingsCache == null)
		{
			return;
		}
		IEnumerable<AddinSettings> enumerable = SiteServicesAddins.ReadFromPropertyBag(webProperties, url);
		if (enumerable == null)
		{
			return;
		}
		foreach (AddinSettings item in enumerable)
		{
			siteServicesAddinsSettingsCache.Add(item.Id, item);
			AdjustEstimatedSize(item);
		}
	}
}

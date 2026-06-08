using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedObjectFactoryByRequest : ICachedObjectFactory, IDisposable
{
	private const string rootAreaKeyPrefix = "RootArea:";

	private IDictionary<string, ICacheAble> cachedObjects = new Dictionary<string, ICacheAble>();

	private IDictionary<Guid, string> areaIdCache = new Dictionary<Guid, string>();

	private IDictionary<string, SPWeb> elevatedWebCache = new Dictionary<string, SPWeb>();

	private IDictionary<string, SPWeb> webCache = new Dictionary<string, SPWeb>();

	private IList<SPWeb> orderedWebListByUrlLength = new List<SPWeb>();

	private readonly ICacheManager cacheManager;

	private readonly string rootWebUrl;

	private SPSite elevatedSite;

	public ICachedArea TryGetRootArea
	{
		get
		{
			string absolutePath = rootWebUrl;
			try
			{
				if (absolutePath != null)
				{
					absolutePath = new Uri(rootWebUrl).AbsolutePath;
				}
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(8221140u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "UriFormatException, Uri:{0}, Message:{1}", rootWebUrl, ex.Message);
			}
			return TryGetObject<ICachedArea>(absolutePath);
		}
	}

	public ICachedArea RootArea
	{
		get
		{
			ICachedArea cachedArea = this["RootArea:" + rootWebUrl] as ICachedArea;
			if (cachedArea == null)
			{
				cachedArea = CreateWebFromUrl(rootWebUrl);
				this["RootArea:" + rootWebUrl] = cachedArea;
			}
			return cachedArea;
		}
	}

	public ICacheManager CacheManager => cacheManager;

	public SPSite SuperUserSite => ElevatedSite;

	public SPSite SuperReaderSite => ElevatedSite;

	public SPSite ElevatedSite
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			if (elevatedSite == null)
			{
				Guid siteId = CacheManager.SiteId;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Expected O, but got Unknown
					elevatedSite = new SPSite(siteId);
				});
			}
			return elevatedSite;
		}
	}

	private ICacheAble this[string key]
	{
		get
		{
			key = NormalizeCacheKey(key);
			ICacheAble value = null;
			cachedObjects.TryGetValue(key, out value);
			return value;
		}
		set
		{
			cachedObjects[NormalizeCacheKey(key)] = value;
		}
	}

	public CachedObjectFactoryByRequest(ICacheManager cacheManager, string rootWebUrl)
	{
		this.cacheManager = cacheManager;
		this.rootWebUrl = rootWebUrl;
	}

	public ICachedArea CreateObject(PublishingWeb area)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		if (area == null)
		{
			ULS.SendTraceTag(6369499u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Tried creating ICachedArea using null value");
			return null;
		}
		string areaId = CachedAreaUtils.GetAreaId(area.Web);
		ICachedArea cachedArea = this[areaId] as ICachedArea;
		if (cachedArea == null)
		{
			SPMonitoredScope val = new SPMonitoredScope("CachedObjectFactoryByRequest: CreateObject, caching Web", 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				cachedArea = new CachedAreaByRequest(this, area);
				AddAreaToCache(cachedArea);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return cachedArea;
	}

	public IMobileCache CreateMobileCache(SPSite site)
	{
		if (site == null)
		{
			ULS.SendTraceTag(6369500u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Tried creating IMobileCache using null value");
			return null;
		}
		IMobileCache mobileCache = this[site.ID.ToString()] as IMobileCache;
		if (mobileCache == null)
		{
			mobileCache = new MobileCacheByRequest(cacheManager);
			this[site.ID.ToString()] = mobileCache;
		}
		return mobileCache;
	}

	public ICachedArea CreateWebFromUrl(string url, Guid webIdHint = default(Guid))
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		if (!(this[url] is ICachedArea result))
		{
			SPMonitoredScope val = new SPMonitoredScope("CachedObjectFactoryByRequest: CreateWebFromUrl, caching Web at: " + url, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				SPWeb web = ((webIdHint != Guid.Empty) ? OpenWebFromSuperUserSite(webIdHint) : OpenWebFromSuperUserSite(url));
				return CreateObject(PublishingWeb.GetPublishingWeb(web));
			}
			catch (SPException)
			{
				return null;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return result;
	}

	public ICachedPageLayout CreateObject(PageLayout pageLayout)
	{
		if (pageLayout == null)
		{
			ULS.SendTraceTag(6369501u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreateObject : called with null parameter.");
			return null;
		}
		ICachedPageLayout cachedPageLayout = null;
		string pageLayoutId = CachedPageLayoutUtils.GetPageLayoutId(pageLayout);
		return (ICachedPageLayout)(ContainsKey(pageLayoutId) ? (this[pageLayoutId] as ICachedPageLayout) : (this[pageLayoutId] = new CachedPageLayoutByRequest(this, pageLayout)));
	}

	public T TryGetObject<T>(string serverRelativeUrl, SPWeb contextWeb) where T : class, ICachedObject
	{
		return TryGetObject<T>(serverRelativeUrl);
	}

	public T TryGetObject<T>(string serverRelativeUrl) where T : class, ICachedObject
	{
		if (serverRelativeUrl == null)
		{
			ULS.SendTraceTag(6369502u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreateObject : called with null parameter.");
			return null;
		}
		serverRelativeUrl = CachedObjectFactoryUtils.NormalizeUrl(serverRelativeUrl);
		return this[serverRelativeUrl] as T;
	}

	public T TryGetObject<T>(Guid id) where T : class, ICachedObject
	{
		return this[id.ToString()] as T;
	}

	public ICachedListItem CreateObject(SPListItem listItem)
	{
		ICachedListItem cachedListItem = null;
		string itemId = CachedListItemUtils.GetItemId(listItem);
		if (ContainsKey(itemId))
		{
			cachedListItem = this[itemId] as ICachedListItem;
		}
		else
		{
			if (PublishingPage.IsPublishingPage(listItem))
			{
				return CreateObject(new PublishingPage(listItem));
			}
			cachedListItem = (ICachedListItem)(this[itemId] = new CachedListItemByRequest(this, listItem));
		}
		return cachedListItem;
	}

	public void FlushItem(string id)
	{
		if (id == null)
		{
			return;
		}
		id = NormalizeCacheKey(id);
		ICacheAble cacheAble = this[id];
		if (cacheAble != null)
		{
			if (cacheAble is IDisposable)
			{
				(cacheAble as IDisposable).Dispose();
			}
			cachedObjects.Remove(id);
		}
	}

	public ICachedListItem CreateListItemFromUrl(string url, SPWeb contextWeb, bool enableCheckedOutItem = false)
	{
		//IL_01fe: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		url = CachedObjectFactoryUtils.NormalizeUrl(url);
		ICachedListItem cachedListItem = null;
		if (ContainsKey(url))
		{
			cachedListItem = this[url] as ICachedListItem;
		}
		else
		{
			SPMonitoredScope val = new SPMonitoredScope("CachedObjectFactoryByRequest: Caching ListItem at: " + url, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				SPListItem val2 = null;
				if (!url.StartsWith(contextWeb.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
				{
					if (CreateWebFromUrl(url) is CachedAreaByRequest cachedAreaByRequest)
					{
						object objectFromWeb = GetObjectFromWeb(url, cachedAreaByRequest.Area.Web);
						val2 = (SPListItem)((objectFromWeb is SPListItem) ? objectFromWeb : null);
					}
				}
				else
				{
					val2 = CachedObjectFactoryUtils.IgnoreUnauthorizedAccessException(() => contextWeb.GetListItem(url));
				}
				if (val2 != null)
				{
					cachedListItem = CreateObject(val2);
				}
				else
				{
					ULS.SendTraceTag(6369503u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreateListItemFromUrl Unable to retrive SPListItem.", url);
				}
			}
			catch (UnauthorizedAccessException)
			{
				cachedListItem = null;
				ULS.SendTraceTag(7960160u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "CreateListItemFromUrl failed with UnauthorizedAccessException. Url = '{0}'.", url);
			}
			catch (FileNotFoundException)
			{
				cachedListItem = null;
				ULS.SendTraceTag(6369504u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreateListItemFromUrl failed with FileNotFoundException. Url = '{0}'.", url);
			}
			catch (DirectoryNotFoundException)
			{
				cachedListItem = null;
				ULS.SendTraceTag(6369505u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreateListItemFromUrl failed with DirectoryNotFoundException. Url = '{0}'.", url);
			}
			catch (ArgumentException)
			{
				cachedListItem = null;
				ULS.SendTraceTag(6369506u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreateListItemFromUrl failed with ArgumentException. Url = '{0}'.", url);
			}
			catch (SPException ex5)
			{
				SPException ex6 = ex5;
				cachedListItem = null;
				ULS.SendTraceTag(6369507u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreateListItemFromUrl failed with SPException. Url = '{0}'. Exception : '{1}'", url, ((object)ex6).ToString());
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			this[url] = cachedListItem;
		}
		return cachedListItem;
	}

	public ICachedPage GetPageForCurrentItem()
	{
		ICachedPage cachedPage = TryGetObject<ICachedPage>(CommonUtilities.CurrentUri.PathAndQuery, CacheManagerUtils.SPContext.Web);
		if (cachedPage == null && ConsoleUtilities.ContextualListItem != null)
		{
			PublishingPage publishingPage = PublishingPage.TryGetPublishingPage(ConsoleUtilities.ContextualListItem);
			if (publishingPage != null)
			{
				cachedPage = CreateObject(publishingPage);
			}
		}
		return cachedPage;
	}

	private void AddAreaToCache(ICachedArea cachedArea)
	{
		this[cachedArea.Url] = cachedArea;
		this[cachedArea.ID] = cachedArea;
		areaIdCache[cachedArea.WebId] = cachedArea.ID;
	}

	public ICachedArea CreateWebFromWebId(Guid webId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		string text = null;
		if (areaIdCache.ContainsKey(webId))
		{
			text = areaIdCache[webId];
		}
		if (text != null)
		{
			return CreateWebFromUrl(text);
		}
		SPMonitoredScope val = new SPMonitoredScope("CachedObjectFactoryByRequest: Caching Web with id: " + webId, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			SPWeb web = OpenWebFromSuperUserSite(webId);
			return CreateObject(PublishingWeb.GetPublishingWeb(web));
		}
		catch (SPException)
		{
			ULS.SendTraceTag(6369536u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreateWebFromWebId : Unable to retrieve area: '{0}'", webId.ToString());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return null;
	}

	public ICachedList CreateListFromId(string id)
	{
		ICachedList cachedList = this[id] as ICachedList;
		if (cachedList == null)
		{
			try
			{
				string[] array = id.Split(new string[1] { "|" }, StringSplitOptions.None);
				if (array.Length != 2)
				{
					ULS.SendTraceTag(6369537u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Cannot create ICachedList object. List ID improperly formatted \"{0}\".", id);
					return null;
				}
				string text = array[0];
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(6369538u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Cannot create ICachedList object. List ID improperly formatted \"{0}\".", id);
					return null;
				}
				Guid listIdGuid;
				try
				{
					listIdGuid = new Guid(array[1]);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(6369539u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Cannot create ICachedList object. List ID improperly formatted \"{0}\". Attempt to convert section part to Guid threw a FormatException.", id);
					return null;
				}
				catch (OverflowException)
				{
					ULS.SendTraceTag(6369540u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Cannot create ICachedList object. List ID improperly formatted \"{0}\". Attempt to convert section part to Guid threw an OverflowException.", id);
					return null;
				}
				ICachedArea cachedArea = CreateWebFromUrl(text);
				if (cachedArea != null)
				{
					cachedList = cachedArea.GetChildListByGuid(listIdGuid);
				}
			}
			catch (SPException)
			{
				cachedList = null;
			}
			this[id] = cachedList;
		}
		return cachedList;
	}

	public ICachedList CreateListFromId(SPList list)
	{
		ICachedList cachedList = this[list.ID.ToString()] as ICachedList;
		if (cachedList == null)
		{
			cachedList = new CachedListByRequest(this, list);
			this[list.ID.ToString()] = cachedList;
		}
		return cachedList;
	}

	public SPWeb OpenWebFromSuperUserSite(Guid webId)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (!elevatedWebCache.ContainsKey(GetWebKey(webId)))
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					SPWeb val2 = ElevatedSite.OpenWeb(webId);
					elevatedWebCache[GetWebKey(webId)] = val2;
					elevatedWebCache[GetWebUrlKey(val2.ServerRelativeUrl)] = val2;
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		return elevatedWebCache[GetWebKey(webId)];
	}

	private string GetWebKey(Guid webId)
	{
		return webId.ToString() + cacheManager.SiteId.ToString();
	}

	private static string GetWebUrlKey(string url)
	{
		return "URL:" + CachedObjectFactoryUtils.NormalizeUrl(url);
	}

	private static bool IsWebUrlKey(string key)
	{
		return key.StartsWith("URL:", StringComparison.Ordinal);
	}

	public SPWeb OpenWebFromSuperUserSite(string webUrl)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		if (!elevatedWebCache.ContainsKey(GetWebUrlKey(webUrl)))
		{
			bool cacheWeb = true;
			SPWeb retVal = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				if (string.Compare(webUrl, ElevatedSite.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) == 0)
				{
					retVal = ElevatedSite.RootWeb;
				}
				else
				{
					retVal = ElevatedSite.OpenWeb(webUrl, false);
					if (elevatedWebCache.ContainsKey(GetWebKey(retVal.ID)))
					{
						retVal.Close();
						retVal = elevatedWebCache[GetWebKey(retVal.ID)];
						cacheWeb = false;
					}
				}
				if (cacheWeb)
				{
					elevatedWebCache[GetWebKey(retVal.ID)] = retVal;
					elevatedWebCache[GetWebUrlKey(webUrl)] = retVal;
					elevatedWebCache[GetWebUrlKey(retVal.ServerRelativeUrl)] = retVal;
				}
			});
			return retVal;
		}
		return elevatedWebCache[GetWebUrlKey(webUrl)];
	}

	public void FlushCache(bool logFlush)
	{
	}

	public ICachedObject CreateObjectFromID(string id, NodeTypes type, SPWeb contextWeb)
	{
		ICachedObject cachedObject = this[id] as ICachedObject;
		if (cachedObject == null)
		{
			switch (type)
			{
			case NodeTypes.Area:
				cachedObject = CreateWebFromUrl(id);
				break;
			case NodeTypes.Page:
				cachedObject = CreatePageFromUrl(id, contextWeb);
				break;
			case NodeTypes.ListItem:
				cachedObject = CreateListItemFromUrl(id, contextWeb);
				break;
			}
			this[id] = cachedObject;
		}
		return cachedObject;
	}

	public ICachedObjectWrapper TryCreateListItemWrapperFromUrl(string url)
	{
		url = CachedObjectFactoryUtils.NormalizeUrl(url);
		return this[url] as ICachedObjectWrapper;
	}

	public ICachedObjectWrapper CreateObject(ICachedListItem cachedListItem)
	{
		ICachedObjectWrapper cachedObjectWrapper = this[GetCachedItemKey(cachedListItem)] as ICachedObjectWrapper;
		if (cachedObjectWrapper == null)
		{
			cachedObjectWrapper = new CachedObjectWrapperByRequest(cachedListItem, null);
			this[GetCachedItemKey(cachedListItem)] = cachedObjectWrapper;
		}
		return cachedObjectWrapper;
	}

	private static string GetCachedItemKey(ICachedListItem item)
	{
		return "CachedItem:" + item.UniqueId;
	}

	public ICachedPage CreatePageFromUrl(string url, SPWeb contextWeb, Guid webIdHint = default(Guid))
	{
		//IL_0163: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		url = CachedObjectFactoryUtils.NormalizeUrl(url);
		ICachedPage cachedPage = this[url] as ICachedPage;
		if (cachedPage == null)
		{
			if (cachedObjects.ContainsKey(NormalizeCacheKey(url)))
			{
				ULS.SendTraceTag(6369541u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrl : key '{0}' exists but it is null'.", url);
				return null;
			}
			SPMonitoredScope val = new SPMonitoredScope("CachedObjectFactoryByRequest: Caching Page at: " + url, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				object objectFromContextWeb = GetObjectFromContextWeb(url, contextWeb);
				SPListItem val2 = (SPListItem)((objectFromContextWeb is SPListItem) ? objectFromContextWeb : null);
				SPFile val3 = (SPFile)((objectFromContextWeb is SPFile) ? objectFromContextWeb : null);
				if (val2 != null)
				{
					PublishingPage page = new PublishingPage(val2);
					ULS.SendTraceTag(6369542u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreatePageFromUrl : PublishingPage for url '{0}' obtained. Item Level = '{1}'", url, val2.Level);
					cachedPage = CreateObject(page);
				}
				else if (val3 != null)
				{
					ULS.SendTraceTag(6369543u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrl : This -'{0}'- isn't a list item or a web, so we can't cache it. Putting null value in cache.", url);
					cachedPage = null;
				}
			}
			catch (FileNotFoundException)
			{
				cachedPage = null;
				ULS.SendTraceTag(6369544u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrl failed with FileNotFoundException. Url = '{0}'.", url);
			}
			catch (ArgumentException)
			{
				cachedPage = null;
				ULS.SendTraceTag(6369545u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrl failed with ArgumentException. Url = '{0}'.", url);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				cachedPage = null;
				ULS.SendTraceTag(6369546u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrl failed with SPException. Url = '{0}'. Exception : '{1}'", url, ((object)ex4).ToString());
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			this[url] = cachedPage;
		}
		return cachedPage;
	}

	internal SPWeb CreateWebFromUrl(SPSite site, string url)
	{
		//IL_00c0: Expected O, but got Unknown
		SPWeb value = null;
		if (!webCache.TryGetValue(GetWebUrlKey(url), out value))
		{
			try
			{
				value = CachedObjectFactoryUtils.IgnoreUnauthorizedAccessException(() => site.OpenWeb(url, false));
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendTraceTag(7866250u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "ArgumentNullException: Unable to retrieve web for: {0}", ex.Message);
			}
			catch (ArgumentException ex2)
			{
				ULS.SendTraceTag(7866251u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "ArgumentException: Unable to retrieve web for url: {0}, {1}", url, ex2.Message);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(7866252u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "SPException: Unable to retrieve web for url: {0}, {1}", url, ((Exception)(object)ex4).Message);
			}
			if (value != null)
			{
				string serverRelativeUrl = value.ServerRelativeUrl;
				bool flag = false;
				webCache[GetWebUrlKey(serverRelativeUrl)] = value;
				for (int num = 0; num < orderedWebListByUrlLength.Count; num = checked(num + 1))
				{
					if (serverRelativeUrl.Length > orderedWebListByUrlLength[num].ServerRelativeUrl.Length)
					{
						orderedWebListByUrlLength.Insert(num, value);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					orderedWebListByUrlLength.Add(value);
				}
			}
		}
		return value;
	}

	private SPWeb GetWebsMatchingUrl(string url, SPWeb contextWeb)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return null;
		}
		if (orderedWebListByUrlLength.Count == 0)
		{
			orderedWebListByUrlLength.Add(contextWeb);
			return contextWeb;
		}
		for (int i = 0; i < orderedWebListByUrlLength.Count; i = checked(i + 1))
		{
			if (url.StartsWith(orderedWebListByUrlLength[i].ServerRelativeUrl, StringComparison.InvariantCultureIgnoreCase))
			{
				return orderedWebListByUrlLength[i];
			}
		}
		return null;
	}

	private static object GetObjectFromWeb(string url, SPWeb web)
	{
		//IL_0105: Expected O, but got Unknown
		object result = null;
		try
		{
			if (((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)1) || ((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)131072))
			{
				result = CachedObjectFactoryUtils.IgnoreUnauthorizedAccessException(() => web.GetObject(url));
			}
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(7866254u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "ArgumentNullException: Unable to retrieve object from web for: {0}", ex.Message);
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceTag(7866255u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "ArgumentException: Unable to retrieve object from web for: {0}, {1}", url, ex2.Message);
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(7866256u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "FileNotFoundException: Unable to retrieve object from web for: {0}, {1}", url, ex3.Message);
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			ULS.SendTraceTag(7866257u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "SPException: Unable to retrieve object from web for: {0}, {1}", url, ((Exception)(object)ex5).Message);
		}
		catch (UnauthorizedAccessException ex6)
		{
			ULS.SendTraceTag(7866258u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "UnauthorizedAccessException: User does not have access to item: {0}, {1}", url, ex6.Message);
		}
		return result;
	}

	internal object GetObjectFromContextWeb(string url, SPWeb contextWeb)
	{
		object obj = null;
		SPWeb websMatchingUrl = GetWebsMatchingUrl(url, contextWeb);
		if (websMatchingUrl != null)
		{
			obj = GetObjectFromWeb(url, websMatchingUrl);
			if (obj != null)
			{
				return obj;
			}
		}
		if (obj == null)
		{
			websMatchingUrl = CreateWebFromUrl(contextWeb.Site, url);
			if (websMatchingUrl != null)
			{
				obj = GetObjectFromWeb(url, websMatchingUrl);
			}
			else
			{
				ULS.SendTraceTag(7866259u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Unable to retrieve web for url: {0}", url);
			}
		}
		return obj;
	}

	public ICachedPage CreateObject(PublishingPage page)
	{
		ICachedPage cachedPage = this[CachedListItemUtils.GetItemId(page)] as ICachedPage;
		if (cachedPage == null)
		{
			cachedPage = new CachedPageByRequest(this, page);
			this[CachedListItemUtils.GetItemId(page)] = cachedPage;
		}
		return cachedPage;
	}

	public ICachedWorkflowTask CreatedCachedWorkflowTask(SPWorkflowTask task)
	{
		ICachedWorkflowTask cachedWorkflowTask = this[GetTaskKey(task)] as ICachedWorkflowTask;
		if (cachedWorkflowTask == null)
		{
			cachedWorkflowTask = new CachedWorkflowTaskByRequest(this, task);
			this[GetTaskKey(task)] = cachedWorkflowTask;
		}
		return cachedWorkflowTask;
	}

	private static string GetTaskKey(SPWorkflowTask task)
	{
		return "Task:" + ((SPListItem)task).UniqueId;
	}

	public void Dispose()
	{
		DisposeWebCache(elevatedWebCache);
		elevatedWebCache = null;
		orderedWebListByUrlLength = null;
		DisposeWebCache(webCache);
		webCache = null;
		if (cachedObjects != null)
		{
			foreach (ICacheAble value in cachedObjects.Values)
			{
				if (value is IDisposable)
				{
					(value as IDisposable).Dispose();
				}
			}
			cachedObjects = null;
		}
		if (elevatedSite != null)
		{
			elevatedSite.Close();
			elevatedSite.Dispose();
			elevatedSite = null;
		}
	}

	private static void DisposeWebCache(IDictionary<string, SPWeb> cacheDictionary)
	{
		if (cacheDictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<string, SPWeb> item in cacheDictionary)
		{
			if (!IsWebUrlKey(item.Key) && !item.Value.IsRootWeb)
			{
				item.Value.Close();
				item.Value.Dispose();
			}
		}
	}

	private bool ContainsKey(string key)
	{
		key = NormalizeCacheKey(key);
		return cachedObjects.ContainsKey(key);
	}

	private static string NormalizeCacheKey(string key)
	{
		if (key != null)
		{
			return key.ToUpperInvariant();
		}
		return key;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing;

internal class CachedObjectFactory : ICachedObjectFactory
{
	private Guid siteID;

	private string rootWebUrl;

	private static readonly Guid ResourcePathKillSwitch = new Guid("A1F2E630-FD1A-41B8-ABBA-A7829565D28B");

	private static int factoryIdSeed;

	private static LinkedList<CachedArea> changeList;

	private static Semaphore changeListSemaphore = new Semaphore(0, 100000);

	private static Thread cacheResyncThread;

	private int factoryId;

	private CacheManager cacheManager;

	private Guid rootAreaId = Guid.Empty;

	internal static bool AsyncCacheRefreshEnabled => cacheResyncThread != null;

	internal int FlushCount => objectCache.FlushCount;

	public int FactoryId => factoryId;

	public ICacheManager CacheManager => cacheManager;

	private WssObjectCache objectCache { get; set; }

	internal long ObjectCacheSize
	{
		get
		{
			long result = 0L;
			if (objectCache.EstimatedCacheSize > 0)
			{
				result = objectCache.EstimatedCacheSize;
			}
			return result;
		}
	}

	public ICachedArea RootArea
	{
		get
		{
			ICachedArea cachedArea = null;
			cachedArea = CreateWebFromUrlNoUpperCase(rootWebUrl);
			if (cachedArea != null)
			{
				rootAreaId = cachedArea.WebId;
			}
			return cachedArea;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "CB76235B-8279-4F89-9BC9-ABE63C054C53" })]
	public ICachedArea TryGetRootArea => TryGetObject<CachedArea>(rootWebUrl);

	public SPSite SuperReaderSite
	{
		get
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected O, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected O, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			SPSite val = null;
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				val = SuperSites.GetSuperSite(current, siteID, "SuperReaderSite");
			}
			if (val == null)
			{
				SPSite currentSite = CacheManagerUtils.CurrentSite;
				using (SPSecurity.CreateAppPrincipalSuppressionScope())
				{
					try
					{
						val = ((currentSite == null) ? new SPSite(siteID, cacheManager.SuperReaderToken) : ((!(currentSite.ID == siteID)) ? new SPSite(siteID, currentSite.Zone, cacheManager.SuperReaderToken) : new SPSite(currentSite.Url, cacheManager.SuperReaderToken)));
					}
					catch (InvalidOperationException ex)
					{
						ULS.SendTraceTag(8172252u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Fetching site with SuperReaderToken failed. Likely to be an issue with SuperReaderToken: {0}", ex.Message);
						using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CacheObjectFactoryManager-SuperReaderSite", TaggingUtilities.ReserveTag(8172253u), TaggingUtilities.ReserveTag(8172254u), TaggingUtilities.ReserveTag(8172255u), (SPLogType)0))
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8172256u), ex);
						}
						if (!SPKillSwitch.IsActivated(Microsoft.SharePoint.Publishing.CacheManager.GlobalLogSuperUserTokenKillSwitch, "10/21/2015", "LogSuperReaderToken"))
						{
							Microsoft.SharePoint.Publishing.CacheManager.DontCallLogTokenClaims(cacheManager.SuperReaderToken);
						}
						throw;
					}
				}
				if (current != null)
				{
					SuperSites.PutSuperSite(current, val, "SuperReaderSite");
				}
			}
			return val;
		}
	}

	public SPSite ElevatedSite
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public SPSite SuperUserSite
	{
		get
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected O, but got Unknown
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Expected O, but got Unknown
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected O, but got Unknown
			SPSite val = null;
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				val = SuperSites.GetSuperSite(current, siteID, "SuperUserSite");
			}
			if (val == null)
			{
				SPSite currentSite = CacheManagerUtils.CurrentSite;
				using (SPSecurity.CreateAppPrincipalSuppressionScope())
				{
					val = ((currentSite == null) ? new SPSite(siteID, cacheManager.AdminToken) : ((!(currentSite.ID == siteID)) ? new SPSite(siteID, currentSite.Zone, cacheManager.AdminToken) : new SPSite(currentSite.Url, cacheManager.AdminToken)));
				}
				if (current != null)
				{
					SuperSites.PutSuperSite(current, val, "SuperUserSite");
				}
			}
			return val;
		}
	}

	internal static Hashtable SuperReaderSiteWebHashtableForRequest
	{
		get
		{
			Hashtable hashtable;
			if (HttpContext.Current == null)
			{
				hashtable = new Hashtable();
			}
			else
			{
				hashtable = HttpContext.Current.Items["SRWebHashTable"] as Hashtable;
				if (hashtable == null)
				{
					hashtable = new Hashtable();
					HttpContext.Current.Items["SRWebHashTable"] = hashtable;
				}
			}
			return hashtable;
		}
	}

	internal static Hashtable SuperUserSiteWebHashtableForRequest
	{
		get
		{
			Hashtable hashtable;
			if (HttpContext.Current == null)
			{
				hashtable = new Hashtable();
			}
			else
			{
				hashtable = HttpContext.Current.Items["SUWebHashTable"] as Hashtable;
				if (hashtable == null)
				{
					hashtable = new Hashtable();
					HttpContext.Current.Items["SUWebHashTable"] = hashtable;
				}
			}
			return hashtable;
		}
	}

	public CachedObjectFactory(CacheManager manager, string rootWebUrl)
	{
		siteID = manager.SiteId;
		factoryId = checked(factoryIdSeed++);
		objectCache = new WssObjectCache(manager, factoryId);
		objectCache.AlwaysUCaseStrings = true;
		this.rootWebUrl = rootWebUrl;
		cacheManager = manager;
	}

	internal static void EnsureCacheResyncThread()
	{
		if (cacheResyncThread != null)
		{
			return;
		}
		lock (changeListSemaphore)
		{
			if (cacheResyncThread == null)
			{
				changeList = new LinkedList<CachedArea>();
				cacheResyncThread = new Thread(ResyncCache);
				cacheResyncThread.CurrentCulture = Thread.CurrentThread.CurrentCulture;
				cacheResyncThread.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
				cacheResyncThread.Start();
			}
		}
	}

	private static void ResyncCache()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		SPSafeThread.Execute((CodeToRun)delegate
		{
			ResyncCacheImpl();
		});
	}

	private static void ResyncCacheImpl()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		while (true)
		{
			bool flag = changeListSemaphore.WaitOne(5000, exitContext: false);
			ULS.CorrelationStart();
			SPTaskUsageMonitoredScope val = new SPTaskUsageMonitoredScope((SPDiagnosticsState)null, "CachedObjectFactory ResyncCache Scope");
			try
			{
				if (flag)
				{
					try
					{
						ReSyncChangedCache();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6369627u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "ResyncCache : Exception during resync in background thread \"{0}\".", ex.ToString());
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			ULS.CorrelationEnd();
		}
	}

	private static void ReSyncChangedCache()
	{
		CachedArea cachedArea = null;
		Thread.Sleep(1000);
		cachedArea = null;
		lock (changeList)
		{
			if (changeList.Count > 0)
			{
				LinkedListNode<CachedArea> last = changeList.Last;
				if (last != null)
				{
					cachedArea = last.Value;
					changeList.RemoveLast();
				}
			}
		}
		if (cachedArea == null)
		{
			return;
		}
		try
		{
			List<ICachedObjectWrapper> newObjects;
			ICachedArea cachedArea2 = cachedArea.CreateRefreshedVersion(out newObjects);
			if (cachedArea2 != null && cachedArea2.ObjectFactory is CachedObjectFactory cachedObjectFactory)
			{
				cachedObjectFactory.objectCache.UpdateCachedWeb(cachedArea2, newObjects, cachedArea.invalidateDependencies);
			}
		}
		catch (Exception ex)
		{
			if (ex is FileNotFoundException ex2)
			{
				ULS.SendTraceTag(6369628u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "The web we are trying to refetch was deleted.", ex2.ToString());
				if (cachedArea.ObjectFactory is CachedObjectFactory cachedObjectFactory2)
				{
					cachedObjectFactory2.objectCache.InvalidateDependencesOnWebInner(cachedArea.UniqueId);
				}
			}
			else
			{
				ULS.SendTraceTag(6369629u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Exception when trying to fetch area in background thread \"{0}\".", ex.ToString());
			}
			if (cachedArea.ObjectFactory is CachedObjectFactory cachedObjectFactory3)
			{
				cachedObjectFactory3.objectCache.InvalidateDependencesOnWebInner(cachedArea.UniqueId);
			}
		}
	}

	internal void RemoveKey(string key)
	{
		objectCache.RemoveKey(key);
	}

	internal static void EnqueueWebResync(CachedArea webToRefetch)
	{
		lock (changeList)
		{
			LinkedListNode<CachedArea> linkedListNode = changeList.Find(webToRefetch);
			if (linkedListNode != null)
			{
				changeList.Remove(linkedListNode);
				changeList.AddFirst(webToRefetch);
			}
			else
			{
				changeList.AddFirst(webToRefetch);
				changeListSemaphore.Release();
			}
		}
	}

	public void ListCacheContents(Stream stream, bool outputCacheSizeOnly)
	{
		objectCache.SerializeCacheContents(stream, outputCacheSizeOnly);
	}

	public void HandleChanges(SPChangeCollection changes)
	{
		objectCache.HandleChanges(changes);
	}

	public void AdjustEstimatedCacheSize(long change)
	{
		objectCache.AdjustEstimatedCacheSize(change);
	}

	internal Stack<DictionaryEntry> GetCacheEntriesSortedByUsage()
	{
		return objectCache.GetCacheEntriesSortedByUsage();
	}

	public IMobileCache CreateMobileCache(SPSite site)
	{
		return null;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "AB2F1522-19FB-4756-AD99-4BE610FC4868" })]
	public ICachedListItem CreateObject(SPListItem listItem, ref List<FieldMetaData> fieldInfo)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Invalid comparison between Unknown and I4
		ICachedListItem cachedListItem = null;
		ICachedListItem cachedListItem2 = null;
		CachedObjectWrapper cachedObjectWrapper = objectCache[CachedListItemUtils.GetItemId(listItem)];
		if (cachedObjectWrapper != null)
		{
			cachedListItem = cachedObjectWrapper.GetCorrectVersionForUser(listItem.Web) as ICachedListItem;
		}
		if (cachedListItem == null)
		{
			SPMonitoredScope val = new SPMonitoredScope("CachedObjectFactory: Caching ListItem at: " + listItem.Path.DecodedUrl, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				if (((SPSecurableObject)listItem).DoesUserHavePermissions((SPBasePermissions)134217728) && (int)listItem.Level == 255)
				{
					cachedListItem = CachedListItem.CreateCachedListItem(listItem, null, parentIsWeb: false, this, ref fieldInfo);
					objectCache[cachedListItem.ID] = new CachedObjectWrapper(cachedListItem, cachedListItem);
				}
				else
				{
					if (!((SPSecurableObject)listItem).DoesUserHavePermissions((SPBasePermissions)134217728))
					{
						if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "12/02/2016", "CachedObjectFactoryResourcePath"))
						{
							return CreateListItemFromUrl(CachedListItemUtils.GetItemPath(listItem), listItem.ParentList.ParentWeb);
						}
						return CreateListItemFromUrl(CachedListItemUtils.GetItemId(listItem), listItem.ParentList.ParentWeb);
					}
					SPWeb val2 = null;
					SPListItem val3 = null;
					try
					{
						if (listItem.ListItems.List.EnableMinorVersions || listItem.ListItems.List.EnableModeration)
						{
							val2 = (((int)listItem.Level != 2) ? OpenWebFromSuperUserSite(listItem.ListItems.List.Lists.Web.ID) : OpenWebFromSuperReaderSite(listItem.ListItems.List.Lists.Web.ID));
							try
							{
								val3 = val2.Lists[listItem.ParentList.ID].GetItemById(((SPItem)listItem).ID);
							}
							catch (ArgumentException)
							{
							}
						}
						cachedListItem = CachedListItem.CreateCachedListItem(listItem, val3, parentIsWeb: false, this, ref fieldInfo);
						if (val3 != null)
						{
							cachedListItem2 = CachedListItem.CreateCachedListItem(val3, listItem, parentIsWeb: false, this, ref fieldInfo);
						}
					}
					finally
					{
						if (val2 != null)
						{
							CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val2);
							CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val2.Site);
						}
					}
					CachedObjectWrapper cachedObjectWrapper2 = null;
					cachedObjectWrapper2 = ((cachedListItem2 == null) ? new CachedObjectWrapper(cachedListItem, cachedListItem) : ((!cachedListItem.IsMajorVersion) ? new CachedObjectWrapper(cachedListItem, cachedListItem2) : new CachedObjectWrapper(cachedListItem2, cachedListItem)));
					objectCache[cachedListItem.ID] = cachedObjectWrapper2;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return cachedListItem;
	}

	public ICachedPage CreateObject(PublishingPage page)
	{
		if (page == null)
		{
			return null;
		}
		List<FieldMetaData> fieldInfo = null;
		return CreateObject(page.ListItem, ref fieldInfo) as ICachedPage;
	}

	public ICachedPage CreateObject(PublishingPage adminPage, PublishingPage readerPage, ref List<FieldMetaData> fieldInfo)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (adminPage == null)
		{
			return null;
		}
		ICachedPage cachedPage = null;
		CachedObjectWrapper cachedObjectWrapper = objectCache[CachedPage.GetPageId(adminPage)];
		if (cachedObjectWrapper != null)
		{
			cachedPage = cachedObjectWrapper.GetCorrectVersionForUser(adminPage.ListItem.Web) as ICachedPage;
		}
		if (cachedPage == null)
		{
			SPListItem altItem = null;
			if (readerPage != null)
			{
				altItem = readerPage.ListItem;
			}
			cachedPage = CachedPage.CreateCachedPage(adminPage, this, ref fieldInfo, altItem);
			if ((int)adminPage.ListItem.Level != 255)
			{
				ICachedPage altItem2 = null;
				if (readerPage != null && adminPage.ListItem.Level != readerPage.ListItem.Level)
				{
					altItem2 = CachedPage.CreateCachedPage(readerPage, this, ref fieldInfo);
				}
				objectCache[cachedPage.ID] = new CachedObjectWrapper(cachedPage, altItem2);
			}
			else
			{
				objectCache[cachedPage.ID] = new CachedObjectWrapper(cachedPage, cachedPage);
			}
		}
		return cachedPage;
	}

	public CachedObjectWrapper CreateWrappedObject(SPListItem superUserVersion, SPListItem superReaderVersion, ref List<FieldMetaData> fieldInfo)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (superUserVersion == null && superReaderVersion == null)
		{
			return null;
		}
		if (superUserVersion == null || superReaderVersion == null)
		{
			string text = null;
			if (superUserVersion == null)
			{
				CreateObject(superReaderVersion, ref fieldInfo);
				text = CachedListItemUtils.GetItemId(superReaderVersion);
			}
			else
			{
				CreateObject(superUserVersion, ref fieldInfo);
				text = CachedListItemUtils.GetItemId(superUserVersion);
			}
			return objectCache[text];
		}
		CachedObjectWrapper cachedObjectWrapper = null;
		string text2 = null;
		if (superUserVersion != null)
		{
			text2 = CachedListItemUtils.GetItemId(superUserVersion);
			if (superReaderVersion != null)
			{
				if (text2 != CachedListItemUtils.GetItemId(superReaderVersion))
				{
					throw new InvalidOperationException();
				}
				if (superUserVersion.ModerationInformation != null && superReaderVersion.ModerationInformation != null && superUserVersion.ModerationInformation.Status == superReaderVersion.ModerationInformation.Status)
				{
					superReaderVersion = null;
				}
			}
		}
		else
		{
			text2 = CachedListItemUtils.GetItemId(superReaderVersion);
		}
		cachedObjectWrapper = objectCache[text2];
		if (cachedObjectWrapper == null)
		{
			ICachedListItem altItem = null;
			ICachedListItem item = null;
			if (superUserVersion != null)
			{
				item = CachedListItem.CreateCachedListItem(superUserVersion, superReaderVersion, parentIsWeb: false, this, ref fieldInfo);
			}
			if (superReaderVersion != null)
			{
				altItem = CachedListItem.CreateCachedListItem(superReaderVersion, superUserVersion, parentIsWeb: false, this, ref fieldInfo);
			}
			cachedObjectWrapper = new CachedObjectWrapper(item, altItem);
			objectCache[cachedObjectWrapper.ID] = cachedObjectWrapper;
		}
		return cachedObjectWrapper;
	}

	public ICachedPageLayout CreateObject(PageLayout pageLayout)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		if (pageLayout == null)
		{
			return null;
		}
		CachedPageLayout cachedPageLayout = null;
		CachedPageLayout cachedPageLayout2 = null;
		CachedObjectWrapper cachedObjectWrapper = objectCache[CachedPageLayoutUtils.GetPageLayoutId(pageLayout)];
		if (cachedObjectWrapper != null)
		{
			cachedPageLayout = cachedObjectWrapper.GetCorrectVersionForUser(pageLayout.ListItem.Web) as CachedPageLayout;
		}
		if (cachedPageLayout == null)
		{
			SPListItem listItem = pageLayout.ListItem;
			if ((int)listItem.Level == 255)
			{
				cachedPageLayout = CachedPageLayout.CreateCachedPageLayout(pageLayout, this);
				objectCache[cachedPageLayout.ID] = new CachedObjectWrapper(cachedPageLayout, cachedPageLayout);
			}
			else
			{
				SPWeb val = null;
				SPListItem val2 = null;
				PageLayout pageLayout2 = null;
				try
				{
					if (listItem.ListItems.List.EnableMinorVersions || listItem.ListItems.List.EnableModeration)
					{
						val = (((int)listItem.Level != 2) ? OpenWebFromSuperUserSite(listItem.ListItems.List.Lists.Web.ID) : OpenWebFromSuperReaderSite(listItem.ListItems.List.Lists.Web.ID));
						try
						{
							val2 = val.Lists[listItem.ParentList.ID].GetItemById(((SPItem)listItem).ID);
						}
						catch (ArgumentException)
						{
						}
						if (val2 != null)
						{
							pageLayout2 = new PageLayout(val2);
						}
					}
					cachedPageLayout = CachedPageLayout.CreateCachedPageLayout(pageLayout, val2, this);
					if (pageLayout2 != null)
					{
						cachedPageLayout2 = CachedPageLayout.CreateCachedPageLayout(pageLayout2, pageLayout.ListItem, this);
					}
				}
				finally
				{
					if (val != null)
					{
						CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val);
						CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val.Site);
					}
				}
				CachedObjectWrapper cachedObjectWrapper2 = null;
				cachedObjectWrapper2 = ((cachedPageLayout2 == null) ? new CachedObjectWrapper(cachedPageLayout, cachedPageLayout) : ((!cachedPageLayout.IsMajorVersion) ? new CachedObjectWrapper(cachedPageLayout, cachedPageLayout2) : new CachedObjectWrapper(cachedPageLayout2, cachedPageLayout)));
				objectCache[cachedPageLayout.ID] = cachedObjectWrapper2;
			}
		}
		return cachedPageLayout;
	}

	public ICachedArea CreateObject(PublishingWeb area)
	{
		return CreateObject(area, null);
	}

	public ICachedArea CreateObject(PublishingWeb area, string parentUrl)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		if (area == null)
		{
			return null;
		}
		ICachedArea cachedArea = null;
		CachedObjectWrapper cachedObjectWrapper = objectCache[CachedAreaUtils.GetAreaId(area.Web)];
		if (cachedObjectWrapper != null)
		{
			cachedArea = cachedObjectWrapper.AnyVersion as CachedArea;
		}
		if (cachedArea == null)
		{
			SPMonitoredScope val = new SPMonitoredScope("CachedObjectFactory: Caching Web at: " + area.Url, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				cachedArea = CachedArea.CreateCachedArea(area, this, parentUrl);
				objectCache[cachedArea.ID] = new CachedObjectWrapper(cachedArea);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return cachedArea;
	}

	[PoundPercentUnsafe(Message = "Use TryGetObject(SPResourcePath) instead", ID = "CB76235B-8279-4F89-9BC9-ABE63C054C53")]
	public T TryGetObject<T>(string url) where T : class, ICachedObject
	{
		return TryGetObjectCore<T>(CachedObjectFactoryUtils.NormalizeUrl(url));
	}

	public T TryGetObject<T>(SPResourcePath path) where T : class, ICachedObject
	{
		return TryGetObjectCore<T>((path != (SPResourcePath)null) ? path.DecodedUrl : null);
	}

	private T TryGetObjectCore<T>(string normalizedUrl) where T : class, ICachedObject
	{
		CachedObjectWrapper cachedObjectWrapper = TryGetObjectCore(normalizedUrl);
		if (cachedObjectWrapper != null)
		{
			return cachedObjectWrapper.AnyVersion as T;
		}
		return null;
	}

	public T TryGetObject<T>(Guid id) where T : class, ICachedObject
	{
		throw new NotImplementedException();
	}

	public ICachedObjectWrapper CreateObject(ICachedListItem cachedListItem)
	{
		throw new NotImplementedException();
	}

	public ICachedListItem CreateObject(SPListItem listItem)
	{
		throw new NotImplementedException();
	}

	[PoundPercentUnsafe(Message = "Use TryGetObject(SPResourcePath, SPWeb) instead", ID = "B3FF57B7-C627-4996-AE3C-6C53F08DA76D")]
	public T TryGetObject<T>(string url, SPWeb contextWeb) where T : class, ICachedObject
	{
		return TryGetObjectCore<T>(CachedObjectFactoryUtils.NormalizeUrl(url), contextWeb);
	}

	public T TryGetObject<T>(SPResourcePath path, SPWeb contextWeb) where T : class, ICachedObject
	{
		return TryGetObjectCore<T>((path != (SPResourcePath)null) ? path.DecodedUrl : null, contextWeb);
	}

	private T TryGetObjectCore<T>(string normalizedUrl, SPWeb contextWeb) where T : class, ICachedObject
	{
		CachedObjectWrapper cachedObjectWrapper = TryGetObjectCore(normalizedUrl);
		if (cachedObjectWrapper != null)
		{
			return cachedObjectWrapper.GetCorrectVersionForUser(contextWeb) as T;
		}
		return null;
	}

	public ICachedArea CreateWebFromUrl(string url, Guid webIdHint = default(Guid))
	{
		return CreateWebFromUrlNoUpperCase(url.ToUpperInvariant(), webIdHint, url);
	}

	public CachedArea CreateWebFromUrlNoUpperCase(string url, Guid webIdHint = default(Guid), string urlCaseHint = null)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		CachedArea cachedArea = null;
		CachedObjectWrapper valueDontUpperCase = objectCache.GetValueDontUpperCase(url);
		if (valueDontUpperCase != null)
		{
			cachedArea = valueDontUpperCase.AnyVersion as CachedArea;
		}
		if (cachedArea == null)
		{
			SPMonitoredScope val = new SPMonitoredScope("CachedObjectFactory: Caching Web at: " + url, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				SPWeb val2 = null;
				try
				{
					val2 = ((!(webIdHint != Guid.Empty)) ? OpenWebFromSuperUserSite((urlCaseHint != null) ? urlCaseHint : url) : OpenWebFromSuperUserSite(webIdHint));
					cachedArea = CachedArea.CreateCachedArea(PublishingWeb.GetPublishingWeb(val2), this, null);
					objectCache[cachedArea.ID] = new CachedObjectWrapper(cachedArea);
				}
				finally
				{
					if (val2 != null)
					{
						CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val2);
						CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val2.Site);
					}
				}
			}
			catch (SPException)
			{
				cachedArea = null;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return cachedArea;
	}

	public ICachedArea CreateWebFromWebId(Guid webId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		string text = objectCache.TryGetAreaIdFromWebId(webId);
		if (text != null)
		{
			return CreateWebFromUrlNoUpperCase(text);
		}
		ICachedArea cachedArea = null;
		SPMonitoredScope val = new SPMonitoredScope("CachedObjectFactory: Caching Web with id: " + webId, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			SPWeb val2 = null;
			try
			{
				val2 = OpenWebFromSuperUserSite(webId);
				cachedArea = CachedArea.CreateCachedArea(PublishingWeb.GetPublishingWeb(val2), this, null);
				objectCache[cachedArea.ID] = new CachedObjectWrapper(cachedArea);
			}
			finally
			{
				if (val2 != null)
				{
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val2);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val2.Site);
				}
			}
		}
		catch (SPException)
		{
			cachedArea = null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return cachedArea;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "B3FF57B7-C627-4996-AE3C-6C53F08DA76D" })]
	public ICachedPage GetPageForCurrentItem()
	{
		ICachedPage cachedPage = TryGetObject<ICachedPage>(CommonUtilities.CurrentUri.PathAndQuery, CacheManagerUtils.SPContext.Web);
		if (cachedPage == null && ConsoleUtilities.ContextualListItem != null)
		{
			cachedPage = CreateObject(PublishingPage.TryGetPublishingPage(ConsoleUtilities.ContextualListItem));
		}
		return cachedPage;
	}

	[PoundPercentUnsafe(Message = "Use TryCreateListItemWrapperFromUrl(SPResourcePath) instead", ID = "4C0A1FE0-1890-4C1E-9E6C-0D2EFDEBB526")]
	public ICachedObjectWrapper TryCreateListItemWrapperFromUrl(string url)
	{
		url = CachedObjectFactoryUtils.NormalizeUrl(url);
		return TryGetObjectCore(url);
	}

	public ICachedObjectWrapper TryCreateListItemWrapperFromUrl(SPResourcePath path)
	{
		return TryGetObjectCore((path != (SPResourcePath)null) ? path.DecodedUrl : null);
	}

	private CachedObjectWrapper TryGetObjectCore(string normalizedUrl)
	{
		if (normalizedUrl == null)
		{
			return null;
		}
		return objectCache[normalizedUrl];
	}

	public ICachedPage CreatePageFromUrl(string url, SPWeb contextWeb, Guid webIdHint = default(Guid))
	{
		return CreatePageFromUrlNoUpperCase(url.ToUpperInvariant(), contextWeb, webIdHint);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "71818ac8-7627-49ab-acc1-2bc7b0e02f0f" })]
	private ICachedPage CreatePageFromUrlNoUpperCase(string url, SPWeb contextWeb, Guid webIdHint = default(Guid))
	{
		//IL_02e8: Expected O, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Invalid comparison between Unknown and I4
		url = CachedObjectFactoryUtils.NormalizeUrl(url);
		CachedObjectWrapper valueDontUpperCase = objectCache.GetValueDontUpperCase(url);
		ICachedPage cachedPage = null;
		if (valueDontUpperCase != null)
		{
			cachedPage = valueDontUpperCase.GetCorrectVersionForUser(contextWeb) as ICachedPage;
		}
		if (cachedPage == null)
		{
			if (objectCache.ContainsKey(url))
			{
				ULS.SendTraceTag(6369630u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreatePageFromUrlNoUpperCase : key '{0}' exists but it is null'.", url);
				return null;
			}
			SPMonitoredScope val = new SPMonitoredScope("CachedObjectFactory: Caching Page at: " + url, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				List<FieldMetaData> fieldInfo = null;
				SPWeb val2 = null;
				SPWeb val3 = null;
				try
				{
					val2 = ((!(webIdHint != Guid.Empty)) ? OpenWebFromSuperUserSite(url) : OpenWebFromSuperUserSite(webIdHint));
					object obj = val2.GetObject(url);
					SPListItem val4 = (SPListItem)((obj is SPListItem) ? obj : null);
					SPFile val5 = (SPFile)((obj is SPFile) ? obj : null);
					if (val4 != null)
					{
						ULS.SendTraceTag(6369631u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreatePageFromUrlNoUpperCase : SPListItem for url '{0}' obtained.", url);
						PublishingPage publishingPage = new PublishingPage(val4);
						if (publishingPage != null)
						{
							ULS.SendTraceTag(6369632u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreatePageFromUrlNoUpperCase : PublishingPage for url '{0}' obtained. Item Level = '{1}'", url, val4.Level);
							SPListItem val6 = null;
							if ((int)val4.Level != 1)
							{
								val3 = OpenWebFromSuperReaderSite(val4.ListItems.List.Lists.Web.ID);
								try
								{
									val6 = val3.Lists[val4.ListItems.List.ID].GetItemById(((SPItem)val4).ID);
								}
								catch (ArgumentException)
								{
									ULS.SendTraceTag(6369633u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreatePageFromUrlNoUpperCase : No super reader item for url '{0}'. ", url);
								}
							}
							ICachedPage item = CachedPage.CreateCachedPage(publishingPage, this, ref fieldInfo, val6);
							ICachedPage altItem = null;
							if (val6 != null)
							{
								altItem = CachedPage.CreateCachedPage(PublishingPage.GetPublishingPage(val6), this, ref fieldInfo, publishingPage.ListItem);
							}
							valueDontUpperCase = new CachedObjectWrapper(item, altItem);
							if ((int)val4.Level != 255 || val6 != null)
							{
								ULS.SendTraceTag(6369634u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreatePageFromUrlNoUpperCase : Putting item in cache at location'{0}'. ", valueDontUpperCase.ID);
								objectCache[valueDontUpperCase.ID] = valueDontUpperCase;
							}
							cachedPage = valueDontUpperCase.GetCorrectVersionForUser(contextWeb) as ICachedPage;
						}
					}
					else if (val5 != null)
					{
						ULS.SendTraceTag(6369635u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrlNoUpperCase : This -'{0}'- isn't a list item or a web, so we can't cache it. Putting null value in cache.", url);
						objectCache[url] = null;
					}
				}
				catch (FileNotFoundException)
				{
					cachedPage = null;
					ULS.SendTraceTag(6369664u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrlNoUpperCase failed with FileNotFoundException. Url = '{0}'.", url);
				}
				catch (ArgumentException)
				{
					cachedPage = null;
					ULS.SendTraceTag(6369665u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrlNoUpperCase failed with ArgumentException. Url = '{0}'.", url);
				}
				catch (SPException ex4)
				{
					SPException ex5 = ex4;
					cachedPage = null;
					ULS.SendTraceTag(6369666u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrlNoUpperCase failed with SPException. Url = '{0}'. Exception : '{1}'", url, ((object)ex5).ToString());
				}
				finally
				{
					if (cachedPage == null)
					{
						ULS.SendTraceTag(6369667u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrlNoUpperCase : Retval is null so putting null entry in cache at location '{0}'.", url);
						objectCache[url] = null;
					}
					if (val2 != null)
					{
						CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val2);
						CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val2.Site);
					}
					if (val3 != null)
					{
						CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val3);
						CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val3.Site);
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return cachedPage;
	}

	[PoundPercentUnsafe(Message = "Use GetCachedListItemFromUrl(SPResourcePath, SPWeb, out CachedObjectWrapper) instead", ID = "AB2F1522-19FB-4756-AD99-4BE610FC4868")]
	internal ICachedListItem GetCachedListItemFromUrl(string url, SPWeb contextWeb, out CachedObjectWrapper wrapper)
	{
		url = CachedObjectFactoryUtils.NormalizeUrl(url);
		return GetCachedListItemFromUrlCore(url, contextWeb, out wrapper);
	}

	internal ICachedListItem GetCachedListItemFromUrl(SPResourcePath path, SPWeb contextWeb, out CachedObjectWrapper wrapper)
	{
		return GetCachedListItemFromUrlCore((path != (SPResourcePath)null) ? path.DecodedUrl : null, contextWeb, out wrapper);
	}

	private ICachedListItem GetCachedListItemFromUrlCore(string normalizedUrl, SPWeb contextWeb, out CachedObjectWrapper wrapper)
	{
		ICachedListItem result = null;
		wrapper = TryGetObjectCore(normalizedUrl);
		if (wrapper != null)
		{
			result = wrapper.GetCorrectVersionForUser(contextWeb) as ICachedListItem;
		}
		return result;
	}

	[PoundPercentUnsafe(Message = "Use CreateListItemFromUrl(SPResourcePath, SPWeb, bool) instead", ID = "AB2F1522-19FB-4756-AD99-4BE610FC4868")]
	public ICachedListItem CreateListItemFromUrl(string url, SPWeb contextWeb, bool enableCheckedOutItem = false)
	{
		url = CachedObjectFactoryUtils.NormalizeUrl(url);
		return CreateListItemFromUrlCore(url, contextWeb, enableCheckedOutItem);
	}

	public ICachedListItem CreateListItemFromUrl(SPResourcePath path, SPWeb contextWeb, bool enableCheckedOutItem = false)
	{
		return CreateListItemFromUrlCore((path != (SPResourcePath)null) ? path.DecodedUrl : null, contextWeb, enableCheckedOutItem);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "71818ac8-7627-49ab-acc1-2bc7b0e02f0f" })]
	private ICachedListItem CreateListItemFromUrlCore(string normalizedUrl, SPWeb contextWeb, bool enableCheckedOutItem)
	{
		//IL_0552: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Invalid comparison between Unknown and I4
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		ULS.SendTraceTag(6624013u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CachedObjectFactory.CreateListItemFromUrl: Begin CreateListItemFromUrl method execution...");
		SPResourcePath val = null;
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/30/2016", "CachedObjectFactoryResourcePath"))
		{
			val = SPResourcePath.FromDecodedUrl(normalizedUrl);
		}
		CachedObjectWrapper wrapper = null;
		ICachedListItem cachedListItem = GetCachedListItemFromUrlCore(normalizedUrl, contextWeb, out wrapper);
		bool flag = enableCheckedOutItem && ((cachedListItem != null) ? CachedListItem.IsCheckedOutToCurrentUser(cachedListItem) : (SPContext.Current != null && (int)SPContext.Current.FileLevel == 255 && CachedListItem.IsCheckedOutToCurrentUser(SPContext.Current.ListItem)));
		ULS.SendTraceTag(6369668u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreateListItemFromUrl : Parameters url : '{0}', enableCheckedOutItem : '{1}', checkedOutByCurrentUser '{2}' retVal Id = '{3}'.", normalizedUrl, enableCheckedOutItem, flag, (cachedListItem == null) ? "null" : cachedListItem.UniqueId.ToString());
		if (cachedListItem == null || flag)
		{
			SPWeb val2 = null;
			SPWeb val3 = null;
			try
			{
				if (cachedListItem == null && !objectCache.ContainsKey(normalizedUrl) && !flag)
				{
					SPMonitoredScope val4 = new SPMonitoredScope("CachedObjectFactory: Caching ListItem at: " + normalizedUrl, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
					try
					{
						val2 = OpenWebFromSuperUserSite(normalizedUrl);
						SPListItem val5 = null;
						try
						{
							val5 = (SPListItem)((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/30/2016", "CachedObjectFactoryResourcePath")) ? /*isinst with value type is only supported in some contexts*/: /*isinst with value type is only supported in some contexts*/);
						}
						catch (FileNotFoundException)
						{
							val5 = null;
						}
						if (val5 != null)
						{
							ULS.SendTraceTag(6369669u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreateListItemFromUrl : SPListItem for url '{0}' obtained. Level = '{1}'", normalizedUrl, val5.Level);
							SPListItem val6 = null;
							if ((int)val5.Level != 1)
							{
								val3 = OpenWebFromSuperReaderSite(val5.ListItems.List.Lists.Web.ID);
								try
								{
									val6 = val3.Lists[val5.ListItems.List.ID].GetItemById(((SPItem)val5).ID);
								}
								catch (ArgumentException)
								{
									ULS.SendTraceTag(6369670u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreateListItemFromUrl : No super reader item for url '{0}'.", normalizedUrl);
								}
							}
							List<FieldMetaData> fieldInfo = null;
							ICachedListItem item = CachedListItem.CreateCachedListItem(val5, val6, parentIsWeb: false, this, ref fieldInfo);
							ICachedListItem altItem = null;
							if (val6 != null)
							{
								altItem = CachedListItem.CreateCachedListItem(val6, val5, parentIsWeb: false, this, ref fieldInfo);
							}
							wrapper = new CachedObjectWrapper(item, altItem);
							bool requestCacheOnly = (int)val5.Level == 255 && val6 == null;
							objectCache[wrapper.ID, requestCacheOnly] = wrapper;
							cachedListItem = wrapper.GetCorrectVersionForUser(contextWeb) as ICachedListItem;
						}
						else
						{
							ULS.SendTraceTag(6369671u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreateListItemFromUrl :  We couldn't find the item requested. We should actually save this knowledge by putting null value in the cache entry for url : '{0}'. ", normalizedUrl);
							objectCache[normalizedUrl] = null;
						}
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				if (enableCheckedOutItem && (flag || cachedListItem == null))
				{
					ULS.SendTraceTag(6369672u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreateListItemFromUrl : In second if condition. url : '{0}', enableCheckedOutItem : '{1}', checkedOutByCurrentUser '{2}' retVal Id = '{3}'.", normalizedUrl, enableCheckedOutItem, flag, (cachedListItem == null) ? "null" : cachedListItem.UniqueId.ToString());
					ICachedListItem cachedListItem2 = null;
					if (HttpContext.Current != null)
					{
						if (HttpContext.Current.Items["CachedObjectWrapper_checkedOutVersion" + normalizedUrl] is ICachedListItem cachedListItem3)
						{
							ULS.SendTraceTag(6369673u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreateListItemFromUrl : We found the checkedout version in HttpContext Item.");
							cachedListItem = cachedListItem3;
						}
						else
						{
							SPListItem val7 = ConsoleUtilities.ContextualListItem;
							if (val7 != null && !CanUseCurrentItem(val7, normalizedUrl, val, out var currentItemUrl))
							{
								ULS.SendTraceTag(6369674u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreateListItemFromUrl : Returning currentItem = null. currentItem.ID = '{0}', currentItemUrl = '{1}', url = '{2}'", ((SPItem)val7).ID, (currentItemUrl == null) ? "null" : currentItemUrl, normalizedUrl);
								val7 = null;
							}
							if (val7 == null && contextWeb != null)
							{
								val7 = (SPListItem)((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/30/2016", "CachedObjectFactoryResourcePath")) ? /*isinst with value type is only supported in some contexts*/: /*isinst with value type is only supported in some contexts*/);
							}
							if (val7 != null)
							{
								List<FieldMetaData> fieldInfo2 = null;
								if (PublishingPage.IsPublishingPage(val7))
								{
									ULS.SendTraceTag(6369675u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreateListItemFromUrl : currentItem is a publising page hence creating ICachedPage for it.");
									PublishingPage page = new PublishingPage(val7);
									cachedListItem2 = CachedPage.CreateCachedPage(page, this, ref fieldInfo2);
								}
								else
								{
									ULS.SendTraceTag(6369676u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreateListItemFromUrl : currentItem is not a publising page hence creating a ICachedListItem for it.");
									cachedListItem2 = CachedListItem.CreateCachedListItem(val7, null, parentIsWeb: false, this, ref fieldInfo2);
								}
								if (CachedListItem.IsCheckedOutToCurrentUser(cachedListItem2))
								{
									ULS.SendTraceTag(6369677u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreateListItemFromUrl : currentItem is checkedOut to current user hence saving that information in HttpContext.");
									HttpContext.Current.Items["CachedObjectWrapper_checkedOutVersion" + normalizedUrl] = cachedListItem2;
									cachedListItem = cachedListItem2;
								}
							}
							else
							{
								ULS.SendTraceTag(6369678u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "CreateListItemFromUrl : currentItem is still null. contextWeb.GetObject returned a null or it was not SPListItem");
							}
						}
					}
				}
			}
			catch (FileNotFoundException)
			{
				cachedListItem = null;
				ULS.SendTraceTag(6369679u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrlNoUpperCase failed with FileNotFoundException. Url = '{0}'.", normalizedUrl);
			}
			catch (ArgumentException)
			{
				cachedListItem = null;
				ULS.SendTraceTag(6369680u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrlNoUpperCase failed with ArgumentException. Url = '{0}'.", normalizedUrl);
			}
			catch (SPException ex5)
			{
				SPException ex6 = ex5;
				cachedListItem = null;
				ULS.SendTraceTag(6369681u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "CreatePageFromUrlNoUpperCase failed with SPException. Url = '{0}'. Exception : '{1}'", normalizedUrl, ((object)ex6).ToString());
			}
			finally
			{
				if (val2 != null)
				{
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val2);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val2.Site);
				}
				if (val3 != null)
				{
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val3);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val3.Site);
				}
			}
		}
		return cachedListItem;
	}

	private static bool CanUseCurrentItem(SPListItem currentItem, string normalizedUrl, SPResourcePath normalizedPath, out string currentItemUrl)
	{
		currentItemUrl = null;
		if (currentItem == null || ((SPItem)currentItem).ID == 0)
		{
			return false;
		}
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/30/2016", "CachedObjectFactoryResourcePath"))
		{
			SPResourcePath serverRelativePathForListItem = CommonUtilities.GetServerRelativePathForListItem(currentItem);
			return SPResourcePath.Equals(serverRelativePathForListItem, normalizedPath, StringComparison.Ordinal);
		}
		currentItemUrl = CachedObjectFactoryUtils.NormalizeUrl(CommonUtilities.GetServerRelativeUrlForListItem(currentItem));
		return string.CompareOrdinal(currentItemUrl, normalizedUrl) == 0;
	}

	public ICachedList CreateListFromId(string id)
	{
		ICachedList cachedList = null;
		CachedObjectWrapper cachedObjectWrapper = objectCache[id];
		if (cachedObjectWrapper != null)
		{
			cachedList = cachedObjectWrapper.AnyVersion as ICachedList;
		}
		if (cachedList == null)
		{
			try
			{
				string[] array = id.Split(new string[1] { "|" }, StringSplitOptions.None);
				if (array.Length != 2)
				{
					ULS.SendTraceTag(6369682u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Cannot create ICachedList object. List ID improperly formatted \"{0}\".", id);
					return null;
				}
				string text = array[0];
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(6369683u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Cannot create ICachedList object. List ID improperly formatted \"{0}\".", id);
					return null;
				}
				Guid listIdGuid;
				try
				{
					listIdGuid = new Guid(array[1]);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(6369684u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Cannot create ICachedList object. List ID improperly formatted \"{0}\". Attempt to convert section part to Guid threw a FormatException.", id);
					return null;
				}
				catch (OverflowException)
				{
					ULS.SendTraceTag(6369685u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Cannot create ICachedList object. List ID improperly formatted \"{0}\". Attempt to convert section part to Guid threw an OverflowException.", id);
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
		}
		return cachedList;
	}

	public ICachedList CreateListFromId(SPList list)
	{
		throw new NotImplementedException();
	}

	public static string GenerateCachedListId(SPList list)
	{
		ULS.ShipAssertTag(6369686u, ULSCat.msoulscat_CMS_Caching, list != null);
		ULS.ShipAssertTag(6369687u, ULSCat.msoulscat_CMS_Caching, list.ParentWeb != null);
		return list.Lists.Web.ServerRelativeUrl + "|" + list.ID.ToString();
	}

	[PoundPercentUnsafe(Message = "Use TryGetObject(SPResourcePath) instead", ID = "17354053-2D88-4234-BADC-7D5BCC34FB07")]
	public ICachedObject CreateObjectFromID(string id, NodeTypes type, SPWeb contextWeb)
	{
		return CreateObjectFromIDCore(id, null, type, contextWeb);
	}

	public ICachedObject CreateObjectFromID(SPResourcePath id, NodeTypes type, SPWeb contextWeb)
	{
		return CreateObjectFromIDCore(null, id, type, contextWeb);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "AB2F1522-19FB-4756-AD99-4BE610FC4868" })]
	private ICachedObject CreateObjectFromIDCore(string id, SPResourcePath idPath, NodeTypes type, SPWeb contextWeb)
	{
		if (id == null && idPath != (SPResourcePath)null)
		{
			id = idPath.DecodedUrl;
		}
		if (id == null)
		{
			return null;
		}
		CachedObjectWrapper valueDontUpperCase = objectCache.GetValueDontUpperCase(id);
		ICachedObject cachedObject = null;
		if (valueDontUpperCase != null)
		{
			cachedObject = ((!valueDontUpperCase.HasOneVersion && contextWeb != null) ? valueDontUpperCase.GetCorrectVersionForUser(contextWeb) : valueDontUpperCase.AnyVersion);
		}
		if (cachedObject == null)
		{
			switch (type)
			{
			case NodeTypes.Area:
				cachedObject = CreateWebFromUrlNoUpperCase(id);
				break;
			case NodeTypes.Page:
				cachedObject = CreatePageFromUrlNoUpperCase(id, contextWeb);
				break;
			case NodeTypes.ListItem:
				cachedObject = ((!(idPath != (SPResourcePath)null) || !SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/30/2016", "CachedObjectFactoryResourcePath")) ? CreateListItemFromUrl(id, contextWeb) : CreateListItemFromUrl(idPath, contextWeb));
				break;
			}
		}
		return cachedObject;
	}

	public void MaintainCacheByUsage()
	{
		objectCache.MaintainCacheByUsage();
	}

	public void SetMaximumCacheSize(int value)
	{
		if (value < 1)
		{
			value = 1;
		}
		objectCache.MaximumCacheSize = value;
	}

	public void FlushCache(bool logFlush)
	{
		objectCache.Flush(logFlush);
	}

	public void FlushItem(string id)
	{
		objectCache.FlushItem(id);
	}

	internal SPWeb OpenWebFromSuperReaderSite(Guid webId)
	{
		Hashtable superReaderSiteWebHashtableForRequest = SuperReaderSiteWebHashtableForRequest;
		string internalId = GetInternalId(webId);
		object obj = superReaderSiteWebHashtableForRequest[internalId];
		SPWeb val = (SPWeb)((obj is SPWeb) ? obj : null);
		if (val == null)
		{
			val = (SPWeb)(superReaderSiteWebHashtableForRequest[internalId] = SuperReaderSite.OpenWeb(webId));
		}
		return val;
	}

	internal SPWeb OpenWebFromSuperReaderSite(string webUrl)
	{
		Hashtable superReaderSiteWebHashtableForRequest = SuperReaderSiteWebHashtableForRequest;
		SPWeb val = SuperReaderSite.OpenWeb(webUrl, false);
		string internalId = GetInternalId(val.ID);
		if (!superReaderSiteWebHashtableForRequest.ContainsKey(internalId))
		{
			superReaderSiteWebHashtableForRequest[internalId] = val;
		}
		else
		{
			val.Close();
			object obj = superReaderSiteWebHashtableForRequest[internalId];
			val = (SPWeb)((obj is SPWeb) ? obj : null);
		}
		return val;
	}

	public SPWeb OpenWebFromSuperUserSite(Guid webId)
	{
		Hashtable superUserSiteWebHashtableForRequest = SuperUserSiteWebHashtableForRequest;
		string internalId = GetInternalId(webId);
		object obj = superUserSiteWebHashtableForRequest[internalId];
		SPWeb val = (SPWeb)((obj is SPWeb) ? obj : null);
		if (val == null)
		{
			if (!(rootAreaId != Guid.Empty) || !(rootAreaId == webId))
			{
				val = (SPWeb)(superUserSiteWebHashtableForRequest[internalId] = SuperUserSite.OpenWeb(webId));
			}
			else
			{
				val = SuperUserSite.RootWeb;
				rootAreaId = webId;
			}
		}
		return val;
	}

	public SPWeb OpenWebFromSuperUserSite(string webUrl)
	{
		SPWeb val = null;
		Hashtable superUserSiteWebHashtableForRequest = SuperUserSiteWebHashtableForRequest;
		if (string.Compare(webUrl, SuperUserSite.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) == 0)
		{
			val = SuperUserSite.RootWeb;
			rootAreaId = val.ID;
		}
		else
		{
			val = SuperUserSite.OpenWeb(webUrl, false);
			string internalId = GetInternalId(val.ID);
			if (!superUserSiteWebHashtableForRequest.ContainsKey(internalId))
			{
				superUserSiteWebHashtableForRequest[internalId] = val;
			}
			else
			{
				val.Close();
				object obj = superUserSiteWebHashtableForRequest[internalId];
				val = (SPWeb)((obj is SPWeb) ? obj : null);
			}
		}
		return val;
	}

	private string GetInternalId(Guid webId)
	{
		return webId.ToString() + siteID.ToString();
	}

	public ICachedWorkflowTask CreatedCachedWorkflowTask(SPWorkflowTask task)
	{
		return null;
	}
}

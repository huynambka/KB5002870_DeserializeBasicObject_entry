using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class TaxonomyNavigationCache
{
	[DebuggerDisplay("{DebugText}")]
	private sealed class CachedPartition : LruCachedObject
	{
		public readonly TaxonomyNavigationCache OwnerCache;

		public readonly Guid SubscriptionId;

		public readonly Dictionary<Tuple<Guid, Guid>, CachedTermSet> CachedTermSets = new Dictionary<Tuple<Guid, Guid>, CachedTermSet>();

		public readonly Dictionary<Guid, CachedSiteInfo> CachedSiteInfos = new Dictionary<Guid, CachedSiteInfo>();

		public string DebugText => string.Concat("CachedPartition: Subscription=", SubscriptionId, GetDebugTextSuffix());

		public CachedPartition(TaxonomyNavigationCache ownerCache, Guid subscriptionId)
		{
			OwnerCache = ownerCache;
			SubscriptionId = subscriptionId;
		}

		protected override int CalculateEstimatedSize()
		{
			int num = base.CalculateEstimatedSize();
			checked
			{
				num += CachedObjectUtils.EstimateSize(SubscriptionId);
				num += CachedObjectUtils.EstimateSize(OwnerCache);
				num += CachedObjectUtils.EstimateSizeOfDictionaryOnly(CachedTermSets);
				return num + CachedObjectUtils.EstimateSizeOfDictionaryOnly(CachedSiteInfos);
			}
		}

		protected override void OnAddToStatistics()
		{
			TaxonomyNavigationCacheStatistics cacheStatistics = OwnerCache.CacheStatistics;
			cacheStatistics.AdjustCurrentCachedBytes(base.EstimatedSize);
			cacheStatistics.AdjustCurrentCachedObjects(1);
		}

		protected override void OnRemoveFromStatistics()
		{
			TaxonomyNavigationCacheStatistics cacheStatistics = OwnerCache.CacheStatistics;
			cacheStatistics.AdjustCurrentCachedBytes(checked(-base.EstimatedSize));
			cacheStatistics.AdjustCurrentCachedObjects(-1);
		}

		protected override void OnRemoveFromCache(bool removeFromParentContainer)
		{
			if (removeFromParentContainer)
			{
				OwnerCache.partitionBySubscriptionId.Remove(SubscriptionId);
			}
			foreach (CachedTermSet value in CachedTermSets.Values)
			{
				value.RemoveFromCache(removeFromParentContainer: false);
			}
			CachedTermSets.Clear();
			foreach (CachedSiteInfo value2 in CachedSiteInfos.Values)
			{
				value2.RemoveFromCache(removeFromParentContainer: false);
			}
			CachedSiteInfos.Clear();
		}

		protected override LruCachedObject[] GetChildObjects()
		{
			return CachedTermSets.Values.Cast<LruCachedObject>().Union(CachedSiteInfos.Values.Cast<LruCachedObject>()).ToArray();
		}
	}

	[DebuggerDisplay("{DebugText}")]
	private sealed class CachedTermSet : LoadableLruCachedObject
	{
		public readonly CachedPartition OwnerPartition;

		public readonly Guid TermStoreId;

		public readonly Guid TermSetId;

		public int Lcid = -1;

		public NavigationTermSet LoadedTermSet;

		public UpdateToken LoadedTermSetUpdateToken;

		public TaxonomyNavigationCache OwnerCache => OwnerPartition.OwnerCache;

		protected override ISPReaderWriterLock CacheLock => OwnerCache.CacheLock;

		public string DebugText => "CachedTermSet: Id=" + TermSetId.ToString() + ", Lcid=" + Lcid + GetDebugTextSuffix();

		public CachedTermSet(CachedPartition ownerPartition, Guid termStoreId, Guid termSetId)
		{
			OwnerPartition = ownerPartition;
			TermStoreId = termStoreId;
			TermSetId = termSetId;
		}

		public bool IsExpiredOrChanged(int currentTickCount, UpdateToken termSetUpdateToken, int navigationLcid)
		{
			if (LoadedTermSetUpdateToken != termSetUpdateToken)
			{
				ULS.SendTraceTag(2377118u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "TaxonomyNavigationCache: Determined that term set needs to be flushed because of a change event: {0}", DebugText);
				return true;
			}
			if (Lcid != navigationLcid)
			{
				ULS.SendTraceTag(2377119u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "TaxonomyNavigationCache: Determined that term set needs to be flushed because the LCID has changed: {0}", DebugText);
				return true;
			}
			if (IsExpired(currentTickCount))
			{
				ULS.SendTraceTag(2377120u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "TaxonomyNavigationCache: Determined that term set needs to be flushed because the expiration time has elapsed: {0}", DebugText);
				return true;
			}
			return false;
		}

		protected override int CalculateEstimatedSize()
		{
			int num = base.CalculateEstimatedSize();
			checked
			{
				num += CachedObjectUtils.EstimateSize(OwnerPartition);
				num += CachedObjectUtils.EstimateSize(TermStoreId);
				num += CachedObjectUtils.EstimateSize(TermSetId);
				num += CachedObjectUtils.EstimateSize(Lcid);
				if (IsLoaded)
				{
					num += CachedObjectUtils.EstimateSize(LoadedTermSet);
					if (LoadedTermSet != null)
					{
						num += LoadedTermSet.CalculateEstimatedSize();
					}
					num += CachedObjectUtils.EstimateSize(LoadedTermSetUpdateToken);
					num += CachedObjectUtils.EstimateSize(base.ExpirationTickCount);
				}
				return num;
			}
		}

		protected override void OnAddToStatistics()
		{
			TaxonomyNavigationCacheStatistics cacheStatistics = OwnerCache.CacheStatistics;
			cacheStatistics.AdjustCurrentCachedBytes(base.EstimatedSize);
			cacheStatistics.AdjustCurrentCachedObjects(1);
			cacheStatistics.AdjustCurrentCachedTermSets(1);
		}

		protected override void OnRemoveFromStatistics()
		{
			TaxonomyNavigationCacheStatistics cacheStatistics = OwnerCache.CacheStatistics;
			cacheStatistics.AdjustCurrentCachedBytes(checked(-base.EstimatedSize));
			cacheStatistics.AdjustCurrentCachedObjects(-1);
			cacheStatistics.AdjustCurrentCachedTermSets(-1);
		}

		protected override void OnRemoveFromCache(bool removeFromParentContainer)
		{
			if (removeFromParentContainer)
			{
				OwnerPartition.CachedTermSets.Remove(Tuple.Create(TermStoreId, TermSetId));
			}
			ULS.SendTraceTag(1388737u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, string.Concat("TaxonomyNavigationCache: Removed TermSet with Id=", TermSetId, " and Lcid=", Lcid));
		}

		protected override LruCachedObject[] GetChildObjects()
		{
			return new LruCachedObject[0];
		}

		public void LoadIfNotAlreadyLoaded(TaxonomySession taxonomySession, int navigationLcid, SPSite contextSite, Guid contextWebId)
		{
			ULS.ShipAssertTag(1388738u, ULSCat.msoulscat_CMS_Caching, !OwnerCache.CacheLock.IsReaderLockHeld && !OwnerCache.CacheLock.IsWriterLockHeld);
			LoadIfNotAlreadyLoaded(delegate
			{
				Load(taxonomySession, navigationLcid, contextSite, contextWebId);
			});
		}

		private void Load(TaxonomySession taxonomySession, int navigationLcid, SPSite contextSite, Guid contextWebId)
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected O, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Expected O, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("TaxonomyNavigationCache: Loading TermSet " + TermSetId.ToString(), 10000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
			{
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
				(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
			});
			try
			{
				OwnerCache.CacheStatistics.AdjustTotalTermSetLoads(1);
				Lcid = navigationLcid;
				LoadedTermSetUpdateToken = taxonomySession.GetUpdateTokenForTermSet(TermStoreId, TermSetId);
				TermStore termStore = null;
				IDisposable disposable = null;
				try
				{
					TermSet taxonomyTermSet = null;
					Exception loadError = null;
					bool flag = false;
					try
					{
						termStore = NavigationHelpers.GetTermStoreFromTaxonomy(taxonomySession, TermStoreId, out loadError);
						if (termStore != null)
						{
							termStore.WorkingLanguage = navigationLcid;
							disposable = termStore.BeginReaderElevation();
							taxonomyTermSet = termStore.GetTermSet(TermSetId);
							if (taxonomyTermSet != null)
							{
								taxonomyTermSet.GetAllTerms();
							}
							else
							{
								flag = true;
							}
						}
					}
					catch (Exception ex)
					{
						Exception ex2 = (loadError = ex);
						ULS.SendTraceTag(2377121u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "TaxonomyNavigationCache.CachedTermSet: Error querying Taxonomy for term set with ID={0}: {1}", TermSetId, ex2.ToString());
						taxonomyTermSet = null;
					}
					if (flag)
					{
						ULS.SendTraceTag(1388739u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavigationCache: The term store does not contain a term set with ID " + TermSetId.ToString());
						LoadableLruCachedObject.ThrowTrackableException(new InvalidOperationException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("TaxonomyNavTermSetNotFoundTerse")));
					}
					if (taxonomyTermSet == null && OwnerCache.CacheConfig.UsePersistedTermSets && (termStore != null || taxonomySession.OfflineTermStoreNames.Count != 0))
					{
						CommonUtilities.RunWithElevatedSite(contextSite, allowUnsafeUpdates: false, delegate(SPSite elevatedSite)
						{
							taxonomyTermSet = PersistedNavigationTermSetSyncJobDefinition.TryLoadPersistedTermSet(taxonomySession, TermStoreId, TermSetId, elevatedSite, contextWebId);
							if (taxonomyTermSet != null)
							{
								loadError = null;
							}
						});
					}
					if (taxonomyTermSet != null)
					{
						try
						{
							NavigationTermSet asResolvedByView = NavigationTermSet.GetAsResolvedByView(taxonomyTermSet, NavigationTermSetView.Empty);
							LoadedTermSet = asResolvedByView.GetAsReadOnly();
							return;
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(2377152u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "TaxonomyNavigationCache.CachedTermSet: Load Error while reading properties of term set with ID={0}: {1}", TermSetId, ex3.ToString());
							throw;
						}
					}
					if (loadError == null)
					{
						loadError = new InvalidOperationException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("GeneralInvalidObjectState"));
					}
					throw loadError;
				}
				finally
				{
					disposable?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	[DebuggerDisplay("{DebugText}")]
	private sealed class CachedSiteInfo : LruCachedObject
	{
		public readonly CachedPartition OwnerPartition;

		public Guid SiteId;

		public int TaxonomySessionLastCheckTime;

		public readonly Dictionary<Guid, CachedWebInfo> CachedWebInfosByWebId = new Dictionary<Guid, CachedWebInfo>();

		public readonly Dictionary<string, CachedWebInfo> CachedWebInfosByAreaId = new Dictionary<string, CachedWebInfo>();

		public TaxonomyNavigationCache OwnerCache => OwnerPartition.OwnerCache;

		public string DebugText => "CachedSiteInfo: Id=" + SiteId.ToString() + GetDebugTextSuffix();

		public CachedSiteInfo(CachedPartition ownerPartition, Guid siteId)
		{
			OwnerPartition = ownerPartition;
			SiteId = siteId;
		}

		protected override int CalculateEstimatedSize()
		{
			int num = base.CalculateEstimatedSize();
			checked
			{
				num += CachedObjectUtils.EstimateSize(OwnerPartition);
				num += CachedObjectUtils.EstimateSize(SiteId);
				num += CachedObjectUtils.EstimateSize(TaxonomySessionLastCheckTime);
				num += CachedObjectUtils.EstimateSizeOfDictionaryOnly(CachedWebInfosByWebId);
				return num + CachedObjectUtils.EstimateSizeOfDictionaryOnly(CachedWebInfosByAreaId);
			}
		}

		protected override void OnAddToStatistics()
		{
			TaxonomyNavigationCacheStatistics cacheStatistics = OwnerCache.CacheStatistics;
			cacheStatistics.AdjustCurrentCachedBytes(base.EstimatedSize);
			cacheStatistics.AdjustCurrentCachedObjects(1);
			cacheStatistics.AdjustCurrentCachedSites(1);
		}

		protected override void OnRemoveFromStatistics()
		{
			TaxonomyNavigationCacheStatistics cacheStatistics = OwnerCache.CacheStatistics;
			cacheStatistics.AdjustCurrentCachedBytes(checked(-base.EstimatedSize));
			cacheStatistics.AdjustCurrentCachedObjects(-1);
			cacheStatistics.AdjustCurrentCachedSites(-1);
		}

		protected override void OnRemoveFromCache(bool removeFromParentContainer)
		{
			if (removeFromParentContainer)
			{
				OwnerPartition.CachedSiteInfos.Remove(SiteId);
			}
			foreach (CachedWebInfo value in CachedWebInfosByWebId.Values)
			{
				value.RemoveFromCache(removeFromParentContainer: false);
			}
			CachedWebInfosByWebId.Clear();
		}

		protected override LruCachedObject[] GetChildObjects()
		{
			return CachedWebInfosByWebId.Values.ToArray();
		}
	}

	[DebuggerDisplay("{DebugText}")]
	private sealed class CachedWebInfo : LoadableLruCachedObject
	{
		public readonly CachedSiteInfo OwnerSiteInfo;

		public readonly Guid WebId;

		public readonly string AreaId;

		public readonly string ParentAreaId;

		public readonly NavigationTermSetView ProviderIndependentView;

		private WebNavigationSettings loadedWebNavigationSettings;

		public TaxonomyNavigationCache OwnerCache => OwnerSiteInfo.OwnerPartition.OwnerCache;

		public WebNavigationSettings LoadedWebNavigationSettings
		{
			get
			{
				if (!IsLoaded)
				{
					return null;
				}
				return loadedWebNavigationSettings;
			}
		}

		protected override ISPReaderWriterLock CacheLock => OwnerCache.CacheLock;

		public string DebugText => "CachedWebInfo: AreaId=\"" + (AreaId ?? "(null)") + "\"" + GetDebugTextSuffix();

		public CachedWebInfo(CachedSiteInfo ownerSiteInfo, ICachedArea cachedArea)
		{
			OwnerSiteInfo = ownerSiteInfo;
			WebId = cachedArea.WebId;
			AreaId = cachedArea.ID;
			ParentAreaId = cachedArea.ParentID;
			ProviderIndependentView = new NavigationTermSetView(cachedArea, string.Empty);
			ProviderIndependentView.Freeze();
		}

		protected override int CalculateEstimatedSize()
		{
			int num = base.CalculateEstimatedSize();
			checked
			{
				num += CachedObjectUtils.EstimateSize(WebId);
				num += CachedObjectUtils.EstimateSize(AreaId);
				num += CachedObjectUtils.EstimateSize(ParentAreaId);
				num += CachedObjectUtils.EstimateSize(ProviderIndependentView);
				num += CachedObjectUtils.EstimateSize(loadedWebNavigationSettings);
				if (IsLoaded)
				{
					num += loadedWebNavigationSettings.CalculateEstimatedSize();
				}
				return num;
			}
		}

		protected override void OnAddToStatistics()
		{
			TaxonomyNavigationCacheStatistics cacheStatistics = OwnerCache.CacheStatistics;
			cacheStatistics.AdjustCurrentCachedBytes(base.EstimatedSize);
			cacheStatistics.AdjustCurrentCachedObjects(1);
			cacheStatistics.AdjustCurrentCachedWebSettings(1);
		}

		protected override void OnRemoveFromStatistics()
		{
			TaxonomyNavigationCacheStatistics cacheStatistics = OwnerCache.CacheStatistics;
			cacheStatistics.AdjustCurrentCachedBytes(checked(-base.EstimatedSize));
			cacheStatistics.AdjustCurrentCachedObjects(-1);
			cacheStatistics.AdjustCurrentCachedWebSettings(-1);
		}

		protected override void OnRemoveFromCache(bool removeFromParentContainer)
		{
			if (removeFromParentContainer)
			{
				OwnerSiteInfo.CachedWebInfosByAreaId.Remove(AreaId);
				OwnerSiteInfo.CachedWebInfosByWebId.Remove(WebId);
			}
			ULS.SendTraceTag(1388740u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "TaxonomyNavigationCache: Removed WebNavigationSettings for AreaId=" + (AreaId ?? "(null)"));
		}

		protected override LruCachedObject[] GetChildObjects()
		{
			return new LruCachedObject[0];
		}

		public void LoadIfNotAlreadyLoaded(CachedAreaLookupBase cachedAreaLookup)
		{
			ULS.ShipAssertTag(1388741u, ULSCat.msoulscat_CMS_Caching, !OwnerCache.CacheLock.IsReaderLockHeld && !OwnerCache.CacheLock.IsWriterLockHeld);
			LoadIfNotAlreadyLoaded(delegate
			{
				Load(cachedAreaLookup);
			});
		}

		private void Load(CachedAreaLookupBase cachedAreaLookup)
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("TaxonomyNavigationCache: Loading navigation settings for web: " + cachedAreaLookup.DebugText, 10000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
			{
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
				(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
			});
			try
			{
				OwnerCache.CacheStatistics.AdjustTotalWebSettingsLoads(1);
				CachedAreaLookupBase cleanLookup = cachedAreaLookup.GetCleanLookup();
				WebNavigationSettings webNavigationSettings = new WebNavigationSettings(cleanLookup.GetCachedAreaOrException());
				webNavigationSettings.Freeze();
				loadedWebNavigationSettings = webNavigationSettings;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private const string TaxonomyCheckPerformedHashKey = "_TaxonomyNavigationCache.CheckPerformed";

	internal readonly ISPReaderWriterLock CacheLock;

	private Dictionary<Guid, CachedPartition> partitionBySubscriptionId = new Dictionary<Guid, CachedPartition>();

	private readonly TaxonomyNavigationCacheConfig cacheConfig = new TaxonomyNavigationCacheConfig();

	private readonly TaxonomyNavigationCacheStatistics cacheStatistics = new TaxonomyNavigationCacheStatistics();

	private int initializationState;

	private int lastCheckForChanges;

	private int checkingForChanges;

	public TaxonomyNavigationCacheConfig CacheConfig => cacheConfig;

	public TaxonomyNavigationCacheStatistics CacheStatistics => cacheStatistics;

	internal TaxonomyNavigationCache()
	{
		CacheLock = SPReaderWriterLock.Create("TaxonomyNavigationCache", ULSCat.msoulscat_CMS_Caching, -1, LockRecursionPolicy.NoRecursion);
	}

	private void EnsureInitialized()
	{
		if (Interlocked.CompareExchange(ref initializationState, 1, 0) != 0)
		{
			return;
		}
		try
		{
			if (!NavigationHelpers.IsWebApplication)
			{
				return;
			}
			if (WebConfigurationManager.GetSection("SharePoint/TaxonomyNavigationCache") is Hashtable hashtable)
			{
				if (hashtable["MaximumCacheSizeInBytes"] is string text)
				{
					if (long.TryParse(text, out var result))
					{
						ULS.SendTraceTag(873811u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TaxonomyNavigationCache.EnsureInitialized(): Found SharePoint/TaxonomyNavigationCache in web.config, setting MaximumCacheSizeInBytes = " + result);
						CacheConfig.MaximumCacheSizeInBytes = result;
					}
					else
					{
						ULS.SendTraceTag(873812u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "TaxonomyNavigationCache.EnsureInitialized(): Found SharePoint/TaxonomyNavigationCache in web.config, unable to parse value \"" + (text ?? "(null)") + "\"");
					}
				}
				if (hashtable["UsePersistedTermSets"] is string text2)
				{
					if (bool.TryParse(text2, out var result2))
					{
						ULS.SendTraceTag(1388742u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TaxonomyNavigationCache.EnsureInitialized(): Found SharePoint/TaxonomyNavigationCache in web.config, setting UsePersistedTermSets = " + result2);
						CacheConfig.UsePersistedTermSets = result2;
					}
					else
					{
						ULS.SendTraceTag(1388743u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "TaxonomyNavigationCache.EnsureInitialized(): Found SharePoint/TaxonomyNavigationCache in web.config, unable to parse value \"" + (text2 ?? "(null)") + "\"");
					}
				}
			}
			else
			{
				ULS.SendTraceTag(873813u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TaxonomyNavigationCache.EnsureInitialized(): Did not find SharePoint/TaxonomyNavigationCache in web.config, keeping original setting MaximumCacheSizeInBytes=" + CacheConfig.MaximumCacheSizeInBytes);
			}
		}
		finally
		{
			Interlocked.Exchange(ref initializationState, 2);
		}
	}

	private void CheckForChanges(CachedAreaLookupBase cachedAreaLookup)
	{
		if (NavigationHelpers.IsWebApplication)
		{
			return;
		}
		int tickCount = Environment.TickCount;
		int num = Interlocked.CompareExchange(ref lastCheckForChanges, 0, 0);
		if (Math.Abs(tickCount - num) < 100 || Interlocked.CompareExchange(ref checkingForChanges, 1, 0) != 0)
		{
			return;
		}
		try
		{
			num = Interlocked.CompareExchange(ref lastCheckForChanges, 0, 0);
			if (Math.Abs(tickCount - num) >= 100)
			{
				cachedAreaLookup.GetCachedAreaOrNull()?.ObjectFactory.CacheManager.CheckForChanges(cachedAreaLookup.Site, forceGetChanges: true);
			}
		}
		finally
		{
			Interlocked.Exchange(ref lastCheckForChanges, Environment.TickCount);
			Interlocked.Exchange(ref checkingForChanges, 0);
		}
	}

	private void MaintainCacheByUsage()
	{
		if (CacheStatistics.CurrentCachedBytes <= CacheConfig.MaximumCacheSizeInBytes)
		{
			return;
		}
		checked
		{
			using (CacheLock.AcquireUpgradableReaderLock())
			{
				if (CacheStatistics.CurrentCachedBytes <= CacheConfig.MaximumCacheSizeInBytes)
				{
					return;
				}
				List<LruCachedObject> list = new List<LruCachedObject>(cacheStatistics.CurrentCachedObjects + 10);
				foreach (CachedPartition value in partitionBySubscriptionId.Values)
				{
					value.CollectLruObjects(list, 0);
				}
				list.Sort();
				int count = list.Count;
				long num = 0L;
				for (int i = 0; i < count; i++)
				{
					num += list[i].EstimatedSize;
				}
				if (cacheStatistics.CurrentCachedBytes != num)
				{
					ULS.SendTraceTag(1388744u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TaxonomyNavigationCache: CacheStatistics.CurrentCachedBytes was incorrect -- adjusting from " + cacheStatistics.CurrentCachedBytes + " to " + num);
					cacheStatistics.ResetCurrentCachedBytes(num);
				}
				if (num <= CacheConfig.MaximumCacheSizeInBytes)
				{
					return;
				}
				int num2 = (int)((double)CacheConfig.MaximumCacheSizeInBytes * 0.75);
				using (CacheLock.AcquireWriterLock())
				{
					int tickCount = Environment.TickCount;
					for (int j = 0; j < count; j++)
					{
						if (list[j] is LoadableLruCachedObject loadableLruCachedObject && loadableLruCachedObject.IsExpired(tickCount))
						{
							list[j] = null;
							loadableLruCachedObject.RemoveFromCache(removeFromParentContainer: true);
						}
					}
					for (int k = 0; k < count; k++)
					{
						LruCachedObject lruCachedObject = list[k];
						if (lruCachedObject != null)
						{
							if (CacheStatistics.CurrentCachedBytes <= num2)
							{
								break;
							}
							lruCachedObject.RemoveFromCache(removeFromParentContainer: true);
						}
					}
				}
			}
		}
	}

	private CachedPartition FetchPartition(Guid subscriptionId, bool createIfMissing, bool notifyUsed = true)
	{
		CachedPartition value = null;
		if (!partitionBySubscriptionId.TryGetValue(subscriptionId, out value))
		{
			if (createIfMissing)
			{
				value = new CachedPartition(this, subscriptionId);
				partitionBySubscriptionId.Add(subscriptionId, value);
				value.NotifyAddedToCache();
			}
		}
		else if (notifyUsed)
		{
			value.NotifyUsed();
		}
		return value;
	}

	private CachedTermSet FetchCachedTermSet(Guid subscriptionId, Guid termStoreId, Guid termSetId, bool createIfMissing, bool notifyUsed = true)
	{
		CachedPartition cachedPartition = FetchPartition(subscriptionId, createIfMissing, notifyUsed);
		if (cachedPartition == null && !createIfMissing)
		{
			return null;
		}
		CachedTermSet value = null;
		Tuple<Guid, Guid> key = Tuple.Create(termStoreId, termSetId);
		if (!cachedPartition.CachedTermSets.TryGetValue(key, out value))
		{
			if (createIfMissing)
			{
				value = new CachedTermSet(cachedPartition, termStoreId, termSetId);
				cachedPartition.CachedTermSets.Add(key, value);
				value.NotifyAddedToCache();
			}
		}
		else if (notifyUsed)
		{
			value.NotifyUsed();
		}
		return value;
	}

	private CachedSiteInfo FetchCachedSiteInfo(Guid subscriptionId, Guid siteId, bool createIfMissing, bool notifyUsed = true)
	{
		CachedPartition cachedPartition = FetchPartition(subscriptionId, createIfMissing, notifyUsed);
		if (cachedPartition == null && !createIfMissing)
		{
			return null;
		}
		CachedSiteInfo value = null;
		if (!cachedPartition.CachedSiteInfos.TryGetValue(siteId, out value))
		{
			if (createIfMissing)
			{
				value = new CachedSiteInfo(cachedPartition, siteId);
				cachedPartition.CachedSiteInfos.Add(siteId, value);
				value.NotifyAddedToCache();
			}
		}
		else if (notifyUsed)
		{
			value.NotifyUsed();
		}
		return value;
	}

	private CachedWebInfo FetchCachedWebInfo(Guid subscriptionId, Guid siteId, Guid webId, ICachedArea createIfMissingArea, bool notifyUsed = true)
	{
		bool flag = createIfMissingArea != null;
		CachedSiteInfo cachedSiteInfo = FetchCachedSiteInfo(subscriptionId, siteId, flag, notifyUsed);
		if (cachedSiteInfo == null && !flag)
		{
			return null;
		}
		CachedWebInfo value = null;
		if (!cachedSiteInfo.CachedWebInfosByWebId.TryGetValue(webId, out value))
		{
			if (flag)
			{
				value = new CachedWebInfo(cachedSiteInfo, createIfMissingArea);
				cachedSiteInfo.CachedWebInfosByWebId.Add(value.WebId, value);
				cachedSiteInfo.CachedWebInfosByAreaId.Add(value.AreaId, value);
				value.NotifyAddedToCache();
			}
		}
		else if (notifyUsed)
		{
			value.NotifyUsed();
		}
		return value;
	}

	private CachedWebInfo GetCachedWebInfo(CachedAreaLookupBase cachedAreaLookup)
	{
		Guid subscriptionId = cachedAreaLookup.SubscriptionId;
		Guid siteId = cachedAreaLookup.SiteId;
		CachedWebInfo value = null;
		CacheStatistics.AdjustTotalWebSettingsRequests(1);
		using (CacheLock.AcquireReaderLock())
		{
			CachedSiteInfo cachedSiteInfo = FetchCachedSiteInfo(subscriptionId, siteId, createIfMissing: false);
			if (cachedSiteInfo != null)
			{
				if (cachedAreaLookup.WebIdIsInput)
				{
					Guid value2 = cachedAreaLookup.GetWebId().Value;
					cachedSiteInfo.CachedWebInfosByWebId.TryGetValue(value2, out value);
				}
				else if (cachedAreaLookup.AreaIdIsInput)
				{
					string areaId = cachedAreaLookup.GetAreaId();
					cachedSiteInfo.CachedWebInfosByAreaId.TryGetValue(areaId, out value);
				}
			}
		}
		bool flag = false;
		if (value == null)
		{
			flag = true;
		}
		else if (value.IsLoaded && value.IsExpired(Environment.TickCount))
		{
			flag = true;
		}
		if (flag)
		{
			ICachedArea cachedAreaOrException = cachedAreaLookup.GetCachedAreaOrException();
			using (CacheLock.AcquireWriterLock())
			{
				value = FetchCachedWebInfo(subscriptionId, siteId, cachedAreaOrException.WebId, cachedAreaOrException);
				if (value.IsLoaded && value.IsExpired(Environment.TickCount))
				{
					ULS.SendTraceTag(2377153u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "TaxonomyNavigationCache: Flushing expired CachedWebInfo " + value.DebugText);
					value.RemoveFromCache(removeFromParentContainer: true);
					value = FetchCachedWebInfo(subscriptionId, siteId, cachedAreaOrException.WebId, cachedAreaOrException);
				}
			}
		}
		value.LoadIfNotAlreadyLoaded(cachedAreaLookup);
		return value;
	}

	private static bool IsTaxonomyCheckNeeded()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return false;
		}
		if (current.Items.Contains("_TaxonomyNavigationCache.CheckPerformed"))
		{
			return false;
		}
		bool result = false;
		if (!CommonUtilities.IsLayoutsUrl(CommonUtilities.CurrentUri.AbsolutePath))
		{
			if (current.Request.HttpMethod.ToUpperInvariant() == "POST")
			{
				result = true;
			}
			else
			{
				DisplayControlModes displayControlModes = PublishingCachablePage.DetermineDisplayControlModes(updateSPContext: false);
				if ((int)displayControlModes.displayMode == 2 || (int)displayControlModes.displayMode == 3 || (int)displayControlModes.controlMode == 2 || (int)displayControlModes.controlMode == 3)
				{
					result = true;
				}
			}
		}
		if (current != null)
		{
			current.Items["_TaxonomyNavigationCache.CheckPerformed"] = true;
		}
		return result;
	}

	private static void ForceTaxonomyCheck()
	{
		HttpContext current = HttpContext.Current;
		if (current != null && current.Items.Contains("_TaxonomyNavigationCache.CheckPerformed"))
		{
			ULS.SendTraceTag(2213721u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "TaxonomyNavigationCache.ForceTaxonomyCheck() requested another check");
			current.Items.Remove("_TaxonomyNavigationCache.CheckPerformed");
		}
		else
		{
			ULS.SendTraceTag(2213722u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "TaxonomyNavigationCache.ForceTaxonomyCheck() did not do anything");
		}
	}

	public WebNavigationSettings GetWebNavigationSettings(CachedAreaLookupBase cachedArea, out CachedAreaLookupBase parentCachedArea, out Exception loadError)
	{
		loadError = null;
		EnsureInitialized();
		CheckForChanges(cachedArea);
		MaintainCacheByUsage();
		parentCachedArea = null;
		CachedWebInfo cachedWebInfo = GetCachedWebInfo(cachedArea);
		ULS.ShipAssertTag(1388745u, ULSCat.msoulscat_CMS_Caching, cachedWebInfo?.IsLoaded ?? false);
		if (cachedWebInfo.ParentAreaId != null)
		{
			parentCachedArea = new CachedAreaLookupBase(cachedArea.Site, cachedWebInfo.ParentAreaId);
		}
		CachedException ex = cachedWebInfo.CreateCachedExceptionIfLoadError();
		if (ex != null)
		{
			loadError = ex;
			return null;
		}
		WebNavigationSettings loadedWebNavigationSettings = cachedWebInfo.LoadedWebNavigationSettings;
		if (loadedWebNavigationSettings != null)
		{
			ex = loadedWebNavigationSettings.CreateCachedExceptionIfLoadError();
			if (ex != null)
			{
				loadError = ex;
				return null;
			}
		}
		return loadedWebNavigationSettings;
	}

	public NavigationTermSet GetNavigationTermSetForProvider(CachedAreaLookupBase cachedAreaLookup, TaxonomySiteMapProviderSettings providerSettings, out Exception error)
	{
		error = null;
		if (providerSettings == null || providerSettings.Disabled || providerSettings.UseParentSiteMap)
		{
			return null;
		}
		EnsureInitialized();
		CacheStatistics.AdjustTotalTermSetRequests(1);
		CheckForChanges(cachedAreaLookup);
		MaintainCacheByUsage();
		ICachedArea cachedAreaOrException = cachedAreaLookup.GetCachedAreaOrException();
		int navigationLcidForWeb = TaxonomyNavigation.GetNavigationLcidForWeb(cachedAreaOrException);
		bool flag = IsTaxonomyCheckNeeded();
		TaxonomySession taxonomySession = new TaxonomySession(cachedAreaOrException.ObjectFactory.SuperReaderSite, updateCache: false, CacheConfig.UsePersistedTermSets);
		if (flag)
		{
			ULS.SendTraceTag(2213723u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "TaxonomyNavigationCache.IsTaxonomyCheckNeeded() returned true -- checking for Taxonomy changes");
			try
			{
				taxonomySession.UpdateCache();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2424920u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "TaxonomyNavigationCache: UpdateCache() failed: " + ex.ToString());
			}
		}
		Guid subscriptionId = cachedAreaLookup.SubscriptionId;
		Guid siteId = cachedAreaLookup.SiteId;
		Guid termStoreId = providerSettings.TermStoreId;
		Guid termSetId = providerSettings.TermSetId;
		CachedWebInfo cachedWebInfo = null;
		CachedTermSet cachedTermSet = null;
		NavigationTermSetView navigationTermSetView = null;
		using (TaxonomyNavigation.BeginElevationRemovingCsomRestrictions())
		{
			using (CacheLock.AcquireReaderLock())
			{
				cachedTermSet = FetchCachedTermSet(subscriptionId, termStoreId, termSetId, createIfMissing: false);
				if (cachedTermSet != null)
				{
					cachedWebInfo = FetchCachedWebInfo(subscriptionId, siteId, cachedAreaOrException.WebId, null);
				}
			}
			UpdateToken updateTokenForTermSet = taxonomySession.GetUpdateTokenForTermSet(termStoreId, termSetId);
			int tickCount = Environment.TickCount;
			bool flag2 = cachedTermSet == null || cachedWebInfo == null;
			if (!flag2 && cachedTermSet != null && cachedTermSet.IsLoaded)
			{
				flag2 = cachedTermSet.IsExpiredOrChanged(tickCount, updateTokenForTermSet, navigationLcidForWeb);
			}
			if (flag2)
			{
				using (CacheLock.AcquireWriterLock())
				{
					cachedTermSet = FetchCachedTermSet(subscriptionId, termStoreId, termSetId, createIfMissing: true);
					if (cachedTermSet.IsLoaded && cachedTermSet.IsExpiredOrChanged(tickCount, updateTokenForTermSet, navigationLcidForWeb))
					{
						ULS.SendTraceTag(873823u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "TaxonomyNavigationCache: Flushing term set " + cachedTermSet.DebugText);
						cachedTermSet.RemoveFromCache(removeFromParentContainer: true);
						cachedTermSet = FetchCachedTermSet(subscriptionId, termStoreId, termSetId, createIfMissing: true);
					}
					cachedWebInfo = FetchCachedWebInfo(subscriptionId, siteId, cachedAreaOrException.WebId, cachedAreaOrException);
				}
			}
			cachedTermSet.LoadIfNotAlreadyLoaded(taxonomySession, navigationLcidForWeb, cachedAreaLookup.Site, cachedAreaOrException.WebId);
			CachedException ex2 = cachedTermSet.CreateCachedExceptionIfLoadError();
			if (ex2 != null)
			{
				error = ex2;
				return null;
			}
			NavigationTermSetAttachedWeb attachedWeb = cachedTermSet.LoadedTermSet.GetAttachedWeb();
			if (attachedWeb == null)
			{
				ULS.SendTraceTag(2377122u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "TaxonomyNavigationCache.CachedTermSet: The term set is not attached to an SPWeb");
				error = new InvalidOperationException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("TaxonomyNavTermSetIncorrectlyAttached"));
				return null;
			}
			if (attachedWeb.SiteId != siteId || attachedWeb.WebId != cachedAreaLookup.GetWebId().Value)
			{
				ULS.SendTraceTag(2377123u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "TaxonomyNavigationCache.CachedTermSet: The term set is attached to the wrong SPWeb: SiteId={1} WebId={2} OriginalUrl={3}", attachedWeb.SiteId, attachedWeb.WebId, attachedWeb.OriginalUrl ?? string.Empty);
				error = new InvalidOperationException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("TaxonomyNavTermSetIncorrectlyAttached"));
				return null;
			}
			navigationTermSetView = cachedWebInfo.ProviderIndependentView.GetCopy();
			navigationTermSetView.SiteMapProviderName = providerSettings.Name;
			navigationTermSetView.ExcludeDeprecatedTerms = true;
			navigationTermSetView.ExcludeTermsByPermissions = true;
			navigationTermSetView.ExcludeTermsByProvider = true;
			navigationTermSetView.Freeze();
		}
		return cachedTermSet.LoadedTermSet.GetWithNewView(navigationTermSetView);
	}

	public void FlushAllCacheContents(SPSite site)
	{
		EnsureInitialized();
		if (!SPFarm.Local.CurrentUserIsAdministrator())
		{
			ULS.SendTraceTag(2372001u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "UnauthorizedAccessException for TaxonomyNavigation.FlushAllCacheContents()");
			throw new UnauthorizedAccessException();
		}
		ForceTaxonomyCheck();
		ULS.SendTraceTag(1388746u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Called TaxonomyNavigation.FlushAllCacheContents()");
		Guid subscriptionIdForSite = CommonUtilities.GetSubscriptionIdForSite(site);
		using (CacheLock.AcquireUpgradableReaderLock())
		{
			CachedPartition cachedPartition = FetchPartition(subscriptionIdForSite, createIfMissing: false, notifyUsed: false);
			if (cachedPartition != null)
			{
				using (CacheLock.AcquireWriterLock())
				{
					cachedPartition.RemoveFromCache(removeFromParentContainer: true);
					return;
				}
			}
		}
	}

	public void FlushSiteFromCacheWithoutSecurityCheck(Guid subscriptionId, Guid siteId)
	{
		EnsureInitialized();
		ULS.SendTraceTag(873826u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Called TaxonomyNavigation.FlushSiteFromCache(" + siteId.ToString() + ")");
		using (CacheLock.AcquireUpgradableReaderLock())
		{
			CachedSiteInfo cachedSiteInfo = FetchCachedSiteInfo(subscriptionId, siteId, createIfMissing: false, notifyUsed: false);
			if (cachedSiteInfo != null)
			{
				using (CacheLock.AcquireWriterLock())
				{
					cachedSiteInfo.RemoveFromCache(removeFromParentContainer: true);
					return;
				}
			}
		}
	}

	public void FlushSiteFromCache(SPSite site)
	{
		if (!site.UserIsSiteAdminInSystem)
		{
			ULS.SendTraceTag(2372002u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "UnauthorizedAccessException for TaxonomyNavigation.FlushSiteFromCache()");
			throw new UnauthorizedAccessException();
		}
		Guid subscriptionIdForSite = CommonUtilities.GetSubscriptionIdForSite(site);
		FlushSiteFromCacheWithoutSecurityCheck(subscriptionIdForSite, site.ID);
	}

	public void FlushWebFromCacheWithoutSecurityCheck(Guid subscriptionId, Guid siteId, Guid webId)
	{
		EnsureInitialized();
		ULS.SendTraceTag(873825u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Called TaxonomyNavigationCache.FlushWebFromCache(" + webId.ToString() + ")");
		using (CacheLock.AcquireUpgradableReaderLock())
		{
			CachedWebInfo cachedWebInfo = FetchCachedWebInfo(subscriptionId, siteId, webId, null, notifyUsed: false);
			if (cachedWebInfo != null)
			{
				using (CacheLock.AcquireWriterLock())
				{
					cachedWebInfo.RemoveFromCache(removeFromParentContainer: true);
					return;
				}
			}
		}
	}

	public void FlushWebFromCache(SPWeb web)
	{
		if (!((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)2))
		{
			ULS.SendTraceTag(2372003u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "UnauthorizedAccessException for TaxonomyNavigation.FlushWebFromCache()");
			throw new UnauthorizedAccessException();
		}
		Guid subscriptionIdForSite = CommonUtilities.GetSubscriptionIdForSite(web.Site);
		FlushWebFromCacheWithoutSecurityCheck(subscriptionIdForSite, web.Site.ID, web.ID);
	}

	public void FlushTermSetFromCacheWithoutSecurityCheck(SPSite site, Guid termStoreId, Guid termSetId)
	{
		EnsureInitialized();
		ForceTaxonomyCheck();
		ULS.SendTraceTag(1340881u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Called TaxonomyNavigationCache.FlushTermSetFromCache(" + termSetId.ToString() + ")");
		Guid subscriptionIdForSite = CommonUtilities.GetSubscriptionIdForSite(site);
		using (CacheLock.AcquireUpgradableReaderLock())
		{
			CachedTermSet cachedTermSet = FetchCachedTermSet(subscriptionIdForSite, termStoreId, termSetId, createIfMissing: false, notifyUsed: false);
			if (cachedTermSet != null)
			{
				using (CacheLock.AcquireWriterLock())
				{
					cachedTermSet.RemoveFromCache(removeFromParentContainer: true);
					return;
				}
			}
		}
	}

	public void FlushTermSetFromCache(SPWeb webForPermissions, Guid termStoreId, Guid termSetId)
	{
		if (!((SPSecurableObject)webForPermissions).DoesUserHavePermissions((SPBasePermissions)2))
		{
			throw new UnauthorizedAccessException();
		}
		FlushTermSetFromCacheWithoutSecurityCheck(webForPermissions.Site, termStoreId, termSetId);
	}
}

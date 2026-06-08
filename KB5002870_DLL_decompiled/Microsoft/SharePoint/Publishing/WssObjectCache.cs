using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;

namespace Microsoft.SharePoint.Publishing;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class WssObjectCache : StringObjectCache<CachedObjectWrapper>
{
	private class WebDependencyInfo
	{
		public readonly Guid WebId;

		public readonly string AreaId;

		public readonly List<string> DependentObjectIds = new List<string>();

		public WebDependencyInfo(Guid webId, string areaId)
		{
			WebId = webId;
			AreaId = areaId;
		}
	}

	private enum ChangeType
	{
		InvalidateCachedAreaAndDependants,
		InvalidateCachedArea
	}

	private const string RequestSpecificObjectCacheKey = "__RequestSpecificObjectCache";

	private Dictionary<Guid, WebDependencyInfo> webDependencyInfosByWebId = new Dictionary<Guid, WebDependencyInfo>();

	private Guid subscriptionId;

	private Guid siteId;

	private int factoryId;

	private long estimatedCacheSize;

	private int flushCount;

	public override CachedObjectWrapper this[string key]
	{
		get
		{
			return GetValueFromCacheOrContext(key, GetValueUsingUpperCaseSetting);
		}
		set
		{
			this[key, false] = value;
		}
	}

	public CachedObjectWrapper this[string key, bool requestCacheOnly]
	{
		set
		{
			if (value != null && value.AnyVersion is CachedObject cachedObject && cachedObject.CacheVersion != FlushCount)
			{
				ULS.SendTraceTag(6369744u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Trying to add an item to the cache created after the cache has been flushed.  Item version {0}, cache version {1}.", cachedObject.CacheVersion, FlushCount);
				return;
			}
			using (AcquireWriterLock())
			{
				if (requestCacheOnly || (value != null && value.CheckedOutVersionIsCached))
				{
					StringObjectCache<CachedObjectWrapper> stringObjectCache = null;
					if (HttpContext.Current != null)
					{
						stringObjectCache = HttpContext.Current.Items["__RequestSpecificObjectCache"] as StringObjectCache<CachedObjectWrapper>;
						if (stringObjectCache == null)
						{
							stringObjectCache = new StringObjectCache<CachedObjectWrapper>("ObjectCacheRequestSpecificSideCar");
							stringObjectCache.AlwaysUCaseStrings = true;
							HttpContext.Current.Items["__RequestSpecificObjectCache"] = stringObjectCache;
						}
						stringObjectCache[key] = value;
					}
					if (!requestCacheOnly)
					{
						ULS.SendTraceTag(6369745u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Trying to store a checked out item ({0}) in the object cache.  This may be because the checked out user is accessing the page, or it could be that the SharePoint system account has the item checked out.  To improve performance, you should set the portalsuperuseraccount property on the web application.  See the documentation for more information.", key);
					}
					return;
				}
				if (value != null && value.AnyVersion != null)
				{
					CachedObjectFactory cachedObjectFactory = ((value.MajorVersion == null) ? null : (value.MajorVersion.ObjectFactory as CachedObjectFactory));
					CachedObjectFactory cachedObjectFactory2 = ((value.MinorVersion == null) ? null : (value.MinorVersion.ObjectFactory as CachedObjectFactory));
					if ((cachedObjectFactory != null && cachedObjectFactory.FactoryId != factoryId) || (cachedObjectFactory2 != null && cachedObjectFactory2.FactoryId != factoryId))
					{
						ULS.SendTraceTag(6369746u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Trying to add a cached item ({0}) that points to a different cached object factory.  This can happen, but should be rare.", key);
						return;
					}
				}
				if (value != null && value.ContainsItem)
				{
					RegisterWebDependency(value.AnyVersion);
				}
				if (value == null || value.ContainsItem)
				{
					base[key] = value;
					value?.AdjustEstimatedSize(0L, updateCacheTotal: true);
				}
			}
		}
	}

	public override int CacheSize => checked((int)(estimatedCacheSize >> 20));

	internal long EstimatedCacheSize => estimatedCacheSize;

	internal int FlushCount => flushCount;

	public WssObjectCache(ICacheManager manager, int factoryId)
		: base(manager.SiteUrl)
	{
		subscriptionId = manager.SubscriptionId;
		siteId = manager.SiteId;
		this.factoryId = factoryId;
	}

	public void SerializeCacheContents(Stream stream, bool cacheSizeOnly)
	{
		XmlWriter xmlWriter = new XmlTextWriter(stream, Encoding.Default);
		xmlWriter.WriteStartDocument();
		xmlWriter.WriteStartElement("CacheEntries");
		xmlWriter.WriteAttributeString("SiteCollection", base.Name);
		xmlWriter.WriteAttributeString("EstimatedTotalSize", CacheSize.ToString(CultureInfo.InvariantCulture) + "MB");
		xmlWriter.WriteAttributeString("MaximumTotalSize", base.MaximumCacheSize.ToString(CultureInfo.InvariantCulture) + "MB");
		if (!cacheSizeOnly)
		{
			foreach (CacheEntry<string, CachedObjectWrapper> value in base.HashTable.Values)
			{
				if (value.Value != null)
				{
					ICachedObject majorVersion = value.Value.MajorVersion;
					if (majorVersion != null)
					{
						xmlWriter.WriteStartElement("CacheEntry");
						xmlWriter.WriteElementString("Type", majorVersion.Type.ToString());
						xmlWriter.WriteElementString("Version", "major");
						xmlWriter.WriteElementString("Url", majorVersion.Url);
						xmlWriter.WriteElementString("Title", majorVersion.Title);
						xmlWriter.WriteElementString("CacheCount", value.Count.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteElementString("ScopeId", majorVersion.ScopeId.ToString());
						xmlWriter.WriteElementString("ParentId", majorVersion.ParentID);
						xmlWriter.WriteElementString("UniqueId", majorVersion.UniqueId.ToString());
						xmlWriter.WriteElementString("CreatedDate", majorVersion.CreatedDate.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteElementString("LastModifiedDate", majorVersion.LastModifiedDate.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteElementString("EstimatedSize", majorVersion.EstimatedSize.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteEndElement();
					}
					majorVersion = value.Value.MinorVersion;
					if (majorVersion != null)
					{
						xmlWriter.WriteStartElement("CacheEntry");
						xmlWriter.WriteElementString("Type", majorVersion.Type.ToString());
						xmlWriter.WriteElementString("Version", "minor");
						xmlWriter.WriteElementString("Url", majorVersion.Url);
						xmlWriter.WriteElementString("Title", majorVersion.Title);
						xmlWriter.WriteElementString("CacheCount", value.Count.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteElementString("ScopeId", majorVersion.ScopeId.ToString());
						xmlWriter.WriteElementString("ParentId", majorVersion.ParentID);
						xmlWriter.WriteElementString("UniqueId", majorVersion.UniqueId.ToString());
						xmlWriter.WriteElementString("CreatedDate", majorVersion.CreatedDate.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteElementString("LastModifiedDate", majorVersion.LastModifiedDate.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteElementString("EstimatedSize", majorVersion.EstimatedSize.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteEndElement();
					}
				}
				else
				{
					xmlWriter.WriteStartElement("NullCacheEntry");
					xmlWriter.WriteElementString("Url", value.Key);
					xmlWriter.WriteEndElement();
				}
			}
		}
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndDocument();
		xmlWriter.Flush();
		xmlWriter.Close();
	}

	private CachedObjectWrapper GetValueUsingUpperCaseSetting(string key)
	{
		return base[key];
	}

	private static CachedObjectWrapper GetValueFromCacheOrContext(string key, Func<string, CachedObjectWrapper> cacheMethod)
	{
		CachedObjectWrapper cachedObjectWrapper = cacheMethod(key);
		if (cachedObjectWrapper == null && HttpContext.Current != null && HttpContext.Current.Items["__RequestSpecificObjectCache"] is StringObjectCache<CachedObjectWrapper> stringObjectCache)
		{
			cachedObjectWrapper = stringObjectCache[key];
		}
		return cachedObjectWrapper;
	}

	public override CachedObjectWrapper GetValueDontUpperCase(string key)
	{
		return GetValueFromCacheOrContext(key, base.GetValueDontUpperCase);
	}

	public void AdjustEstimatedCacheSize(long change)
	{
		checked
		{
			estimatedCacheSize += change;
			CacheManager.AdjustEstimatedCacheSize(change);
		}
	}

	protected override void TrimmingNotification(CacheEntry<string, CachedObjectWrapper> entry)
	{
		base.TrimmingNotification(entry);
		if (entry != null && entry.Value != null)
		{
			AdjustEstimatedCacheSize(checked(entry.Value.EstimatedSize * -1));
		}
	}

	public void FlushItem(string id)
	{
		RemoveKey(id);
		if (HttpContext.Current != null && HttpContext.Current.Items["__RequestSpecificObjectCache"] is StringObjectCache<CachedObjectWrapper> stringObjectCache)
		{
			stringObjectCache.RemoveKey(id);
		}
	}

	public void RegisterWebDependency(ICachedObject cachedObject)
	{
		using (AcquireWriterLock())
		{
			WebDependencyInfo value = null;
			if (!webDependencyInfosByWebId.TryGetValue(cachedObject.WebId, out value))
			{
				value = new WebDependencyInfo(cachedObject.WebId, cachedObject.AreaId);
				webDependencyInfosByWebId.Add(cachedObject.WebId, value);
			}
			List<string> dependentObjectIds = value.DependentObjectIds;
			int num = dependentObjectIds.BinarySearch(cachedObject.ID, StringComparer.Ordinal);
			if (num < 0)
			{
				dependentObjectIds.Insert(~num, cachedObject.ID);
			}
		}
	}

	internal string TryGetAreaIdFromWebId(Guid webId)
	{
		using (AcquireReaderLock())
		{
			WebDependencyInfo value = null;
			if (!webDependencyInfosByWebId.TryGetValue(webId, out value))
			{
				return null;
			}
			return value.AreaId;
		}
	}

	internal void InvalidateDependencesOnWebInner(Guid webId)
	{
		using (AcquireWriterLock())
		{
			WebDependencyInfo value = null;
			if (!webDependencyInfosByWebId.TryGetValue(webId, out value))
			{
				return;
			}
			foreach (string dependentObjectId in value.DependentObjectIds)
			{
				RemoveKey(dependentObjectId);
			}
			webDependencyInfosByWebId.Remove(webId);
			ULS.SendTraceTag(6369747u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "InvalidateDependencesOnWebInner : Removing web dependecy for web id = '{0}'.", webId);
		}
		TaxonomyNavigation.FlushWebFromCacheWithoutSecurityCheck(subscriptionId, siteId, webId);
	}

	private void RemoveItemFromCache(Guid webId, Guid itemGuid, bool isList)
	{
		ULS.SendTraceTag(6369748u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "RemoveItemFromCache : Removing item from cache. WebId = '{0}', item guid ='{1}' isList = '{2}'.", webId, itemGuid, isList);
		bool flag = !isList;
		bool flag2 = false;
		WebDependencyInfo value = null;
		if (!webDependencyInfosByWebId.TryGetValue(webId, out value))
		{
			return;
		}
		foreach (string dependentObjectId in value.DependentObjectIds)
		{
			CachedObjectWrapper value2 = null;
			if (!TryGetValue(dependentObjectId, out value2))
			{
				continue;
			}
			if (value2.AnyVersion.UniqueId == itemGuid)
			{
				value.DependentObjectIds.Remove(dependentObjectId);
				RemoveKey(dependentObjectId);
				flag2 = true;
				if (flag)
				{
					break;
				}
			}
			if (value2.AnyVersion.UniqueId == webId && !flag)
			{
				if (value2.AnyVersion is CachedArea cachedArea)
				{
					cachedArea.RemoveListsFromWeb();
				}
				flag = true;
				if (flag2)
				{
					break;
				}
			}
		}
	}

	private void InvalidateWebAndDependencies(Guid webId)
	{
		InvalidateWeb(webId, invalidateDependencies: true);
	}

	private void InvalidateWebOnly(Guid webId)
	{
		InvalidateWeb(webId, invalidateDependencies: false);
	}

	private void InvalidateWeb(Guid webId, bool invalidateDependencies)
	{
		if (!CachedObjectFactory.AsyncCacheRefreshEnabled)
		{
			InvalidateDependencesOnWebInner(webId);
			return;
		}
		WebDependencyInfo value = null;
		if (!webDependencyInfosByWebId.TryGetValue(webId, out value))
		{
			return;
		}
		CachedArea cachedArea = null;
		foreach (string dependentObjectId in value.DependentObjectIds)
		{
			CachedObjectWrapper value2 = null;
			if (!TryGetValue(dependentObjectId, out value2) || value2 == null)
			{
				continue;
			}
			ICachedObject anyVersion = value2.AnyVersion;
			if (anyVersion == null)
			{
				continue;
			}
			if (anyVersion.UniqueId == webId)
			{
				cachedArea = anyVersion as CachedArea;
			}
			else
			{
				if (!(anyVersion.WebId == webId))
				{
					continue;
				}
				value2 = this[anyVersion.ParentID];
				if (value2 != null)
				{
					anyVersion = value2.AnyVersion;
					if (anyVersion != null && anyVersion.WebId == webId)
					{
						cachedArea = anyVersion as CachedArea;
					}
				}
			}
		}
		if (cachedArea != null)
		{
			cachedArea.invalidateDependencies = invalidateDependencies;
			ULS.SendTraceTag(6369749u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "InvalidateDependencesOnWeb : Enqueuing web to resync for web id = '{0}' url = '{1}'.", cachedArea.AreaId, cachedArea.Url);
			CachedObjectFactory.EnqueueWebResync(cachedArea);
		}
		else
		{
			InvalidateDependencesOnWebInner(webId);
		}
	}

	internal void UpdateCachedWeb(ICachedArea newArea, List<ICachedObjectWrapper> itemsToAdd, bool invalidateDependencies)
	{
		if (newArea == null)
		{
			return;
		}
		using (AcquireWriterLock())
		{
			if (invalidateDependencies)
			{
				InvalidateDependencesOnWebInner(newArea.UniqueId);
			}
			this[newArea.ID] = new CachedObjectWrapper(newArea);
			if (itemsToAdd == null)
			{
				return;
			}
			foreach (CachedObjectWrapper item in itemsToAdd)
			{
				if (item != null)
				{
					this[item.ID] = item;
				}
			}
		}
	}

	public void HandleChanges(SPChangeCollection changes)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Invalid comparison between Unknown and I4
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Invalid comparison between Unknown and I4
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Invalid comparison between Unknown and I4
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Invalid comparison between Unknown and I4
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Invalid comparison between Unknown and I4
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Invalid comparison between Unknown and I4
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Invalid comparison between Unknown and I4
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Invalid comparison between Unknown and I4
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		using (AcquireWriterLock())
		{
			Dictionary<Guid, ChangeType> dictionary = new Dictionary<Guid, ChangeType>();
			foreach (SPChange item in (SPBaseCollection)changes)
			{
				SPChange val = item;
				SPChangeSite val2 = (SPChangeSite)(object)((val is SPChangeSite) ? val : null);
				if (val2 != null)
				{
					ULS.SendTraceTag(6369750u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Processing change collection, found SPChangeSite with SiteId: {0}, ChangeType {1}, flushing object cache.", ((SPChange)val2).SiteId, ((SPChange)val2).ChangeType);
					Flush();
					return;
				}
				SPChangeFile val3 = (SPChangeFile)(object)((val is SPChangeFile) ? val : null);
				if (val3 != null)
				{
					if (!dictionary.ContainsKey(val3.WebId))
					{
						ULS.SendTraceTag(6369751u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Processing change collection, found SPChangeFile with SiteId: {0}, WebId: {1}, FileId: {2}, ChangeType: {3}, queueing web for invalidation without dependants", ((SPChange)val3).SiteId, val3.WebId, val3.UniqueId, ((SPChange)val3).ChangeType);
						InvalidateWebOnly(val3.WebId);
						dictionary[val3.WebId] = ChangeType.InvalidateCachedArea;
					}
					continue;
				}
				SPChangeFolder val4 = (SPChangeFolder)(object)((val is SPChangeFolder) ? val : null);
				if (val4 != null)
				{
					if (!dictionary.ContainsKey(val4.WebId) || dictionary[val4.WebId] == ChangeType.InvalidateCachedArea)
					{
						ULS.SendTraceTag(6369752u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Processing change collection, found SPChangeFolder with SiteId: {0}, WebId: {1}, FolderId: {2}, ChangeType: {3}, queueing web for invalidation", ((SPChange)val4).SiteId, val4.WebId, val4.UniqueId, ((SPChange)val4).ChangeType);
						InvalidateWebAndDependencies(val4.WebId);
						dictionary[val4.WebId] = ChangeType.InvalidateCachedAreaAndDependants;
					}
					continue;
				}
				SPChangeItem val5 = (SPChangeItem)(object)((val is SPChangeItem) ? val : null);
				if (val5 != null)
				{
					if (!dictionary.ContainsKey(val5.WebId))
					{
						if ((int)((SPChange)val5).ChangeType == 2 || (int)((SPChange)val5).ChangeType == 15)
						{
							if (!dictionary.ContainsKey(val5.WebId))
							{
								ULS.SendTraceTag(6369753u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Processing change collection, found SPChangeItem with SiteId: {0}, WebId: {1}, ListId: {2}, ItemId: {3}, ChangeType: {4}, queueing web for invalidation without dependants", ((SPChange)val5).SiteId, val5.WebId, val5.ListId, val5.UniqueId, ((SPChange)val5).ChangeType);
								InvalidateWebOnly(val5.WebId);
								dictionary[val5.WebId] = ChangeType.InvalidateCachedArea;
							}
						}
						else if (!dictionary.ContainsKey(val5.WebId) || dictionary[val5.WebId] == ChangeType.InvalidateCachedArea)
						{
							ULS.SendTraceTag(6369754u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Processing change collection, found SPChangeItem with SiteId: {0}, WebId: {1}, ListId: {2}, ItemId: {3}, ChangeType: {4}, queueing web for invalidation with dependants", ((SPChange)val5).SiteId, val5.WebId, val5.ListId, val5.UniqueId, ((SPChange)val5).ChangeType);
							InvalidateWebAndDependencies(val5.WebId);
							dictionary[val5.WebId] = ChangeType.InvalidateCachedAreaAndDependants;
						}
					}
					RemoveItemFromCache(val5.WebId, val5.UniqueId, isList: false);
					continue;
				}
				SPChangeView val6 = (SPChangeView)(object)((val is SPChangeView) ? val : null);
				if (val6 != null)
				{
					if (!dictionary.ContainsKey(val6.WebId) || dictionary[val6.WebId] == ChangeType.InvalidateCachedArea)
					{
						ULS.SendTraceTag(6369755u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Processing change collection, found SPChangeView with SiteId: {0}, WebId: {1}, ListId: {2}, ViewId: {3}, ChangeType: {4}, queueing web for invalidation", ((SPChange)val6).SiteId, val6.WebId, val6.ListId, val6.Id, ((SPChange)val6).ChangeType);
						InvalidateWebAndDependencies(val6.WebId);
						dictionary[val6.WebId] = ChangeType.InvalidateCachedAreaAndDependants;
					}
					RemoveItemFromCache(val6.WebId, val6.ListId, isList: true);
					continue;
				}
				SPChangeList val7 = (SPChangeList)(object)((val is SPChangeList) ? val : null);
				if (val7 != null)
				{
					if (!dictionary.ContainsKey(val7.WebId) || dictionary[val7.WebId] == ChangeType.InvalidateCachedArea)
					{
						ULS.SendTraceTag(6369756u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Processing change collection, found SPChangeList with SiteId: {0}, WebId: {1}, ListId: {2}, ChangeType: {3}, queueing web for invalidation", ((SPChange)val7).SiteId, val7.WebId, val7.Id, ((SPChange)val7).ChangeType);
						InvalidateWebAndDependencies(val7.WebId);
						dictionary[val7.WebId] = ChangeType.InvalidateCachedAreaAndDependants;
					}
					RemoveItemFromCache(val7.WebId, val7.Id, isList: true);
					continue;
				}
				SPChangeWeb val8 = (SPChangeWeb)(object)((val is SPChangeWeb) ? val : null);
				if (val8 != null)
				{
					if (((int)((SPChange)val8).ChangeType == 3 || (int)((SPChange)val8).ChangeType == 4 || (int)((SPChange)val8).ChangeType == 11 || (int)((SPChange)val8).ChangeType == 12) && (!dictionary.ContainsKey(val8.Id) || dictionary[val8.Id] == ChangeType.InvalidateCachedArea))
					{
						ULS.SendTraceTag(6369757u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Processing change collection, found SPChangeWeb with SiteId: {0}, WebId: {1}, ChangeType: {2}. invalidating web", ((SPChange)val8).SiteId, val8.Id, ((SPChange)val8).ChangeType);
						InvalidateWebAndDependencies(val8.Id);
						dictionary[val8.Id] = ChangeType.InvalidateCachedAreaAndDependants;
					}
					else if ((int)((SPChange)val8).ChangeType == 1)
					{
						ULS.SendTraceTag(6369758u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Processing change collection, found SPChangeWeb with SiteId: {0}, WebId: {1}, ChangeType: {2}, doing selective update.", ((SPChange)val8).SiteId, val8.Id, ((SPChange)val8).ChangeType);
						HandleWebAdd(val8);
					}
					else if ((int)((SPChange)val8).ChangeType == 16)
					{
						ULS.SendTraceTag(6369759u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Processing change collection, found SPChangeWeb with SiteId: {0}, WebId: {1}, ChangeType: {2}, invalidating web.", ((SPChange)val8).SiteId, val8.Id, ((SPChange)val8).ChangeType);
						InvalidateDependencesOnWebInner(val8.Id);
						dictionary[val8.Id] = ChangeType.InvalidateCachedAreaAndDependants;
					}
					else if (!dictionary.ContainsKey(val8.Id) || dictionary[val8.Id] == ChangeType.InvalidateCachedArea)
					{
						ULS.SendTraceTag(6369760u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Processing change collection, found SPChangeWeb with SiteId: {0}, WebId: {1}, ChangeType: {2}, queueing web for invalidation.", ((SPChange)val8).SiteId, val8.Id, ((SPChange)val8).ChangeType);
						InvalidateWebAndDependencies(val8.Id);
						dictionary[val8.Id] = ChangeType.InvalidateCachedAreaAndDependants;
					}
				}
			}
		}
		ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceCache_Count, CacheSize);
	}

	private void HandleWebAdd(SPChangeWeb web)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (web == null)
		{
			return;
		}
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Expected O, but got Unknown
				SPSite val2 = new SPSite(((SPChange)web).SiteId);
				try
				{
					SPWeb val3 = val2.OpenWeb(web.Id);
					InvalidateWebAndDependencies(val3.ParentWebId);
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(6369761u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Got notification of new web with ID: {0} but it failed to open; was likely deleted.", web.Id);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			};
		}
		SPSecurity.RunWithElevatedPrivileges(val);
	}

	public override void Flush()
	{
		Flush(logFlush: true);
	}

	public void Flush(bool logFlush)
	{
		using (AcquireWriterLock())
		{
			webDependencyInfosByWebId.Clear();
			base.Flush();
			Interlocked.Increment(ref flushCount);
			AdjustEstimatedCacheSize(checked(estimatedCacheSize * -1));
			estimatedCacheSize = 0L;
			ULS.SendTraceTag(6369762u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Flushing object cache for site collection: {0}, stack trace:\n{1}", base.Name, new StackTrace().ToString());
			if (logFlush)
			{
				ULSEvent.eventCmsFlushingObjectCache_s.Send(base.Name);
			}
		}
	}
}

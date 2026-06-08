using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class QueryParameterCache : IDisposable
{
	internal class QueryParameterCachePayload
	{
		internal List<string> QueryParameterList { get; private set; }

		internal bool DisableInheritance { get; private set; }

		public QueryParameterCachePayload()
		{
			QueryParameterList = new List<string>();
		}

		internal QueryParameterCachePayload(IEnumerable<string> queryParameterList, bool disableInheritance)
		{
			QueryParameterList = new List<string>(queryParameterList);
			DisableInheritance = disableInheritance;
		}
	}

	private const int UpdateQueryParametersIntervalSeconds = 300;

	private const int NumOwnersUpdateBatch = 200;

	private const int LogQueryParameterCacheStatisticsIntervalSeconds = 3600;

	private SearchServiceApplicationProxy _ssaProxy;

	private LevelledCacheForOwner<QueryParameterCachePayload> _queryParameterLevelledCache;

	private ConcurrentDictionary<Guid, DateTime> _cachedOwners;

	private Timer _updateQueryParametersTimer;

	private object _updateQueryParametersLock = new object();

	private int _updatingQueryParameters;

	private DateTime _lastUpdateTime = DateTime.MinValue;

	private Timer _logQueryParameterCacheStatisticsTimer;

	private ConcurrentDictionary<string, int> _updateCountsPerMethod;

	private int _totalUpdateCounts;

	private int _loggingStatistics;

	private int _maxLogMessageSize = 1024;

	private DateTime _countStartTime = DateTime.UtcNow;

	internal QueryParameterCache(SearchServiceApplicationProxy proxy)
	{
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("proxy");
		}
		_ssaProxy = proxy;
		_queryParameterLevelledCache = new LevelledCacheForOwner<QueryParameterCachePayload>();
		_cachedOwners = new ConcurrentDictionary<Guid, DateTime>();
		_updateCountsPerMethod = new ConcurrentDictionary<string, int>();
		_updateQueryParametersTimer = new Timer(Refresh, null, 0, 300000);
		_logQueryParameterCacheStatisticsTimer = new Timer(LogQueryParameterCacheStatistics, null, 0, 3600000);
	}

	internal IEnumerable<string> GetQueryParameters(QueryProperties properties)
	{
		return GetQueryParameters(properties.PartitionId.Equals(Guid.Empty) ? SearchObjectOwner.DefaultTenantId : properties.PartitionId, SearchObjectOwner.LocalSPFarmId, properties.SiteId, properties.WebId);
	}

	internal IEnumerable<string> GetQueryParameters(Guid tenantId, Guid farmId, Guid siteId, Guid webId)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		List<QueryParameterCachePayload> payloads = null;
		try
		{
			if (!_queryParameterLevelledCache.Find(tenantId, siteId, webId, out payloads, out var numFoundLevels) && numFoundLevels < 4)
			{
				ULS.SendTraceTag(2389894u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryParameterCache - QueryParameters not found in cache for tenant {0}, farm {1}, site {2}, web {3}", tenantId, farmId, siteId, webId);
				SearchObjectOwner owner = new SearchObjectOwner(webId, siteId, tenantId, farmId);
				SearchObjectFilter filter = new SearchObjectFilter(owner);
				List<QueryParameterSpecification> queryParameterSpecifications = null;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					queryParameterSpecifications = _ssaProxy.GetQueryParameterSpecification(filter);
				});
				payloads = new List<QueryParameterCachePayload>();
				foreach (QueryParameterSpecification item in queryParameterSpecifications)
				{
					if (!item.IsDeleted)
					{
						payloads.Add(new QueryParameterCachePayload(item.Parameters, item.Owner.DisableInheritance));
					}
					if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSRemoveSecureStoreProxy))
					{
						continue;
					}
					string text = "Following parameter specifications - ";
					foreach (string parameter in item.Parameters)
					{
						text = text + parameter + " ";
					}
					ULS.SendTraceTag(output: "QueryParameterCache - " + (item.IsDeleted ? (text + " - were NOT added to payloads because specification IsDeleted") : (text + "- were added to payloads")), tagID: 36312268u, categoryID: ULSCat.msoulscat_SEARCH_Query, level: ULSTraceLevel.Medium);
				}
				AddToInternalCache(tenantId, siteId, webId, queryParameterSpecifications);
			}
			else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSRemoveSecureStoreProxy))
			{
				ULS.SendTraceTag(36312269u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryParameterCache - QueryParameters found in cache for tenant {0}, farm {1}, site {2}, web {3}", tenantId, farmId, siteId, webId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2389895u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryParameterCache::GetQueryParameters exception: {0}", ex.ToString());
		}
		return GetDistinctQueryParameters(payloads);
	}

	internal void TriggerRefreshIfNeeded(Dictionary<string, string> ownersToRefresh)
	{
		try
		{
			List<Guid> list = new List<Guid>();
			foreach (KeyValuePair<string, string> item in ownersToRefresh)
			{
				DateTime dateTime = DateTime.Parse(item.Value);
				Guid guid = Guid.Parse(item.Key);
				if (dateTime != DateTime.MinValue && (dateTime > _lastUpdateTime || !_cachedOwners.ContainsKey(guid)))
				{
					list.Add(guid);
				}
			}
			if (list.Count() > 0 && _updatingQueryParameters == 0)
			{
				ThreadPool.QueueUserWorkItem(UpdateQueryParametersForOwners, list);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2389896u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryParameterCache::TriggerRefreshIfNeeded exception: {0}", ex.ToString());
		}
	}

	protected void Refresh(object state)
	{
		if (Interlocked.CompareExchange(ref _updatingQueryParameters, 1, 0) == 1)
		{
			return;
		}
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			List<Guid> list = _cachedOwners.Keys.ToList();
			if (list.Count == 0)
			{
				return;
			}
			int num = list.Count();
			if (num <= 200)
			{
				UpdateQueryParametersForOwners(list);
				_updateCountsPerMethod.AddOrUpdate("Refresh_Once", 1, (string key, int oldValue) => oldValue + 1);
			}
			else
			{
				int num2 = 0;
				int num3 = num;
				while (num3 > 0)
				{
					int num4 = ((num3 < 200) ? num3 : 200);
					List<Guid> range = list.GetRange(num2, num4);
					UpdateQueryParametersForOwners(range);
					_updateCountsPerMethod.AddOrUpdate("Refresh_Batch", 1, (string key, int oldValue) => oldValue + 1);
					num3 -= num4;
					num2 += num4;
				}
			}
			_lastUpdateTime = utcNow;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2389897u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryParameterCache::Refresh. Error when updating query parameters: {0}", ex.ToString());
		}
		finally
		{
			Interlocked.Exchange(ref _updatingQueryParameters, 0);
		}
	}

	protected void UpdateQueryParametersForOwners(object o)
	{
		if (Interlocked.CompareExchange(ref _updatingQueryParameters, 1, 0) == 1)
		{
			return;
		}
		try
		{
			if (o is List<Guid> ownerIds)
			{
				UpdateQueryParametersForOwners(ownerIds);
				_lastUpdateTime = DateTime.UtcNow;
				_updateCountsPerMethod.AddOrUpdate("TriggerRefreshIfNeeded", 1, (string key, int oldValue) => oldValue + 1);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2389899u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryParameterCache::UpdateQueryParametersForOwners. Error when updating query parameters: {0}", ex.ToString());
		}
		finally
		{
			Interlocked.Exchange(ref _updatingQueryParameters, 0);
		}
	}

	protected void UpdateQueryParametersForOwners(List<Guid> ownerIds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		List<QueryParameterSpecification> queryParameterSpecifications = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			queryParameterSpecifications = _ssaProxy.GetUpdatedQueryParameterSpecifications(ownerIds, _lastUpdateTime);
		});
		UpdateInternalCache(queryParameterSpecifications);
	}

	protected void AddToInternalCache(Guid tenantId, Guid siteId, Guid webId, List<QueryParameterSpecification> queryParameterSpecifications)
	{
		QueryParameterCachePayload[] array = new QueryParameterCachePayload[4];
		QueryParameterCachePayload[] array2 = array;
		foreach (QueryParameterSpecification specification in queryParameterSpecifications)
		{
			SearchObjectOwner owner = specification.Owner;
			if (owner != null)
			{
				if (!specification.IsDeleted)
				{
					array2[_queryParameterLevelledCache.CacheIndex(owner.Level)] = new QueryParameterCachePayload(specification.Parameters, specification.Owner.DisableInheritance);
					_cachedOwners.AddOrUpdate(specification.Owner.DatabaseId, specification.LastModified, (Guid key, DateTime oldValue) => specification.LastModified);
				}
			}
			else
			{
				ULS.SendTraceTag(2389900u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryParameterCache::AddToInternalCache - Null owner");
			}
		}
		List<QueryParameterCachePayload> payloads = array2.ToList();
		_queryParameterLevelledCache.Add(tenantId, siteId, webId, payloads);
	}

	protected void UpdateInternalCache(List<QueryParameterSpecification> queryParameterSpecifications)
	{
		foreach (QueryParameterSpecification specification in queryParameterSpecifications)
		{
			SearchObjectOwner owner = specification.Owner;
			if (owner != null)
			{
				ULS.SendTraceTag(2389901u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryParameterCache - Updating cache for tenant {0}, farm {1}, site {2}, web {3}", owner.SPSiteSubscriptionId, owner.SPFarmId, owner.SPSiteId, owner.SPWebId);
				int numLevels = _queryParameterLevelledCache.CacheTreeDepth(owner.Level);
				QueryParameterCachePayload payload = null;
				QueryParameterCachePayload queryParameterCachePayload = new QueryParameterCachePayload(specification.Parameters, specification.Owner.DisableInheritance);
				if (specification.IsDeleted)
				{
					if (!_queryParameterLevelledCache.Find(owner, numLevels, out payload) || _queryParameterLevelledCache.Delete(owner, numLevels, deleteChildren: false))
					{
						_cachedOwners.TryRemove(specification.Owner.DatabaseId, out var _);
					}
					continue;
				}
				_cachedOwners.AddOrUpdate(specification.Owner.DatabaseId, specification.LastModified, (Guid key, DateTime oldValue) => specification.LastModified);
				if (_queryParameterLevelledCache.Find(owner, numLevels, out payload))
				{
					_queryParameterLevelledCache.Update(owner, numLevels, queryParameterCachePayload);
					continue;
				}
				QueryParameterCachePayload[] array = new QueryParameterCachePayload[4];
				QueryParameterCachePayload[] array2 = array;
				array2[_queryParameterLevelledCache.CacheIndex(owner.Level)] = queryParameterCachePayload;
				List<QueryParameterCachePayload> payloads = array2.ToList();
				_queryParameterLevelledCache.Add(owner, payloads);
			}
			else
			{
				ULS.SendTraceTag(2389902u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "QueryParameterCache::UpdateInternalCache - Null owner");
			}
		}
	}

	protected IEnumerable<string> GetDistinctQueryParameters(List<QueryParameterCachePayload> queryParameterPayloadList)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (queryParameterPayloadList == null)
		{
			return hashSet;
		}
		QueryParameterCachePayload queryParameterCachePayload = queryParameterPayloadList.Where((QueryParameterCachePayload payload) => payload?.DisableInheritance ?? false).FirstOrDefault();
		if (queryParameterCachePayload != null)
		{
			queryParameterPayloadList = new List<QueryParameterCachePayload>();
			queryParameterPayloadList.Add(queryParameterCachePayload);
		}
		foreach (QueryParameterCachePayload queryParameterPayload in queryParameterPayloadList)
		{
			if (queryParameterPayload == null)
			{
				continue;
			}
			foreach (string queryParameter in queryParameterPayload.QueryParameterList)
			{
				hashSet.Add(queryParameter);
			}
		}
		return hashSet;
	}

	private void LogQueryParameterCacheStatistics(object state)
	{
		if (Interlocked.CompareExchange(ref _loggingStatistics, 1, 0) == 1)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string empty = string.Empty;
		stringBuilder.AppendFormat("LogQueryParameterCacheStatistics - _cachedOwners size: {0}. ", _cachedOwners.Count);
		foreach (KeyValuePair<Guid, DateTime> cachedOwner in _cachedOwners)
		{
			stringBuilder.AppendFormat("OwnerId: {0}, LastModifiedTime: {1}, LastUpdateTime: {2}; ", cachedOwner.Key, cachedOwner.Value, _lastUpdateTime.ToString());
		}
		empty = stringBuilder.ToString();
		ULS.SendTraceTag(17944655u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, empty.Substring(0, Math.Min(_maxLogMessageSize, empty.Length)));
		stringBuilder.Clear();
		stringBuilder.AppendFormat("LogQueryParameterCacheStatistics - sproc trigger count since {0}: ", _countStartTime.ToString());
		foreach (KeyValuePair<string, int> item in _updateCountsPerMethod)
		{
			stringBuilder.AppendFormat("sproc triggered {0} times from {1} method; ", item.Value, item.Key);
			_totalUpdateCounts += item.Value;
		}
		stringBuilder.AppendFormat("Total count {0}.", _totalUpdateCounts);
		ULS.SendTraceTag(17944656u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, stringBuilder.ToString());
		_totalUpdateCounts = 0;
		Interlocked.Exchange(ref _loggingStatistics, 0);
	}

	public void Dispose()
	{
		if (_updateQueryParametersTimer != null)
		{
			_updateQueryParametersTimer.Dispose();
			_updateQueryParametersTimer = null;
		}
		if (_logQueryParameterCacheStatisticsTimer != null)
		{
			_logQueryParameterCacheStatisticsTimer.Dispose();
			_logQueryParameterCacheStatisticsTimer = null;
		}
	}
}

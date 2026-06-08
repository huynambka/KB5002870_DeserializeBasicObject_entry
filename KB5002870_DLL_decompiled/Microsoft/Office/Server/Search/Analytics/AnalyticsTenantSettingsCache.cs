using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class AnalyticsTenantSettingsCache
{
	private static readonly TimeSpan CacheTimeout = new TimeSpan(3, 0, 0);

	private SearchServiceApplication _SearchApp;

	private SearchServiceApplicationProxy _SearchAppProxy;

	private bool _asynchronous;

	private int _successfulRefreshAll;

	private SPAsyncCache<Guid, AnalyticsTenantConfig> _analyticsTenantSettingsCache;

	public AnalyticsTenantConfig this[Guid tenantId]
	{
		get
		{
			if (tenantId == SPServiceApplicationUtilities.DefaultPartitionId)
			{
				tenantId = Guid.Empty;
			}
			return _analyticsTenantSettingsCache[tenantId];
		}
	}

	public bool PreFetchSucceeded => _successfulRefreshAll != 0;

	private bool AccessingRemoteFarm => (SPPersistedObject)null != (SPPersistedObject)(object)_SearchAppProxy;

	internal AnalyticsTenantSettingsCache(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApp");
		}
		_SearchApp = searchApp;
		_asynchronous = false;
		InitializeAsyncCache();
	}

	internal AnalyticsTenantSettingsCache(SearchServiceApplicationProxy searchAppProxy, bool asynchronous)
	{
		if ((SPPersistedObject)(object)searchAppProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchAppProxy");
		}
		_SearchAppProxy = searchAppProxy;
		_asynchronous = asynchronous;
		InitializeAsyncCache();
	}

	private void InitializeAsyncCache()
	{
		_analyticsTenantSettingsCache = new SPAsyncCache<Guid, AnalyticsTenantConfig>("AnalyticsTenantSettings Cache", FetchTenantConfig, FetchAllTenantConfigs);
		_analyticsTenantSettingsCache.CacheDuration = CacheTimeout;
		_analyticsTenantSettingsCache.PreFetch(_asynchronous);
	}

	private AnalyticsTenantConfig FetchTenantConfig(Guid tenantId)
	{
		if (!_asynchronous)
		{
			ULS.SendTraceTag(1456274u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "No-op fetching AnalyticsTenantConfig for {0}. We'll defer to the periodic fetch-all.", tenantId);
			return null;
		}
		try
		{
			if (AccessingRemoteFarm)
			{
				return AnalyticsTenantConfigCollection.GetRemote(_SearchAppProxy, tenantId);
			}
			return AnalyticsTenantConfigCollection.GetLocal(_SearchApp, tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1388881u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Exception while fetching AnalyticsTenantConfig for {0}.\n{1}", tenantId, ex.ToString());
		}
		return null;
	}

	private IEnumerator<KeyValuePair<Guid, AnalyticsTenantConfig>> FetchAllTenantConfigs()
	{
		try
		{
			AnalyticsTenantConfigCollection analyticsTenantConfigCollection = null;
			analyticsTenantConfigCollection = ((!AccessingRemoteFarm) ? AnalyticsTenantConfigCollection.GetLocal(_SearchApp) : AnalyticsTenantConfigCollection.GetRemote(_SearchAppProxy));
			Interlocked.CompareExchange(ref _successfulRefreshAll, 1, 0);
			return ((IEnumerable<KeyValuePair<Guid, AnalyticsTenantConfig>>)analyticsTenantConfigCollection).GetEnumerator();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1345753u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Exception while fetching all AnalyticsTenantConfigs. StackTrace: {0}", ex.ToString());
		}
		return null;
	}
}

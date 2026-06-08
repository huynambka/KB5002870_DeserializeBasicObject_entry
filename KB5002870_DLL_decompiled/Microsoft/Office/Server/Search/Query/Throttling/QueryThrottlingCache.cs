using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.SearchSettings;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM.Query;
using Microsoft.Office.Server.Search.SearchSettings.Utilities;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingCache
{
	private Guid m_searchApplicationId;

	private ConcurrentDictionary<Guid, ConcurrentDictionary<int, QueryThrottlingTier>> m_tierMapping = new ConcurrentDictionary<Guid, ConcurrentDictionary<int, QueryThrottlingTier>>();

	private ConcurrentDictionary<Guid, ConcurrentDictionary<string, int>> m_settingMapping = new ConcurrentDictionary<Guid, ConcurrentDictionary<string, int>>();

	private object m_blockRuleLock = new object();

	private IList<QueryExclusionRule[]> m_blockRuleMapping = new List<QueryExclusionRule[]>();

	private DateTime m_lastRefreshTime = DateTime.MinValue;

	private int m_isRefreshing;

	internal Func<Guid, IQueryThrottlingCache> GetSearchSettingsConfiguration { get; private set; }

	internal QueryThrottlingCache(Guid searchApplicationId)
		: this(searchApplicationId, GetQueryThrottlingOperations)
	{
	}

	internal QueryThrottlingCache(Guid searchApplicationId, Func<Guid, IQueryThrottlingCache> getSearchSettingsConfiguration)
	{
		m_searchApplicationId = searchApplicationId;
		GetSearchSettingsConfiguration = getSearchSettingsConfiguration;
		UpdateMapping();
	}

	internal IList<QueryExclusionRule[]> GetQueryThrottlingBlockRules()
	{
		return m_blockRuleMapping;
	}

	internal bool GetTier(Guid tenantId, string clientType, out QueryThrottlingTier tier)
	{
		return GetTier(tenantId, SearchServiceApplication.GetApplication(m_searchApplicationId).GetClientTypeId(clientType), out tier);
	}

	public int GetQueryThrottlingLatencyGoal(Guid tenantId)
	{
		return GetThrottlingSettingValue(tenantId, "LatencyGoal");
	}

	public int GetQueryThrottlingLatencyMultiplier(QueryThrottlingTier tier, Guid tenantId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return GetThrottlingSettingValue(tenantId, ThrottlingDatabaseConstants.GetLatencyMultiplierSettingName(tier));
	}

	public int GetCPUQueryThrottlingThreshold()
	{
		return GetThrottlingSettingValue(SearchObjectOwner.DefaultTenantId, "CpuThreshold");
	}

	public int GetLoadBasedQueryThrottlingThreshold()
	{
		return GetThrottlingSettingValue(SearchObjectOwner.DefaultTenantId, "LoadThreshold");
	}

	public HashSet<Guid> GetQueryThrottlingLatencyTenants()
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (Guid key in m_settingMapping.Keys)
		{
			hashSet.Add(key);
		}
		return hashSet;
	}

	private bool GetTier(Guid tenantId, int clientTypeId, out QueryThrottlingTier tier)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected I4, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected I4, but got Unknown
		ConcurrentDictionary<int, QueryThrottlingTier> value = null;
		tier = (QueryThrottlingTier)(int)QueryThrottlingConstants.DefaultThrottlingTier;
		if (clientTypeId < 0)
		{
			return false;
		}
		if (m_tierMapping.TryGetValue(tenantId, out value) && value.TryGetValue(clientTypeId, out tier))
		{
			return true;
		}
		if (m_tierMapping.TryGetValue(QueryThrottlingConstants.GenericTenantId, out value))
		{
			if (value.TryGetValue(clientTypeId, out tier))
			{
				return true;
			}
		}
		else
		{
			ULS.SendTraceTag(1978514u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Throttling tier mapping is not initialized with mappings for the generic tenant");
		}
		tier = (QueryThrottlingTier)(int)QueryThrottlingConstants.DefaultThrottlingTier;
		return false;
	}

	private int GetThrottlingSettingValue(Guid tenantId, string settingName)
	{
		int value = -1;
		ConcurrentDictionary<string, int> value2 = null;
		if (!m_settingMapping.TryGetValue(tenantId, out value2))
		{
			m_settingMapping.TryGetValue(SearchObjectOwner.DefaultTenantId, out value2);
		}
		if (value2 != null)
		{
			value2.TryGetValue(settingName, out value);
		}
		else
		{
			ULS.SendTraceTag(1978515u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Couldn't find setting {0} for default tenant", settingName);
		}
		return value;
	}

	internal void UpdateMapping()
	{
		if (Interlocked.CompareExchange(ref m_isRefreshing, 1, 0) == 1)
		{
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		try
		{
			IQueryThrottlingCache val = GetSearchSettingsConfiguration(m_searchApplicationId);
			val.QueryThrottlingCacheMappingUpdate(m_lastRefreshTime, ref m_tierMapping, ref m_settingMapping, ref m_blockRuleLock, ref m_blockRuleMapping);
			m_lastRefreshTime = utcNow;
		}
		finally
		{
			Interlocked.Exchange(ref m_isRefreshing, 0);
		}
	}

	private static IQueryThrottlingCache GetQueryThrottlingOperations(Guid ssaId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		SearchServiceApplication application = SearchServiceApplication.GetApplication(ssaId);
		DataVerification.ThrowIfNull((object)application, "SearchServiceApplication");
		if (FlightHelper.IsAccessorEnabled<QueryThrottlingSettings>())
		{
			return (IQueryThrottlingCache)(object)SearchSettingsAccessor.GetSearchSettingsConfiguration<QueryThrottlingSettings>((ISearchServiceApplicationAccessor)new SearchServiceApplicationAccessor(application));
		}
		return (IQueryThrottlingCache)new QueryThrottlingDatabaseManager(application);
	}
}

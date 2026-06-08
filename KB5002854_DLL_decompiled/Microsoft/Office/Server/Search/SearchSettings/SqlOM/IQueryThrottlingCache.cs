using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query.Throttling;

namespace Microsoft.Office.Server.Search.SearchSettings.SqlOM;

public interface IQueryThrottlingCache
{
	void QueryThrottlingCacheMappingUpdate(DateTime m_lastRefreshTime, ref ConcurrentDictionary<Guid, ConcurrentDictionary<int, QueryThrottlingTier>> m_tierMapping, ref ConcurrentDictionary<Guid, ConcurrentDictionary<string, int>> m_settingMapping, ref object cacheLock, ref IList<QueryExclusionRule[]> m_blockRuleMapping);
}

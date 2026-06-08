using System.Collections;
using System.Collections.Concurrent;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QPPerformanceCounterCollection : IEnumerable
{
	private ConcurrentDictionary<string, QPPerformanceCounterCollector> m_performanceCounters = new ConcurrentDictionary<string, QPPerformanceCounterCollector>();

	private IQueryThrottlingService m_queryThrottlingService;

	internal QPPerformanceCounterCollection(IQueryThrottlingService queryThrottlingService)
	{
		m_queryThrottlingService = queryThrottlingService;
	}

	internal void AddCounter(QPPerformanceCounterDefinition counter)
	{
		ULS.SendTraceTag(1439258u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "QPPerformanceCounterCollection::AddCounter {0}", counter.FullPath);
		if (!m_performanceCounters.TryGetValue(counter.FullPath, out var value))
		{
			value = m_performanceCounters.GetOrAdd(counter.FullPath, new QPPerformanceCounterCollector(counter, m_queryThrottlingService));
			value.AddReference();
		}
	}

	internal void RemoveCounter(QPPerformanceCounterDefinition counter)
	{
		ULS.SendTraceTag(1439259u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "QPPerformanceCounterCollection::RemoveCounter {0}", counter.FullPath);
		string fullPath = counter.FullPath;
		if (m_performanceCounters.TryRemove(fullPath, out var value) && value.RemoveReference() == 0)
		{
			value.Dispose();
			value = null;
		}
	}

	public IEnumerator GetEnumerator()
	{
		return m_performanceCounters.Values.GetEnumerator();
	}
}

using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal class AnalyticsDataQueueCollection
{
	private Dictionary<Guid, AnalyticsDataQueue> analyticsDataQueues;

	private static int m_maxBatchSize;

	internal AnalyticsDataQueueCollection(int maxBatchSize)
	{
		m_maxBatchSize = maxBatchSize;
		analyticsDataQueues = new Dictionary<Guid, AnalyticsDataQueue>();
	}

	internal void AddRawStoreEntry(AnalyticsUsageEvent entry, SearchServiceApplicationProxy proxy)
	{
		if (entry == null)
		{
			throw new ArgumentNullException("entry");
		}
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("proxy");
		}
		if (!analyticsDataQueues.TryGetValue(entry.WebApplicationId, out var value))
		{
			value = new AnalyticsDataQueue(proxy, m_maxBatchSize);
			analyticsDataQueues.Add(entry.WebApplicationId, value);
		}
		value.AddRawEventStoreEntry(entry);
	}

	internal void ClearCollection()
	{
		foreach (AnalyticsDataQueue value in analyticsDataQueues.Values)
		{
			value.FlushQueue();
		}
		analyticsDataQueues.Clear();
	}
}

using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal class AnalyticsDataQueue
{
	private SearchServiceApplicationProxy m_proxy;

	private List<AnalyticsUsageEvent> m_entriesList;

	private int m_maxBatchSize;

	internal AnalyticsDataQueue(SearchServiceApplicationProxy proxy, int maxBatchSize)
	{
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("proxy");
		}
		m_proxy = proxy;
		m_maxBatchSize = maxBatchSize;
		m_entriesList = new List<AnalyticsUsageEvent>(maxBatchSize);
	}

	internal void AddRawEventStoreEntry(AnalyticsUsageEvent entry)
	{
		m_entriesList.Add(entry);
		if (m_entriesList.Count >= m_maxBatchSize)
		{
			FlushQueue();
		}
	}

	internal void FlushQueue()
	{
		if (m_entriesList != null && m_entriesList.Count > 0)
		{
			try
			{
				ULS.SendTraceTag(99530u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsDataQueue: Flushing queue...");
				m_proxy.SendAnalyticsUsageEvents((IList<AnalyticsUsageEvent>)m_entriesList);
				m_entriesList.Clear();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1913984u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "AnalyticsDataQueue: Fail to send the usage events to the SSA. {0}", ex.Message);
				throw;
			}
		}
	}
}

using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPResourceTallyCache<TKey>
{
	private int m_slots;

	private SPLongTickTimer m_timer;

	private SPResourceTallyCalculator<TKey> m_tallyCalculator;

	private SPAgeOutCache<TKey, IEnumerable<SPResourceTally>> m_innerCache;

	private SPResourceTallyDistributedCacheWrapper m_distributedCacheWrapper;

	internal SPResourceTallyCache(SPResourceTallyCalculator<TKey> tallyCalculator, int slots, SPLongTickTimer timer, IEqualityComparer<TKey> comparer)
	{
		m_slots = slots;
		m_timer = timer;
		m_tallyCalculator = tallyCalculator;
		m_innerCache = new SPAgeOutCache<TKey, IEnumerable<SPResourceTally>>(RecordFactory, timer.Multiply(slots), comparer);
		m_distributedCacheWrapper = new SPResourceTallyDistributedCacheWrapper(TimeSpan.FromTicks(slots * timer.TicksPerLongTick));
	}

	internal SPResourceTallyDistributedCache GetDistributedCache(SPResourceTallyType tallyType, SPResourceKind kind, string identity)
	{
		return new SPResourceTallyDistributedCache(m_distributedCacheWrapper, tallyType, kind, identity);
	}

	protected IEnumerable<SPResourceTally> RecordFactory(TKey key)
	{
		List<SPResourceTally> list = new List<SPResourceTally>();
		for (SPResourceKind sPResourceKind = SPResourceKind.SqlReads; sPResourceKind < SPResourceKind.Last; sPResourceKind++)
		{
			SPResourceTally sPResourceTally = m_tallyCalculator(key, sPResourceKind, m_slots, m_timer);
			if (sPResourceTally != null)
			{
				list.Add(sPResourceTally);
			}
		}
		return list.ToArray();
	}

	internal void ApplyToThread(TKey key)
	{
		IEnumerable<SPResourceTally> enumerable = m_innerCache.Get(key);
		SPAggregateResourceTally current = SPAggregateResourceTally.Current;
		if (current != null)
		{
			foreach (SPResourceTally item in enumerable)
			{
				current.Add(item);
			}
			return;
		}
		ULS.SendTraceTag(1394703u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "No SPAggregateResourceTally associated with thread.");
	}

	internal IEnumerable<SPResourceTally> Get(TKey key)
	{
		return m_innerCache.Get(key);
	}
}

using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DF4 RID: 7668
	internal class SPResourceTallyCache<TKey>
	{
		// Token: 0x06012EF5 RID: 77557 RVA: 0x00748D18 File Offset: 0x00746F18
		internal SPResourceTallyCache(SPResourceTallyCalculator<TKey> tallyCalculator, int slots, SPLongTickTimer timer, IEqualityComparer<TKey> comparer)
		{
			this.m_slots = slots;
			this.m_timer = timer;
			this.m_tallyCalculator = tallyCalculator;
			this.m_innerCache = new SPAgeOutCache<TKey, IEnumerable<SPResourceTally>>(new Func<TKey, IEnumerable<SPResourceTally>>(this.RecordFactory), timer.Multiply(slots), comparer);
			this.m_distributedCacheWrapper = new SPResourceTallyDistributedCacheWrapper(TimeSpan.FromTicks((long)slots * timer.TicksPerLongTick));
		}

		// Token: 0x06012EF6 RID: 77558 RVA: 0x00748D7B File Offset: 0x00746F7B
		internal SPResourceTallyDistributedCache GetDistributedCache(SPResourceTallyType tallyType, SPResourceKind kind, string identity)
		{
			return new SPResourceTallyDistributedCache(this.m_distributedCacheWrapper, tallyType, kind, identity);
		}

		// Token: 0x06012EF7 RID: 77559 RVA: 0x00748D8C File Offset: 0x00746F8C
		protected IEnumerable<SPResourceTally> RecordFactory(TKey key)
		{
			List<SPResourceTally> list = new List<SPResourceTally>();
			for (SPResourceKind spresourceKind = SPResourceKind.SqlReads; spresourceKind < SPResourceKind.Last; spresourceKind++)
			{
				SPResourceTally spresourceTally = this.m_tallyCalculator(key, spresourceKind, this.m_slots, this.m_timer);
				if (spresourceTally != null)
				{
					list.Add(spresourceTally);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06012EF8 RID: 77560 RVA: 0x00748DD8 File Offset: 0x00746FD8
		internal void ApplyToThread(TKey key)
		{
			IEnumerable<SPResourceTally> enumerable = this.m_innerCache.Get(key);
			SPAggregateResourceTally spaggregateResourceTally = SPAggregateResourceTally.Current;
			if (spaggregateResourceTally != null)
			{
				using (IEnumerator<SPResourceTally> enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPResourceTally spresourceTally = enumerator.Current;
						spaggregateResourceTally.Add(spresourceTally);
					}
					return;
				}
			}
			ULS.SendTraceTag(1394703U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "No SPAggregateResourceTally associated with thread.");
		}

		// Token: 0x06012EF9 RID: 77561 RVA: 0x00748E4C File Offset: 0x0074704C
		internal IEnumerable<SPResourceTally> Get(TKey key)
		{
			return this.m_innerCache.Get(key);
		}

		// Token: 0x0400C666 RID: 50790
		private int m_slots;

		// Token: 0x0400C667 RID: 50791
		private SPLongTickTimer m_timer;

		// Token: 0x0400C668 RID: 50792
		private SPResourceTallyCalculator<TKey> m_tallyCalculator;

		// Token: 0x0400C669 RID: 50793
		private SPAgeOutCache<TKey, IEnumerable<SPResourceTally>> m_innerCache;

		// Token: 0x0400C66A RID: 50794
		private SPResourceTallyDistributedCacheWrapper m_distributedCacheWrapper;
	}
}

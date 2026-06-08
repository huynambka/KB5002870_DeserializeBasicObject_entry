using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DE7 RID: 7655
	internal class SPAgeOutCache<TKey, TValue> where TValue : class
	{
		// Token: 0x06012E8F RID: 77455 RVA: 0x00746C98 File Offset: 0x00744E98
		internal SPAgeOutCache(Func<TKey, TValue> factory, SPLongTickTimer timer, IEqualityComparer<TKey> comparer)
		{
			this.m_cacheInternal = new SPAgeOutCache<TKey, TValue>.SPAgeOutCacheInternal(factory, timer, comparer);
		}

		// Token: 0x06012E90 RID: 77456 RVA: 0x00746CAE File Offset: 0x00744EAE
		internal TValue Get(TKey key)
		{
			SPAgeOutCache<TKey, TValue>.SPAgeOutCacheInternal.Roll(ref this.m_cacheInternal);
			return this.m_cacheInternal.Get(key);
		}

		// Token: 0x0400C645 RID: 50757
		private SPAgeOutCache<TKey, TValue>.SPAgeOutCacheInternal m_cacheInternal;

		// Token: 0x02001DE8 RID: 7656
		private class SPAgeOutCacheInternal
		{
			// Token: 0x06012E91 RID: 77457 RVA: 0x00746CC8 File Offset: 0x00744EC8
			internal SPAgeOutCacheInternal(Func<TKey, TValue> factory, SPLongTickTimer timer, IEqualityComparer<TKey> comparer)
			{
				this.m_current = new ConcurrentDictionary<TKey, TValue>(comparer);
				this.m_fallback = new ConcurrentDictionary<TKey, TValue>(comparer);
				this.m_factory = factory;
				this.m_timer = timer;
				this.m_timerValueAtLastRoll = this.m_timer.Value;
				this.m_comparer = comparer;
			}

			// Token: 0x06012E92 RID: 77458 RVA: 0x00746D1C File Offset: 0x00744F1C
			private SPAgeOutCacheInternal(SPAgeOutCache<TKey, TValue>.SPAgeOutCacheInternal old, long timerValueNow)
			{
				this.m_current = new ConcurrentDictionary<TKey, TValue>(old.m_comparer);
				this.m_fallback = old.m_current;
				this.m_factory = old.m_factory;
				this.m_timer = old.m_timer;
				this.m_timerValueAtLastRoll = timerValueNow;
				this.m_comparer = old.m_comparer;
			}

			// Token: 0x06012E93 RID: 77459 RVA: 0x00746D78 File Offset: 0x00744F78
			internal static void Roll(ref SPAgeOutCache<TKey, TValue>.SPAgeOutCacheInternal old)
			{
				SPAgeOutCache<TKey, TValue>.SPAgeOutCacheInternal spageOutCacheInternal = old;
				long value = spageOutCacheInternal.m_timer.Value;
				if (value != spageOutCacheInternal.m_timerValueAtLastRoll)
				{
					SPAgeOutCache<TKey, TValue>.SPAgeOutCacheInternal spageOutCacheInternal2;
					if (spageOutCacheInternal.m_timerValueAtLastRoll + 1L == value)
					{
						spageOutCacheInternal2 = new SPAgeOutCache<TKey, TValue>.SPAgeOutCacheInternal(spageOutCacheInternal, value);
						ULS.SendTraceTag(1394654U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPAgeOutCache partial rollover");
					}
					else
					{
						spageOutCacheInternal2 = new SPAgeOutCache<TKey, TValue>.SPAgeOutCacheInternal(spageOutCacheInternal.m_factory, spageOutCacheInternal.m_timer, spageOutCacheInternal.m_comparer);
						ULS.SendTraceTag(1394655U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPAgeOutCache full rollover");
					}
					SPAgeOutCache<TKey, TValue>.SPAgeOutCacheInternal spageOutCacheInternal3 = Interlocked.CompareExchange<SPAgeOutCache<TKey, TValue>.SPAgeOutCacheInternal>(ref old, spageOutCacheInternal2, spageOutCacheInternal);
					if (object.ReferenceEquals(spageOutCacheInternal, spageOutCacheInternal3))
					{
						ULS.SendTraceTag(1394656U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPAgeOutCache rollover complete");
					}
				}
			}

			// Token: 0x06012E94 RID: 77460 RVA: 0x00746E30 File Offset: 0x00745030
			private TValue GetFallback(TKey key)
			{
				TValue tvalue = default(TValue);
				if (!this.m_fallback.TryGetValue(key, out tvalue))
				{
					ULS.SendTraceTag(1394657U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPAgeOutCache miss {0}", new object[] { key.ToString() });
					tvalue = this.m_factory(key);
				}
				else
				{
					ULS.SendTraceTag(1394658U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPAgeOutCache fallback {0}", new object[] { key.ToString() });
				}
				return tvalue;
			}

			// Token: 0x06012E95 RID: 77461 RVA: 0x00746EC4 File Offset: 0x007450C4
			internal TValue Get(TKey key)
			{
				return this.m_current.GetOrAdd(key, new Func<TKey, TValue>(this.GetFallback));
			}

			// Token: 0x0400C646 RID: 50758
			private SPLongTickTimer m_timer;

			// Token: 0x0400C647 RID: 50759
			private long m_timerValueAtLastRoll;

			// Token: 0x0400C648 RID: 50760
			private Func<TKey, TValue> m_factory;

			// Token: 0x0400C649 RID: 50761
			private ConcurrentDictionary<TKey, TValue> m_current;

			// Token: 0x0400C64A RID: 50762
			private ConcurrentDictionary<TKey, TValue> m_fallback;

			// Token: 0x0400C64B RID: 50763
			private IEqualityComparer<TKey> m_comparer;
		}
	}
}

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPAgeOutCache<TKey, TValue> where TValue : class
{
	private class SPAgeOutCacheInternal
	{
		private SPLongTickTimer m_timer;

		private long m_timerValueAtLastRoll;

		private Func<TKey, TValue> m_factory;

		private ConcurrentDictionary<TKey, TValue> m_current;

		private ConcurrentDictionary<TKey, TValue> m_fallback;

		private IEqualityComparer<TKey> m_comparer;

		internal SPAgeOutCacheInternal(Func<TKey, TValue> factory, SPLongTickTimer timer, IEqualityComparer<TKey> comparer)
		{
			m_current = new ConcurrentDictionary<TKey, TValue>(comparer);
			m_fallback = new ConcurrentDictionary<TKey, TValue>(comparer);
			m_factory = factory;
			m_timer = timer;
			m_timerValueAtLastRoll = m_timer.Value;
			m_comparer = comparer;
		}

		private SPAgeOutCacheInternal(SPAgeOutCacheInternal old, long timerValueNow)
		{
			m_current = new ConcurrentDictionary<TKey, TValue>(old.m_comparer);
			m_fallback = old.m_current;
			m_factory = old.m_factory;
			m_timer = old.m_timer;
			m_timerValueAtLastRoll = timerValueNow;
			m_comparer = old.m_comparer;
		}

		internal static void Roll(ref SPAgeOutCacheInternal old)
		{
			SPAgeOutCacheInternal sPAgeOutCacheInternal = old;
			long value = sPAgeOutCacheInternal.m_timer.Value;
			if (value != sPAgeOutCacheInternal.m_timerValueAtLastRoll)
			{
				SPAgeOutCacheInternal sPAgeOutCacheInternal2 = null;
				if (sPAgeOutCacheInternal.m_timerValueAtLastRoll + 1 == value)
				{
					sPAgeOutCacheInternal2 = new SPAgeOutCacheInternal(sPAgeOutCacheInternal, value);
					ULS.SendTraceTag(1394654u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPAgeOutCache partial rollover");
				}
				else
				{
					sPAgeOutCacheInternal2 = new SPAgeOutCacheInternal(sPAgeOutCacheInternal.m_factory, sPAgeOutCacheInternal.m_timer, sPAgeOutCacheInternal.m_comparer);
					ULS.SendTraceTag(1394655u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPAgeOutCache full rollover");
				}
				SPAgeOutCacheInternal objB = Interlocked.CompareExchange(ref old, sPAgeOutCacheInternal2, sPAgeOutCacheInternal);
				if (object.ReferenceEquals(sPAgeOutCacheInternal, objB))
				{
					ULS.SendTraceTag(1394656u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPAgeOutCache rollover complete");
				}
			}
		}

		private TValue GetFallback(TKey key)
		{
			TValue value = null;
			if (!m_fallback.TryGetValue(key, out value))
			{
				ULS.SendTraceTag(1394657u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPAgeOutCache miss {0}", key.ToString());
				return m_factory(key);
			}
			ULS.SendTraceTag(1394658u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPAgeOutCache fallback {0}", key.ToString());
			return value;
		}

		internal TValue Get(TKey key)
		{
			return m_current.GetOrAdd(key, GetFallback);
		}
	}

	private SPAgeOutCacheInternal m_cacheInternal;

	internal SPAgeOutCache(Func<TKey, TValue> factory, SPLongTickTimer timer, IEqualityComparer<TKey> comparer)
	{
		m_cacheInternal = new SPAgeOutCacheInternal(factory, timer, comparer);
	}

	internal TValue Get(TKey key)
	{
		SPAgeOutCacheInternal.Roll(ref m_cacheInternal);
		return m_cacheInternal.Get(key);
	}
}

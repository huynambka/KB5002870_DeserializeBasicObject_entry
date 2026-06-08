using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public class PerfMon : IPerfMon
{
	private class NullDisposable : IDisposable
	{
		public void Dispose()
		{
		}
	}

	private class PerfTimer : IDisposable
	{
		private readonly PCID lastLatencyCounter;

		private readonly PCID averageLatencyCounter;

		private readonly PCID averageLatencyCounterBase;

		private readonly DateTime startTime;

		internal PerfTimer(PCID lastLatencyCounter, PCID averageLatencyCounter, PCID averageLatencyCounterBase)
		{
			this.lastLatencyCounter = lastLatencyCounter;
			this.averageLatencyCounter = averageLatencyCounter;
			this.averageLatencyCounterBase = averageLatencyCounterBase;
			startTime = DateTime.UtcNow;
		}

		public void Dispose()
		{
			try
			{
				long num = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;
				if (num > 0)
				{
					ULS.PerfmonSet(lastLatencyCounter, num);
					ULS.PerfmonIncrement(averageLatencyCounter, num);
					ULS.PerfmonIncrement(averageLatencyCounterBase, 1L);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private static PerfMon _global = null;

	private static readonly object _globalLock = new object();

	public static PerfMon Global
	{
		get
		{
			if (_global == null)
			{
				lock (_globalLock)
				{
					if (_global == null)
					{
						_global = new PerfMon();
					}
				}
			}
			return _global;
		}
	}

	private static PCID GetPCID(PerfMonCounter counter)
	{
		return counter switch
		{
			PerfMonCounter.ElementTotalReads => PCID.PpsElementTotalReads, 
			PerfMonCounter.ElementReadsSec => PCID.PpsElementReadsSec, 
			PerfMonCounter.ElementCacheHit => PCID.PpsElementCacheHit, 
			PerfMonCounter.ElementCacheHitBase => PCID.PpsElementCacheHitBase, 
			PerfMonCounter.MetaDataTotalQueries => PCID.PpsMetaDataTotalQueries, 
			PerfMonCounter.MetaDataQueriesSec => PCID.PpsMetaDataQueriesSec, 
			PerfMonCounter.MetaDataLastLatency => PCID.PpsMetaDataLastLatency, 
			PerfMonCounter.MetaDataAverageLatency => PCID.PpsMetaDataAverageLatency, 
			PerfMonCounter.MetaDataAverageLatencyBase => PCID.PpsMetaDataAverageLatencyBase, 
			PerfMonCounter.MetaDataCacheHit => PCID.PpsMetaDataCacheHit, 
			PerfMonCounter.MetaDataCacheHitBase => PCID.PpsMetaDataCacheHitBase, 
			PerfMonCounter.ViewTotalReads => PCID.PpsViewTotalReads, 
			PerfMonCounter.ViewReadsSec => PCID.PpsViewReadsSec, 
			PerfMonCounter.ViewCacheHit => PCID.PpsViewCacheHit, 
			PerfMonCounter.ViewCacheHitBase => PCID.PpsViewCacheHitBase, 
			PerfMonCounter.ViewLastLatency => PCID.PpsViewLastLatency, 
			PerfMonCounter.ViewAverageLatency => PCID.PpsViewAverageLatency, 
			PerfMonCounter.ViewAverageLatencyBase => PCID.PpsViewAverageLatencyBase, 
			PerfMonCounter.ParameterTotalQueries => PCID.PpsParameterTotalQueries, 
			PerfMonCounter.ParameterQueriesSec => PCID.PpsParameterQueriesSec, 
			PerfMonCounter.ParameterLastLatency => PCID.PpsParameterLastLatency, 
			PerfMonCounter.ParameterAverageLatency => PCID.PpsParameterAverageLatency, 
			PerfMonCounter.ParameterAverageLatencyBase => PCID.PpsParameterAverageLatencyBase, 
			PerfMonCounter.ParameterCacheHit => PCID.PpsParameterCacheHit, 
			PerfMonCounter.ParameterCacheHitBase => PCID.PpsParameterCacheHitBase, 
			PerfMonCounter.ApplicationProxyCacheHit => PCID.PpsApplicationProxyCacheHit, 
			PerfMonCounter.ApplicationProxyCacheHitBase => PCID.PpsApplicationProxyCacheHitBase, 
			PerfMonCounter.ApplicationCacheHit => PCID.PpsApplicationCacheHit, 
			PerfMonCounter.ApplicationCacheHitBase => PCID.PpsApplicationCacheHitBase, 
			_ => null, 
		};
	}

	public void Increment(PerfMonCounter counter)
	{
		PCID pCID = GetPCID(counter);
		if (pCID == null)
		{
			throw new ArgumentException();
		}
		try
		{
			ULS.PerfmonIncrement(pCID, 1L);
		}
		catch (Exception)
		{
		}
	}

	public IDisposable CreateTimer(PerfMonCounter lastLatencyCounter, PerfMonCounter averageLatencyCounter, PerfMonCounter averageLatencyCounterBase)
	{
		PCID pCID = GetPCID(lastLatencyCounter);
		PCID pCID2 = GetPCID(averageLatencyCounter);
		PCID pCID3 = GetPCID(averageLatencyCounterBase);
		if (pCID2 == null)
		{
			throw new ArgumentException();
		}
		if (pCID2 == null)
		{
			throw new ArgumentException();
		}
		if (pCID3 == null)
		{
			throw new ArgumentException();
		}
		try
		{
			return new PerfTimer(pCID, pCID2, pCID3);
		}
		catch (Exception)
		{
			return new NullDisposable();
		}
	}
}

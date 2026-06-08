using System;
using System.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class AutoCounter : MandatoryDisposeObject
{
	private Stopwatch m_stopWatch;

	private PerfCounter.PerfCounterId m_requestTimePCID;

	private PerfCounter.PerfCounterId m_requestTimeBasePCID;

	private PerfCounter.PerfCounterId m_activeRequestsPCID;

	private bool m_activeRequestsPCIDDefined;

	private bool m_disposed;

	internal AutoCounter(PerfCounter.PerfCounterId requestTimePCID, PerfCounter.PerfCounterId requestTimeBasePCID)
	{
		Constructed = false;
		m_requestTimePCID = requestTimePCID;
		m_requestTimeBasePCID = requestTimeBasePCID;
		m_stopWatch = new Stopwatch();
		m_stopWatch.Start();
		Constructed = true;
	}

	internal AutoCounter(PerfCounter.PerfCounterId requestTimePCID, PerfCounter.PerfCounterId requestTimeBasePCID, PerfCounter.PerfCounterId requestsPerSecondPCID)
		: this(requestTimePCID, requestTimeBasePCID)
	{
		PerfCounter.Increment(requestsPerSecondPCID);
	}

	internal AutoCounter(PerfCounter.PerfCounterId requestTimePCID, PerfCounter.PerfCounterId requestTimeBasePCID, PerfCounter.PerfCounterId requestsPerSecondPCID, PerfCounter.PerfCounterId activeRequestsPCID)
		: this(requestTimePCID, requestTimeBasePCID, requestsPerSecondPCID)
	{
		m_activeRequestsPCID = activeRequestsPCID;
		m_activeRequestsPCIDDefined = true;
		PerfCounter.Increment(activeRequestsPCID);
	}

	internal AutoCounter(PerfCounter.PerfCounterId requestTimePCID, PerfCounter.PerfCounterId requestTimeBasePCID, PerfCounter.PerfCounterId activeRequestsPCID, bool requestsPerSecondNotDefined)
		: this(requestTimePCID, requestTimeBasePCID)
	{
		m_activeRequestsPCID = activeRequestsPCID;
		m_activeRequestsPCIDDefined = true;
		PerfCounter.Increment(activeRequestsPCID);
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (!m_disposed)
			{
				try
				{
					if (m_stopWatch != null)
					{
						long elapsedTicks = m_stopWatch.ElapsedTicks;
						PerfCounter.Add(m_requestTimePCID, elapsedTicks);
						PerfCounter.Increment(m_requestTimeBasePCID);
						m_stopWatch = null;
					}
					if (m_activeRequestsPCIDDefined)
					{
						PerfCounter.Decrement(m_activeRequestsPCID);
					}
				}
				catch (Exception)
				{
				}
			}
			m_disposed = true;
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}

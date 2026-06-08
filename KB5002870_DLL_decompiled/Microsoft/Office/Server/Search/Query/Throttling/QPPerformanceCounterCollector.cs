using System;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Performance;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QPPerformanceCounterCollector : IEquatable<QPPerformanceCounterCollector>, IDisposable
{
	private const int m_nextValueTimerIntervalSeconds = 5;

	private const int m_counterAggregateIntervalSeconds = 30;

	private IQueryThrottlingService m_queryThrottlingService;

	private double m_value;

	private double m_numValues;

	private Timer m_nextValueTimer;

	private int m_referenceCount;

	internal PerformanceCounter Counter { get; private set; }

	public QPPerformanceCounterCollector(QPPerformanceCounterDefinition definition, IQueryThrottlingService queryThrottlingService)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		Counter = new PerformanceCounter(definition.CategoryName, definition.CounterName, definition.InstanceName, definition.MachineName);
		m_queryThrottlingService = queryThrottlingService;
		m_nextValueTimer = new Timer(GetNextValue, null, 5000, 5000);
	}

	internal void GetNextValue(object state)
	{
		try
		{
			m_value += Counter.NextValue();
			m_numValues += 1.0;
			if (m_numValues >= 6.0)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(1439260u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QPPerformanceCounterCollector CounterName=\"{0}\": CounterValue={1}", Counter.CounterName, (int)(m_value / m_numValues));
				}
				ULSEvent.eventQPPerformanceCounter.Send(m_queryThrottlingService.SearchApplicationId, m_queryThrottlingService.NodeName, Counter.MachineName, Counter.CategoryName, Counter.CounterName, Counter.InstanceName, (int)(m_value / m_numValues));
				m_value = 0.0;
				m_numValues = 0.0;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1439261u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "QPPerformanceCounterCollector Error while getting next value {0}", ex.ToString());
		}
	}

	public override int GetHashCode()
	{
		return Counter.FullPath.GetHashCode();
	}

	public override bool Equals(object other)
	{
		QPPerformanceCounterCollector other2 = other as QPPerformanceCounterCollector;
		return Equals(other2);
	}

	public bool Equals(QPPerformanceCounterCollector other)
	{
		if (other == null)
		{
			return false;
		}
		return string.Equals(Counter.FullPath, other.Counter.FullPath, StringComparison.OrdinalIgnoreCase);
	}

	internal int AddReference()
	{
		return Interlocked.Increment(ref m_referenceCount);
	}

	internal int RemoveReference()
	{
		return Interlocked.Decrement(ref m_referenceCount);
	}

	public void Dispose()
	{
		Dispose(userRequested: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool userRequested)
	{
		if (m_nextValueTimer != null)
		{
			m_nextValueTimer.Dispose();
			m_nextValueTimer = null;
		}
	}
}

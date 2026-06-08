using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal abstract class QueryThrottlingAggregator<TKey> : IQueryThrottlingAggregator, IDisposable where TKey : QueryThrottlingInputKey
{
	private const int m_cleanupMonitorTimeIntervalSeconds = 60;

	protected ConcurrentDictionary<TKey, QueryThrottlingMonitor> m_monitors = new ConcurrentDictionary<TKey, QueryThrottlingMonitor>();

	private Timer m_cleanupMonitorTimer;

	protected TraceEventParser m_eventParser;

	private int m_disposeState;

	protected IQueryThrottlingGate Gate { get; private set; }

	protected int NumMonitorValuesThreshold { get; set; }

	public QueryThrottlingAggregator(IQueryThrottlingGate gate)
	{
		Gate = gate;
		m_cleanupMonitorTimer = new Timer(CleanupMonitors, null, 60000, 60000);
		NumMonitorValuesThreshold = 0;
	}

	public void SetEventParser(TraceEventParser eventParser)
	{
		m_eventParser = eventParser;
		RegisterParserEventHandler(eventParser);
	}

	public virtual void Update()
	{
	}

	protected abstract void RegisterParserEventHandler(TraceEventParser eventParser);

	protected bool ShouldProcessEvent(Guid applicationId, string nodeName)
	{
		if (applicationId != Gate.ThrottlingComponent.SearchApplicationId || !string.Equals(nodeName, Gate.ThrottlingComponent.NodeName, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}

	internal abstract QueryThrottlingMonitor CreateNewMonitor();

	protected QueryThrottlingMonitor GetMonitor(TKey key)
	{
		if (!m_monitors.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	protected void AddMonitor(TKey key, QueryThrottlingMonitor monitor)
	{
		m_monitors.TryAdd(key, monitor);
	}

	protected void GetOrAddMonitor(TKey key, out QueryThrottlingMonitor monitor)
	{
		if (!m_monitors.TryGetValue(key, out monitor))
		{
			monitor = m_monitors.GetOrAdd(key, CreateNewMonitor());
		}
	}

	internal virtual Dictionary<TKey, double> GetMonitorValues()
	{
		return m_monitors.Where((KeyValuePair<TKey, QueryThrottlingMonitor> pair) => pair.Value.NumValues() > NumMonitorValuesThreshold).ToDictionary((KeyValuePair<TKey, QueryThrottlingMonitor> pair) => pair.Key, (KeyValuePair<TKey, QueryThrottlingMonitor> pair) => pair.Value.GetValue());
	}

	internal void CleanupMonitors(object state)
	{
		try
		{
			foreach (QueryThrottlingMonitor value in m_monitors.Values)
			{
				((IQueryThrottlingMonitor)value).Cleanup();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1439301u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Exception while running cleanup on monitors: {0}", ex.ToString());
		}
	}

	internal int ReadQueryThrottlingHistoryInterval()
	{
		return (int)Gate.ThrottlingComponent.SearchApplication.GetSetting("Config:QueryThrottlingHistoryIntervalMinutes");
	}

	internal int ReadQueryThrottlingHistoryIntervalTimeout()
	{
		return (int)Gate.ThrottlingComponent.SearchApplication.GetSetting("Config:QueryThrottlingHistoryIntervalTimeoutMinutes");
	}

	public void Dispose()
	{
		if (Interlocked.CompareExchange(ref m_disposeState, 1, 0) == 0)
		{
			Dispose(userRequested: true);
			GC.SuppressFinalize(this);
		}
	}

	protected virtual void Dispose(bool userRequested)
	{
		if (m_cleanupMonitorTimer != null)
		{
			m_cleanupMonitorTimer.Dispose();
		}
	}
}

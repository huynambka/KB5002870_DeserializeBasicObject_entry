using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTaskUsageAggregatedMonitoredScope : IDisposable
{
	private SPTaskUsageEntry m_UsageEntry = new SPTaskUsageEntry();

	private SPDiagnosticsState m_DiagnosticsState;

	private string m_Name;

	private TraceSeverity m_TraceSeverity;

	private uint m_IterationsToAggregate;

	private uint m_IterationCount;

	private bool m_CorrelationStarted;

	private SPTaskUsageMonitoredScope m_CurrentTaskUsageMonitoredScope;

	public SPTaskUsageAggregatedMonitoredScope(SPDiagnosticsState state, string name)
		: this(state, name, TraceSeverity.Verbose)
	{
	}

	public SPTaskUsageAggregatedMonitoredScope(SPDiagnosticsState state, string name, TraceSeverity severity)
		: this(state, name, severity, 100u)
	{
	}

	public SPTaskUsageAggregatedMonitoredScope(SPDiagnosticsState state, string name, TraceSeverity severity, uint iterationsToAggregate)
	{
		m_DiagnosticsState = state;
		m_Name = name;
		m_TraceSeverity = severity;
		m_IterationsToAggregate = iterationsToAggregate;
	}

	public void Start()
	{
		if (m_CurrentTaskUsageMonitoredScope != null)
		{
			ULS.SendTraceTag(4540226u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "SPTaskUsageAggregatedMonitoredScope was restarted without being stopped, this will impact how data is reported for telemetry.");
		}
		if (object.Equals(Guid.Empty, ULS.CorrelationGet()))
		{
			ULS.CorrelationStart();
			m_CorrelationStarted = true;
		}
		m_IterationCount++;
		string name = m_Name + " [" + m_IterationCount + "]";
		m_CurrentTaskUsageMonitoredScope = new SPTaskUsageMonitoredScope(m_DiagnosticsState, name, m_TraceSeverity);
		m_CurrentTaskUsageMonitoredScope.SkipUsageEntryLogging = true;
	}

	public void Stop()
	{
		if (m_CurrentTaskUsageMonitoredScope == null)
		{
			ULS.SendTraceTag(4540227u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "SPTaskUsageAggregatedMonitoredScope was stopped without being started, this will impact how data is reported for telemetry.");
			return;
		}
		m_CurrentTaskUsageMonitoredScope.CollectUsageEntryInfo();
		if (string.IsNullOrEmpty(m_UsageEntry.ProcessName))
		{
			m_UsageEntry.ProcessName = m_CurrentTaskUsageMonitoredScope.UsageEntry.ProcessName;
		}
		if (m_UsageEntry.ProcessId == 0)
		{
			m_UsageEntry.ProcessId = m_CurrentTaskUsageMonitoredScope.UsageEntry.ProcessId;
		}
		if (string.IsNullOrEmpty(m_UsageEntry.User))
		{
			m_UsageEntry.User = m_CurrentTaskUsageMonitoredScope.UsageEntry.User;
		}
		m_UsageEntry.RequestCount += m_CurrentTaskUsageMonitoredScope.UsageEntry.RequestCount;
		m_UsageEntry.QueryCount += m_CurrentTaskUsageMonitoredScope.UsageEntry.QueryCount;
		m_UsageEntry.QueryDurationSum += m_CurrentTaskUsageMonitoredScope.UsageEntry.QueryDurationSum;
		m_UsageEntry.ServiceCallCount += m_CurrentTaskUsageMonitoredScope.UsageEntry.ServiceCallCount;
		m_UsageEntry.ServiceCallDurationSum += m_CurrentTaskUsageMonitoredScope.UsageEntry.ServiceCallDurationSum;
		m_UsageEntry.Duration += m_CurrentTaskUsageMonitoredScope.UsageEntry.Duration;
		m_UsageEntry.SqlLogicalReads += m_CurrentTaskUsageMonitoredScope.UsageEntry.SqlLogicalReads;
		m_UsageEntry.CPUMCycles += m_CurrentTaskUsageMonitoredScope.UsageEntry.CPUMCycles;
		m_UsageEntry.DistributedCacheReads += m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheReads;
		m_UsageEntry.DistributedCacheReadsDuration += m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheReadsDuration;
		m_UsageEntry.DistributedCacheWrites += m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheWrites;
		m_UsageEntry.DistributedCacheWritesDuration += m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheWritesDuration;
		m_UsageEntry.DistributedCacheMisses += m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheMisses;
		m_UsageEntry.DistributedCacheReadsSize += m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheReadsSize;
		m_UsageEntry.DistributedCacheWritesSize += m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheWritesSize;
		m_UsageEntry.DistributedCacheHits += m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheHits;
		m_UsageEntry.DistributedCacheFailures += m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCacheFailures;
		m_UsageEntry.DistributedCachedObjectsRequested += m_CurrentTaskUsageMonitoredScope.UsageEntry.DistributedCachedObjectsRequested;
		m_UsageEntry.CPUDuration += m_CurrentTaskUsageMonitoredScope.UsageEntry.CPUDuration;
		if (m_CurrentTaskUsageMonitoredScope.UsageEntry.ManagedMemoryBytes.HasValue)
		{
			if (!m_UsageEntry.ManagedMemoryBytes.HasValue)
			{
				m_UsageEntry.ManagedMemoryBytes = 0L;
			}
			m_UsageEntry.ManagedMemoryBytes += m_CurrentTaskUsageMonitoredScope.UsageEntry.ManagedMemoryBytes;
		}
		if (m_CurrentTaskUsageMonitoredScope.UsageEntry.ManagedMemoryBytesLOH.HasValue)
		{
			if (!m_UsageEntry.ManagedMemoryBytesLOH.HasValue)
			{
				m_UsageEntry.ManagedMemoryBytesLOH = 0L;
			}
			m_UsageEntry.ManagedMemoryBytesLOH += m_CurrentTaskUsageMonitoredScope.UsageEntry.ManagedMemoryBytesLOH;
		}
		m_CurrentTaskUsageMonitoredScope.Dispose();
		m_CurrentTaskUsageMonitoredScope = null;
		if (m_IterationCount >= m_IterationsToAggregate)
		{
			m_UsageEntry.Title = m_Name + " [" + m_IterationCount + "x]";
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				m_UsageEntry.CorrelationId = ULS.CorrelationGet();
				local.LogUsage(m_UsageEntry);
			}
			m_IterationCount = 0u;
			m_UsageEntry = new SPTaskUsageEntry();
			if (m_CorrelationStarted)
			{
				ULS.CorrelationEnd();
				m_CorrelationStarted = false;
			}
		}
	}

	public void Dispose()
	{
		if (m_CurrentTaskUsageMonitoredScope != null)
		{
			m_CurrentTaskUsageMonitoredScope.Dispose();
			m_CurrentTaskUsageMonitoredScope = null;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPTimerJobUsageMonitoredScope : SPMonitoredScope
{
	private SPTimerJobUsageEntry m_UsageEntry;

	private Stack<Guid> m_SavedCorrelationIds;

	public SPTimerJobUsageMonitoredScope(string name)
		: base(name, TraceSeverity.Medium, new SPExecutionTimeCounter(10000u), new SPRequestUsageCounter(int.MaxValue), new SPSqlQueryCounter(int.MaxValue), new SPServiceCallCounter(int.MaxValue), new SPCPUCycleCounter())
	{
		m_SavedCorrelationIds = SPMonitoredScope.SaveAndClearCorrelationIdOnThread();
		ULS.CorrelationStart(base.Id);
		ULS.CorrelationAdd("Name", base.Name);
	}

	protected override void OnDisposing()
	{
		try
		{
			base.OnDisposing();
			if (m_UsageEntry != null)
			{
				ISPScopedPerformanceMonitor iSPScopedPerformanceMonitor = null;
				iSPScopedPerformanceMonitor = GetMonitor<SPExecutionTimeCounter>();
				m_UsageEntry.Duration = Convert.ToInt64(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				m_UsageEntry.StartTime = ((SPExecutionTimeCounter)iSPScopedPerformanceMonitor).StartTime;
				m_UsageEntry.EndTime = ((SPExecutionTimeCounter)iSPScopedPerformanceMonitor).EndTime;
				iSPScopedPerformanceMonitor = GetMonitor<SPRequestUsageCounter>();
				m_UsageEntry.RequestCount = Convert.ToInt32(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				iSPScopedPerformanceMonitor = GetMonitor<SPSqlQueryCounter>();
				m_UsageEntry.QueryCount = Convert.ToInt32(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				m_UsageEntry.QueryDurationSum = Convert.ToInt64((iSPScopedPerformanceMonitor as SPSqlQueryCounter).TotalDuration);
				iSPScopedPerformanceMonitor = GetMonitor<SPServiceCallCounter>();
				m_UsageEntry.ServiceCallCount = Convert.ToInt16(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				m_UsageEntry.ServiceCallDurationSum = Convert.ToInt64((iSPScopedPerformanceMonitor as SPServiceCallCounter).TotalDuration);
				SPCPUCycleCounter monitor = GetMonitor<SPCPUCycleCounter>();
				m_UsageEntry.CPUMCycles = Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) >> 20;
				m_UsageEntry.CPUDuration = Convert.ToInt64(monitor.ValueInMS, CultureInfo.InvariantCulture);
				SPMemoryCounter monitor2 = GetMonitor<SPMemoryCounter>();
				if (monitor2 != null)
				{
					m_UsageEntry.ManagedMemoryBytes = Convert.ToInt64(monitor2.ManagedBytes, CultureInfo.InvariantCulture);
					m_UsageEntry.ManagedMemoryBytesLOH = Convert.ToInt64(monitor2.ManagedBytesLOH, CultureInfo.InvariantCulture);
				}
				SPUsageManager local = SPUsageManager.Local;
				if (local != null)
				{
					m_UsageEntry.CorrelationId = base.Id;
					local.LogUsage(m_UsageEntry);
				}
				if (monitor != null)
				{
					monitor.Dispose();
					monitor.OwnerScope = null;
				}
				if (monitor2 != null)
				{
					monitor2.Dispose();
					monitor2.OwnerScope = null;
				}
				m_UsageEntry = null;
			}
		}
		finally
		{
			ULS.CorrelationEnd();
			SPMonitoredScope.RestoreSavedCorrelationIds(m_SavedCorrelationIds);
		}
	}

	internal void CollectUsageData(Guid serviceId, Guid webApplicationId, Guid jobId, Guid serverId, int status, string webApplicationName, string jobTitle, string serverName)
	{
		if (m_UsageEntry == null)
		{
			m_UsageEntry = new SPTimerJobUsageEntry();
		}
		m_UsageEntry.ServiceId = serviceId;
		m_UsageEntry.WebApplicationId = webApplicationId;
		m_UsageEntry.JobId = jobId;
		m_UsageEntry.ServerId = serverId;
		m_UsageEntry.Status = status;
		m_UsageEntry.WebApplicationName = webApplicationName;
		m_UsageEntry.JobTitle = jobTitle;
		m_UsageEntry.MachineName = serverName;
	}
}

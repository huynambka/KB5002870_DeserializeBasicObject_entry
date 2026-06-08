using System;
using System.Diagnostics;
using System.Diagnostics.Eventing;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTaskUsageMonitoredScope : SPResourceBudget
{
	private SPTaskUsageEntry m_UsageEntry = new SPTaskUsageEntry();

	private SPAsyncThreadDiagnosticsContext m_DiagnosticsContext;

	private Guid? m_OriginalActivityId = null;

	internal SPTaskUsageEntry UsageEntry => m_UsageEntry;

	internal bool SkipUsageEntryLogging { get; set; }

	internal static ISPScopedPerformanceMonitor[] CreatePerformanceMonitors()
	{
		return new ISPScopedPerformanceMonitor[10]
		{
			new SPRequestUsageCounter(100),
			new SPSqlQueryCounter(1000),
			new SPExecutionTimeCounter(2147483647u),
			new SPCurrentUsernameMonitor(),
			new SPServiceCallCounter(int.MaxValue),
			new SPFileLevelMonitor(),
			new SPCriticalTraceCounter(),
			new SPUserAddressMonitor(),
			new SPCPUCycleCounter(),
			new SPDistributedCacheCounter(1000)
		};
	}

	public SPTaskUsageMonitoredScope(SPDiagnosticsState state, string name)
		: this(state, name, TraceSeverity.Verbose)
	{
	}

	public SPTaskUsageMonitoredScope(SPDiagnosticsState state, string name, TraceSeverity severity)
		: base(ensureRootScope: false, "Task (" + name + ")", severity, CreatePerformanceMonitors())
	{
		m_UsageEntry.Title = name;
		if (state != null)
		{
			m_DiagnosticsContext = new SPAsyncThreadDiagnosticsContext(state.CorrelationId, state.TraceOverrideLevel, state.IsDeveloperDashboardEnabled);
			if (base.Parent == null)
			{
				base.Id = state.CorrelationId;
				if (Trace.CorrelationManager != null && Trace.CorrelationManager.ActivityId != state.CorrelationId)
				{
					m_OriginalActivityId = Trace.CorrelationManager.ActivityId;
					Guid id = state.CorrelationId;
					Trace.CorrelationManager.StartLogicalOperation(base.Name);
					Trace.CorrelationManager.ActivityId = id;
					EventProvider.SetActivityId(ref id);
					ULS.SendTraceTag(2229263u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Updating the current CorrelationManager Activity id '{0}' with the correlation id '{1}'.", m_OriginalActivityId.Value, base.Id);
				}
			}
			else
			{
				ULS.SendTraceTag(1681226u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "SPTaskUsageMonitoredScope was created inside of another SPMonitoredScope, this will impact how data is reported for telemetry.");
			}
		}
		else
		{
			m_DiagnosticsContext = new SPAsyncThreadDiagnosticsContext();
			ULS.SendTraceTag(1681227u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SPTaskUsageMonitoredScope was created with a null SPDiagnosticsState, diagnostic information will be based on the current monitored scope.");
		}
		SPDiagnosticsEventProvider.Local.LogMonitoredScopeStart(this);
	}

	protected override void OnDisposing()
	{
		try
		{
			base.OnDisposing();
			CollectUsageEntryInfo();
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				m_UsageEntry.CorrelationId = base.Id;
				if (!SkipUsageEntryLogging)
				{
					local.LogUsage(m_UsageEntry);
				}
			}
			SPDiagnosticsEventProvider.Local.LogMonitoredScopeEnd(this);
			if (m_OriginalActivityId.HasValue && Trace.CorrelationManager != null)
			{
				Guid id = m_OriginalActivityId.Value;
				EventProvider.SetActivityId(ref id);
				Trace.CorrelationManager.ActivityId = id;
				Trace.CorrelationManager.StopLogicalOperation();
				ULS.SendTraceTag(2229264u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Restoring the CorrelationManager Activity id to '{0}'.", m_OriginalActivityId.Value);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1681228u, ULSCat.msoulscat_WSS_Usage, ex, "Usage entry dropped due to exception.");
		}
		finally
		{
			m_DiagnosticsContext.Dispose();
		}
	}

	internal void CollectUsageEntryInfo()
	{
		CollectCurrentProcessInfo();
		CollectCurrentuserInfo();
		CollectMonitorInfo();
	}

	private void CollectCurrentProcessInfo()
	{
		m_UsageEntry.ProcessName = SPSecurity.ProcessName;
		m_UsageEntry.ProcessId = SPSecurity.ProcessId;
	}

	private void CollectCurrentuserInfo()
	{
		if (string.IsNullOrEmpty(m_UsageEntry.User))
		{
			m_UsageEntry.User = SPUtility.GetCurrentThreadUserLogin();
			if (string.IsNullOrEmpty(m_UsageEntry.User))
			{
				SPTaskUsageEntry usageEntry = m_UsageEntry;
				if (usageEntry != null)
				{
					m_UsageEntry.User = Environment.UserDomainName.ToLowerInvariant() + "\\" + Environment.UserName.ToLowerInvariant();
				}
			}
		}
		else
		{
			m_UsageEntry.User = m_UsageEntry.User.ToLowerInvariant();
		}
	}

	private void CollectMonitorInfo()
	{
		ISPScopedPerformanceMonitor iSPScopedPerformanceMonitor = null;
		iSPScopedPerformanceMonitor = GetMonitor<SPExecutionTimeCounter>();
		m_UsageEntry.Duration = Convert.ToInt64(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
		iSPScopedPerformanceMonitor = GetMonitor<SPRequestUsageCounter>();
		m_UsageEntry.RequestCount = ConvertUsageEntryFieldToInt16(iSPScopedPerformanceMonitor.Value, "RequestCount");
		SPSqlQueryCounter monitor = GetMonitor<SPSqlQueryCounter>();
		m_UsageEntry.QueryCount = Convert.ToInt16(monitor.Value, CultureInfo.InvariantCulture);
		m_UsageEntry.QueryDurationSum = Convert.ToInt64(monitor.TotalDuration);
		m_UsageEntry.SqlLogicalReads = 0L;
		foreach (SqlQueryData sqlQuery in monitor.SqlQueries)
		{
			m_UsageEntry.SqlLogicalReads += sqlQuery.NumLogicalReads;
		}
		iSPScopedPerformanceMonitor = GetMonitor<SPServiceCallCounter>();
		m_UsageEntry.ServiceCallCount = Convert.ToInt16(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
		m_UsageEntry.ServiceCallDurationSum = Convert.ToInt64((iSPScopedPerformanceMonitor as SPServiceCallCounter).TotalDuration);
		SPCPUCycleCounter monitor2 = GetMonitor<SPCPUCycleCounter>();
		m_UsageEntry.CPUMCycles = Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) >> 20;
		m_UsageEntry.CPUDuration = Convert.ToInt64(monitor2.ValueInMS, CultureInfo.InvariantCulture);
		iSPScopedPerformanceMonitor = GetMonitor<SPDistributedCacheCounter>();
		if (iSPScopedPerformanceMonitor != null)
		{
			SPDistributedCacheCounter sPDistributedCacheCounter = iSPScopedPerformanceMonitor as SPDistributedCacheCounter;
			m_UsageEntry.DistributedCacheReads = Convert.ToInt64(sPDistributedCacheCounter.TotalReads, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheReadsDuration = Convert.ToInt64(sPDistributedCacheCounter.TotalReadDuration, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheWrites = Convert.ToInt64(sPDistributedCacheCounter.TotalWrites, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheWritesDuration = Convert.ToInt64(sPDistributedCacheCounter.TotalWriteDuration, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheReadsSize = Convert.ToInt64(sPDistributedCacheCounter.TotalReadSize, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheWritesSize = Convert.ToInt64(sPDistributedCacheCounter.TotalWriteSize, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheMisses = Convert.ToInt64(sPDistributedCacheCounter.TotalMisses, CultureInfo.InvariantCulture);
			m_UsageEntry.DistributedCacheHits = Convert.ToInt64(sPDistributedCacheCounter.TotalHits, CultureInfo.InvariantCulture);
		}
		SPMemoryCounter monitor3 = GetMonitor<SPMemoryCounter>();
		if (monitor3 != null)
		{
			m_UsageEntry.ManagedMemoryBytes = Convert.ToInt64(monitor3.ManagedBytes, CultureInfo.InvariantCulture);
			m_UsageEntry.ManagedMemoryBytesLOH = Convert.ToInt64(monitor3.ManagedBytesLOH, CultureInfo.InvariantCulture);
		}
	}

	private static short ConvertUsageEntryFieldToInt16(object value, string name)
	{
		long num = Convert.ToInt64(value, CultureInfo.InvariantCulture);
		if (num <= 32767)
		{
			return (short)num;
		}
		ULS.SendTraceTag(1681229u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Overflow in conversion to Int16, SPTaskUsageEntry." + name + " set to maximum value " + short.MaxValue + ".");
		return short.MaxValue;
	}
}

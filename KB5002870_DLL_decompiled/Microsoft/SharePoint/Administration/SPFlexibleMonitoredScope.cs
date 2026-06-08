using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPFlexibleMonitoredScope : SPMonitoredScope, IClose
{
	internal enum SPMonitoredScopeOutputFlags
	{
		None = 0,
		ULS = 1,
		SimpleUsage = 2,
		PerformanceCounter = 4
	}

	internal const string MonitoredScopeStatistics = "MonitoredScopeStatistics";

	internal const string ScopeName = "Name";

	internal const string AppRequestIdFieldName = "AppRequestId";

	internal const string ClaimCountFieldName = "ClaimCount";

	internal const string CPUCyclesFieldName = "CpuCycles";

	internal const string CurrentOperationCountFieldName = "CurrentOperationCount";

	internal const string ExecutionTimeFieldName = "ExecutionTimeMilliseconds";

	internal const string FileLevelFieldName = "FileLevel";

	internal const string HostBlobDataCountFieldName = "HostBlobDataCount";

	internal const string MemoryUsageFieldName = "MemoryUsage";

	internal const string NameFieldName = "Name";

	internal const string OtherDataFieldName = "OtherData";

	internal const string OutboundCallCountFieldName = "OutboundCallCount";

	internal const string ServiceCallCountFieldName = "ServiceCallCount";

	internal const string LockWaitCountFieldName = "LockWaitCount";

	internal const string SPRequestCountFieldName = "SPRequestCount";

	internal const string SqlQueryCountFieldName = "SqlQueryCount";

	internal const string SqlQueryTimeFieldName = "SqlQueryTimeMilliseconds";

	internal const string WebPartEventCountFieldName = "WebPartEventCount";

	internal const string ULSTagIdName = "ULSTagId";

	private uint m_outputFlags = 1u;

	private static readonly List<string> MonitorFields = new List<string>
	{
		"AppRequestId", "ClaimCount", "CpuCycles", "CurrentOperationCount", "FileLevel", "ExecutionTimeMilliseconds", "HostBlobDataCount", "MemoryUsage", "Name", "OtherData",
		"ServiceCallCount", "SPRequestCount", "SqlQueryCount", "SqlQueryTimeMilliseconds", "WebPartEventCount", "ULSTagId"
	};

	private PCID m_pcid;

	protected virtual uint OutputFlags
	{
		get
		{
			return m_outputFlags;
		}
		set
		{
			m_outputFlags = value;
		}
	}

	protected virtual PCID PerformanceCounterId
	{
		get
		{
			return m_pcid;
		}
		set
		{
			m_pcid = value;
		}
	}

	internal SPFlexibleMonitoredScope(uint tagId, ULSCatBase category, ULSTraceLevel level, string name, SPMonitoredScopeOutputFlags flags, bool autoAddMonitors, bool shouldTraceStart, bool disposeChildren, SPMonitoredScope parentScope, params ISPScopedPerformanceMonitor[] monitors)
		: base(clearCorrelationId: false, tagId, category, level, name, autoAddMonitors, shouldTraceStart, disposeChildren, parentScope, monitors)
	{
		OutputFlags = (uint)flags;
	}

	public SPFlexibleMonitoredScope(string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
		: base(name, maximumExecutionTime, monitors)
	{
	}

	internal SPFlexibleMonitoredScope(bool clearCorrelationId, string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
		: base(clearCorrelationId, name, maximumExecutionTime, monitors)
	{
	}

	public SPFlexibleMonitoredScope(string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
		: base(name, traceLevel, monitors)
	{
	}

	internal SPFlexibleMonitoredScope(bool clearCorrelationId, string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
		: base(clearCorrelationId, name, traceLevel, monitors)
	{
	}

	public SPFlexibleMonitoredScope(string name)
		: base(name)
	{
	}

	void IClose.Close()
	{
		Dispose();
	}

	internal override void LogStatistics(IEnumerable<ISPPerformanceMonitor> monitors)
	{
		Dictionary<string, object> dictionary = null;
		bool flag = (OutputFlags & 2) != 0;
		bool flag2 = (OutputFlags & 1) != 0;
		bool flag3 = (OutputFlags & 4) != 0;
		if (flag2)
		{
			base.LogStatistics(monitors);
		}
		if (flag && base.Name != null)
		{
			dictionary = new Dictionary<string, object>();
			foreach (string monitorField in MonitorFields)
			{
				dictionary.Add(monitorField, null);
			}
			dictionary["Name"] = base.Name;
			dictionary["ExecutionTimeMilliseconds"] = ((m_ExecutionTime != null) ? m_ExecutionTime.Value : null);
		}
		if (flag && base.TagId != uint.MaxValue)
		{
			dictionary["ULSTagId"] = (long)base.TagId;
		}
		if (flag3 && m_ExecutionTime != null && PerformanceCounterId != null)
		{
			ULS.PerfmonSet(PerformanceCounterId, (long)m_ExecutionTime.ElapsedTime.TotalMilliseconds);
		}
		foreach (ISPScopedPerformanceMonitor monitor in monitors)
		{
			if (monitor != null && dictionary != null && monitor is IFlexibleMonitor { ValueFieldName: not null } flexibleMonitor)
			{
				dictionary[flexibleMonitor.ValueFieldName] = monitor.Value;
			}
		}
		if (dictionary != null)
		{
			try
			{
				SPSimpleUsageEventLog.WriteLog("MonitoredScopeStatistics", dictionary);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6296085u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Simple Monitored scope failed to write slapi event.  Exception: {0}", ex.ToString());
			}
		}
	}
}

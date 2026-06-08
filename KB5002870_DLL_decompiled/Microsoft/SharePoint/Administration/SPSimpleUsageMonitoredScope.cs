using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSimpleUsageMonitoredScope : SPFlexibleMonitoredScope
{
	public SPSimpleUsageMonitoredScope(string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
		: base(name, TraceSeverity.Medium, monitors)
	{
		OutputFlags = 2u;
		m_ExecutionTime.MaximumValue = maximumExecutionTime;
	}

	internal SPSimpleUsageMonitoredScope(bool clearCorrelationId, string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
		: base(clearCorrelationId, name, TraceSeverity.Medium, monitors)
	{
		OutputFlags = 2u;
		m_ExecutionTime.MaximumValue = maximumExecutionTime;
	}

	public SPSimpleUsageMonitoredScope(string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
		: base(name, traceLevel, monitors)
	{
		OutputFlags = 2u;
	}

	internal SPSimpleUsageMonitoredScope(bool clearCorrelationId, string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
		: base(clearCorrelationId, name, traceLevel, monitors)
	{
		OutputFlags = 2u;
	}

	public SPSimpleUsageMonitoredScope(string name)
		: base(name, TraceSeverity.Medium, (ISPScopedPerformanceMonitor[])null)
	{
		OutputFlags = 2u;
	}
}

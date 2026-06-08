using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSimpleUsageAndULSMonitoredScope : SPFlexibleMonitoredScope
{
	public SPSimpleUsageAndULSMonitoredScope(string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
		: base(name, maximumExecutionTime, monitors)
	{
		OutputFlags = 3u;
	}

	internal SPSimpleUsageAndULSMonitoredScope(bool clearCorrelationId, string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
		: base(clearCorrelationId, name, maximumExecutionTime, monitors)
	{
		OutputFlags = 3u;
	}

	public SPSimpleUsageAndULSMonitoredScope(string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
		: base(name, traceLevel, monitors)
	{
		OutputFlags = 3u;
	}

	internal SPSimpleUsageAndULSMonitoredScope(bool clearCorrelationId, string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
		: base(clearCorrelationId, name, traceLevel, monitors)
	{
		OutputFlags = 3u;
	}

	public SPSimpleUsageAndULSMonitoredScope(string name)
		: base(name)
	{
		OutputFlags = 3u;
	}
}

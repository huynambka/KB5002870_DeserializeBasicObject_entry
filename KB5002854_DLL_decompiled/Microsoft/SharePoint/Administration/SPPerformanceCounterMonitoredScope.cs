using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPPerformanceCounterMonitoredScope : SPFlexibleMonitoredScope
{
	public SPPerformanceCounterMonitoredScope(PCID performanceCounterId, string name, params ISPScopedPerformanceMonitor[] monitors)
		: base(name, TraceSeverity.Medium, monitors)
	{
		OutputFlags = 6u;
		PerformanceCounterId = performanceCounterId;
	}
}

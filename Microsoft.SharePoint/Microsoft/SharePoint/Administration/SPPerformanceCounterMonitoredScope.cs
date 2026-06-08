using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BD4 RID: 3028
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPPerformanceCounterMonitoredScope : SPFlexibleMonitoredScope
	{
		// Token: 0x0600815E RID: 33118 RVA: 0x003A3CB8 File Offset: 0x003A1EB8
		public SPPerformanceCounterMonitoredScope(PCID performanceCounterId, string name, params ISPScopedPerformanceMonitor[] monitors)
			: base(name, TraceSeverity.Medium, monitors)
		{
			this.OutputFlags = 6U;
			this.PerformanceCounterId = performanceCounterId;
		}
	}
}

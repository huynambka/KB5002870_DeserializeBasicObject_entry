using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BAA RID: 2986
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPSimpleUsageMonitoredScope : SPFlexibleMonitoredScope
	{
		// Token: 0x06007E76 RID: 32374 RVA: 0x0039B048 File Offset: 0x00399248
		public SPSimpleUsageMonitoredScope(string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
			: base(name, TraceSeverity.Medium, monitors)
		{
			this.OutputFlags = 2U;
			this.m_ExecutionTime.MaximumValue = maximumExecutionTime;
		}

		// Token: 0x06007E77 RID: 32375 RVA: 0x0039B067 File Offset: 0x00399267
		internal SPSimpleUsageMonitoredScope(bool clearCorrelationId, string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
			: base(clearCorrelationId, name, TraceSeverity.Medium, monitors)
		{
			this.OutputFlags = 2U;
			this.m_ExecutionTime.MaximumValue = maximumExecutionTime;
		}

		// Token: 0x06007E78 RID: 32376 RVA: 0x0039B088 File Offset: 0x00399288
		public SPSimpleUsageMonitoredScope(string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
			: base(name, traceLevel, monitors)
		{
			this.OutputFlags = 2U;
		}

		// Token: 0x06007E79 RID: 32377 RVA: 0x0039B09A File Offset: 0x0039929A
		internal SPSimpleUsageMonitoredScope(bool clearCorrelationId, string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
			: base(clearCorrelationId, name, traceLevel, monitors)
		{
			this.OutputFlags = 2U;
		}

		// Token: 0x06007E7A RID: 32378 RVA: 0x0039B0AE File Offset: 0x003992AE
		public SPSimpleUsageMonitoredScope(string name)
			: base(name, TraceSeverity.Medium, null)
		{
			this.OutputFlags = 2U;
		}
	}
}

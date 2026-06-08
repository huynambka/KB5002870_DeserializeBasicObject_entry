using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B9E RID: 2974
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPSimpleUsageAndULSMonitoredScope : SPFlexibleMonitoredScope
	{
		// Token: 0x06007E3F RID: 32319 RVA: 0x0039892B File Offset: 0x00396B2B
		public SPSimpleUsageAndULSMonitoredScope(string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
			: base(name, maximumExecutionTime, monitors)
		{
			this.OutputFlags = 3U;
		}

		// Token: 0x06007E40 RID: 32320 RVA: 0x0039893D File Offset: 0x00396B3D
		internal SPSimpleUsageAndULSMonitoredScope(bool clearCorrelationId, string name, uint maximumExecutionTime, params ISPScopedPerformanceMonitor[] monitors)
			: base(clearCorrelationId, name, maximumExecutionTime, monitors)
		{
			this.OutputFlags = 3U;
		}

		// Token: 0x06007E41 RID: 32321 RVA: 0x00398951 File Offset: 0x00396B51
		public SPSimpleUsageAndULSMonitoredScope(string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
			: base(name, traceLevel, monitors)
		{
			this.OutputFlags = 3U;
		}

		// Token: 0x06007E42 RID: 32322 RVA: 0x00398963 File Offset: 0x00396B63
		internal SPSimpleUsageAndULSMonitoredScope(bool clearCorrelationId, string name, TraceSeverity traceLevel, params ISPScopedPerformanceMonitor[] monitors)
			: base(clearCorrelationId, name, traceLevel, monitors)
		{
			this.OutputFlags = 3U;
		}

		// Token: 0x06007E43 RID: 32323 RVA: 0x00398977 File Offset: 0x00396B77
		public SPSimpleUsageAndULSMonitoredScope(string name)
			: base(name)
		{
			this.OutputFlags = 3U;
		}
	}
}

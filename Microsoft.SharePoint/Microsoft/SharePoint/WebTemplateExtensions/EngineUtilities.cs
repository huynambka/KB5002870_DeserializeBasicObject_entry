using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x020038F6 RID: 14582
	internal static class EngineUtilities
	{
		// Token: 0x06021C40 RID: 138304 RVA: 0x00BC6F36 File Offset: 0x00BC5136
		internal static SPMonitoredScope GetMonitoredScope(string label, TraceSeverity traceSeverity)
		{
			return new SPMonitoredScope(label, traceSeverity, new ISPScopedPerformanceMonitor[0]);
		}
	}
}

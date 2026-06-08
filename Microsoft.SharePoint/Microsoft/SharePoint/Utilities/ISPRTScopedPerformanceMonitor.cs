using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200201C RID: 8220
	internal interface ISPRTScopedPerformanceMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
	{
		// Token: 0x17006161 RID: 24929
		// (get) Token: 0x06014424 RID: 82980
		bool ValueIsEgregious { get; }
	}
}

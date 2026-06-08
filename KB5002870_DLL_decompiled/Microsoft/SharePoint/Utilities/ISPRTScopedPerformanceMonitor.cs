using System;

namespace Microsoft.SharePoint.Utilities;

internal interface ISPRTScopedPerformanceMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
{
	bool ValueIsEgregious { get; }
}

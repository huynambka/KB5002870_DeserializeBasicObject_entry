using System.Diagnostics.Eventing;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

internal static class SPDiagnosticsEventDescriptor
{
	public static EventDescriptor SPMonitoredScopeStart = new EventDescriptor(1, 14, 0, 5, 0, 1, 4L);

	public static EventDescriptor SPMonitoredScopeStop = new EventDescriptor(2, 14, 0, 5, 0, 1, 8L);

	public static EventDescriptor SPDiagnosticsData = new EventDescriptor(3, 14, 0, 5, 0, 1, 16L);
}

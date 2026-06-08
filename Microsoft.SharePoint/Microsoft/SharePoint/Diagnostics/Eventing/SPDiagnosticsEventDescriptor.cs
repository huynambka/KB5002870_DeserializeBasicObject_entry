using System;
using System.Diagnostics.Eventing;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019C3 RID: 6595
	internal static class SPDiagnosticsEventDescriptor
	{
		// Token: 0x0400AA58 RID: 43608
		public static EventDescriptor SPMonitoredScopeStart = new EventDescriptor(1, 14, 0, 5, 0, 1, 4L);

		// Token: 0x0400AA59 RID: 43609
		public static EventDescriptor SPMonitoredScopeStop = new EventDescriptor(2, 14, 0, 5, 0, 1, 8L);

		// Token: 0x0400AA5A RID: 43610
		public static EventDescriptor SPDiagnosticsData = new EventDescriptor(3, 14, 0, 5, 0, 1, 16L);
	}
}

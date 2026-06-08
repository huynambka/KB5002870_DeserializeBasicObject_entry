using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027B1 RID: 10161
	internal enum SqlserverHadrWsfcChangeNotifierStatus
	{
		// Token: 0x0400FAA6 RID: 64166
		Starting,
		// Token: 0x0400FAA7 RID: 64167
		WaitingForClusterAvailability,
		// Token: 0x0400FAA8 RID: 64168
		WaitingForNodeAvailability,
		// Token: 0x0400FAA9 RID: 64169
		WaitingForNodeOnline,
		// Token: 0x0400FAAA RID: 64170
		Running,
		// Token: 0x0400FAAB RID: 64171
		WaitingForEvent,
		// Token: 0x0400FAAC RID: 64172
		Stopping,
		// Token: 0x0400FAAD RID: 64173
		Stopped
	}
}

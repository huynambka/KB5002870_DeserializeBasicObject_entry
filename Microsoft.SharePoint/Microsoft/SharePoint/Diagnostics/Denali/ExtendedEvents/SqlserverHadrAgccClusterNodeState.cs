using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002791 RID: 10129
	internal enum SqlserverHadrAgccClusterNodeState
	{
		// Token: 0x0400F970 RID: 63856
		ClusterNodeDown = 1,
		// Token: 0x0400F971 RID: 63857
		ClusterNodeJoining = 3,
		// Token: 0x0400F972 RID: 63858
		ClusterNodePaused = 2,
		// Token: 0x0400F973 RID: 63859
		ClusterNodeStateUnknown = -1,
		// Token: 0x0400F974 RID: 63860
		ClusterNodeUp
	}
}

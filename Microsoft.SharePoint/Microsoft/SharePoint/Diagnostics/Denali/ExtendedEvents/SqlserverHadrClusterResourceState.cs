using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002794 RID: 10132
	internal enum SqlserverHadrClusterResourceState
	{
		// Token: 0x0400F98C RID: 63884
		ClusterResourceFailed = 4,
		// Token: 0x0400F98D RID: 63885
		ClusterResourceInherited = 0,
		// Token: 0x0400F98E RID: 63886
		ClusterResourceInitializing,
		// Token: 0x0400F98F RID: 63887
		ClusterResourceOffline = 3,
		// Token: 0x0400F990 RID: 63888
		ClusterResourceOfflinePending = 130,
		// Token: 0x0400F991 RID: 63889
		ClusterResourceOnline = 2,
		// Token: 0x0400F992 RID: 63890
		ClusterResourceOnlinePending = 129,
		// Token: 0x0400F993 RID: 63891
		ClusterResourcePending = 128,
		// Token: 0x0400F994 RID: 63892
		ClusterResourceStateUnknown = -1
	}
}

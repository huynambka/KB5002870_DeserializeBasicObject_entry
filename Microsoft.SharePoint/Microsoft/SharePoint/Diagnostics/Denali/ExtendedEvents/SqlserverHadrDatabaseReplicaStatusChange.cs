using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002798 RID: 10136
	internal enum SqlserverHadrDatabaseReplicaStatusChange
	{
		// Token: 0x0400F9AA RID: 63914
		RemoveForDisjoin,
		// Token: 0x0400F9AB RID: 63915
		RemoveForJoinError,
		// Token: 0x0400F9AC RID: 63916
		ResumeReplica = 7,
		// Token: 0x0400F9AD RID: 63917
		StartReplica = 2,
		// Token: 0x0400F9AE RID: 63918
		StartScan = 4,
		// Token: 0x0400F9AF RID: 63919
		StopReplica = 3,
		// Token: 0x0400F9B0 RID: 63920
		StopScan = 5,
		// Token: 0x0400F9B1 RID: 63921
		SuspendReplica
	}
}

using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002735 RID: 10037
	internal enum SqlserverAvailabilityReplicaState
	{
		// Token: 0x0400F66B RID: 63083
		COUNT = 6,
		// Token: 0x0400F66C RID: 63084
		NOTAVAILABLE = 5,
		// Token: 0x0400F66D RID: 63085
		PRIMARYNORMAL = 3,
		// Token: 0x0400F66E RID: 63086
		PRIMARYPENDING = 2,
		// Token: 0x0400F66F RID: 63087
		RESOLVINGNORMAL = 0,
		// Token: 0x0400F670 RID: 63088
		RESOLVINGPENDINGFAILOVER,
		// Token: 0x0400F671 RID: 63089
		SECONDARYNORMAL = 4
	}
}

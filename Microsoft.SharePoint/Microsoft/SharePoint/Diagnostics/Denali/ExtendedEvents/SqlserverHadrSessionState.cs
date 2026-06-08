using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027AA RID: 10154
	internal enum SqlserverHadrSessionState
	{
		// Token: 0x0400FA5A RID: 64090
		Configuring = 1,
		// Token: 0x0400FA5B RID: 64091
		Connected = 5,
		// Token: 0x0400FA5C RID: 64092
		Count = 7,
		// Token: 0x0400FA5D RID: 64093
		Destructing = 6,
		// Token: 0x0400FA5E RID: 64094
		Failure = 4,
		// Token: 0x0400FA5F RID: 64095
		FailurePendingSend = 3,
		// Token: 0x0400FA60 RID: 64096
		Timeout = 2,
		// Token: 0x0400FA61 RID: 64097
		Uninitialized = 0
	}
}

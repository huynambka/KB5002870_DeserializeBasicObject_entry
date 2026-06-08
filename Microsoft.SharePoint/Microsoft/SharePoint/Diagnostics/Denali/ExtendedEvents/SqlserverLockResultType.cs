using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027C8 RID: 10184
	internal enum SqlserverLockResultType
	{
		// Token: 0x0400FBF0 RID: 64496
		CANCEL = -2,
		// Token: 0x0400FBF1 RID: 64497
		DEADLOCK = -3,
		// Token: 0x0400FBF2 RID: 64498
		OK = 0,
		// Token: 0x0400FBF3 RID: 64499
		OKWAIT,
		// Token: 0x0400FBF4 RID: 64500
		RESULTSINDISTRIBUTEDMODE = -5,
		// Token: 0x0400FBF5 RID: 64501
		TIMEDOUT = -1,
		// Token: 0x0400FBF6 RID: 64502
		TMABORT = -4
	}
}

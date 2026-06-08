using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027C2 RID: 10178
	internal enum SqlserverLatchMode
	{
		// Token: 0x0400FBB1 RID: 64433
		DT = 5,
		// Token: 0x0400FBB2 RID: 64434
		EX = 4,
		// Token: 0x0400FBB3 RID: 64435
		KP = 1,
		// Token: 0x0400FBB4 RID: 64436
		LASTLATCH = 6,
		// Token: 0x0400FBB5 RID: 64437
		NL = 0,
		// Token: 0x0400FBB6 RID: 64438
		SH = 2,
		// Token: 0x0400FBB7 RID: 64439
		UP
	}
}

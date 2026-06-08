using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027DB RID: 10203
	internal enum SqlserverPageAllocatorType
	{
		// Token: 0x0400FE4E RID: 65102
		EMERGENCY = 2,
		// Token: 0x0400FE4F RID: 65103
		LARGEPAGE,
		// Token: 0x0400FE50 RID: 65104
		LAST = 5,
		// Token: 0x0400FE51 RID: 65105
		NONE = 0,
		// Token: 0x0400FE52 RID: 65106
		RESERVATION = 4,
		// Token: 0x0400FE53 RID: 65107
		SINGLE = 1
	}
}

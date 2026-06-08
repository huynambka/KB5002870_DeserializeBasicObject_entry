using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027DA RID: 10202
	internal enum SqlosPageAllocatorType
	{
		// Token: 0x0400FE47 RID: 65095
		EMERGENCY = 2,
		// Token: 0x0400FE48 RID: 65096
		LARGEPAGE,
		// Token: 0x0400FE49 RID: 65097
		LAST = 5,
		// Token: 0x0400FE4A RID: 65098
		NONE = 0,
		// Token: 0x0400FE4B RID: 65099
		RESERVATION = 4,
		// Token: 0x0400FE4C RID: 65100
		SINGLE = 1
	}
}

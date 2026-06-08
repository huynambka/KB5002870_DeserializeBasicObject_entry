using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027CF RID: 10191
	internal enum SqlosMemoryAllocationType
	{
		// Token: 0x0400FC7C RID: 64636
		VirtualReserve,
		// Token: 0x0400FC7D RID: 64637
		VirtualCommit,
		// Token: 0x0400FC7E RID: 64638
		PageAllocation,
		// Token: 0x0400FC7F RID: 64639
		ReservedPageAllocation,
		// Token: 0x0400FC80 RID: 64640
		BufferAllocation
	}
}

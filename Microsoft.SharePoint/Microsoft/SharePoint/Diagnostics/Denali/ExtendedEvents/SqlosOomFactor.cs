using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027D8 RID: 10200
	internal enum SqlosOomFactor
	{
		// Token: 0x0400FE35 RID: 65077
		AllocationPotential = 1,
		// Token: 0x0400FE36 RID: 65078
		BlockAllocator,
		// Token: 0x0400FE37 RID: 65079
		BufAllocator = 9,
		// Token: 0x0400FE38 RID: 65080
		EmergencyAllocator = 6,
		// Token: 0x0400FE39 RID: 65081
		EscapeTimeout = 3,
		// Token: 0x0400FE3A RID: 65082
		FailFast,
		// Token: 0x0400FE3B RID: 65083
		Fragment = 11,
		// Token: 0x0400FE3C RID: 65084
		InitDescriptor,
		// Token: 0x0400FE3D RID: 65085
		MemoryPool = 5,
		// Token: 0x0400FE3E RID: 65086
		QueryMemQueue = 10,
		// Token: 0x0400FE3F RID: 65087
		Simulated = 8,
		// Token: 0x0400FE40 RID: 65088
		Undefined = 0,
		// Token: 0x0400FE41 RID: 65089
		VirtualAlloc = 7
	}
}

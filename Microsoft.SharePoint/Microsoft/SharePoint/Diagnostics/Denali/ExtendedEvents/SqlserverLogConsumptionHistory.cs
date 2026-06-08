using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027CA RID: 10186
	internal enum SqlserverLogConsumptionHistory
	{
		// Token: 0x0400FBFB RID: 64507
		ComputedNextLogBlock = 8,
		// Token: 0x0400FBFC RID: 64508
		Constructed = 0,
		// Token: 0x0400FBFD RID: 64509
		DerefedCurrentLogBlock = 9,
		// Token: 0x0400FBFE RID: 64510
		GotNextBlock = 7,
		// Token: 0x0400FBFF RID: 64511
		HasSetFutureInterest = 4,
		// Token: 0x0400FC00 RID: 64512
		LockedLogBlock,
		// Token: 0x0400FC01 RID: 64513
		LogBlocksProcessed = 12,
		// Token: 0x0400FC02 RID: 64514
		LogConsumerClosed,
		// Token: 0x0400FC03 RID: 64515
		LogConsumerEndedScan = 3,
		// Token: 0x0400FC04 RID: 64516
		LogConsumerInited = 1,
		// Token: 0x0400FC05 RID: 64517
		LogConsumerReadAhead = 11,
		// Token: 0x0400FC06 RID: 64518
		LogConsumerStartedScan = 2,
		// Token: 0x0400FC07 RID: 64519
		RefedCurrentLogBlock = 10,
		// Token: 0x0400FC08 RID: 64520
		UnlockedLogBlock = 6
	}
}

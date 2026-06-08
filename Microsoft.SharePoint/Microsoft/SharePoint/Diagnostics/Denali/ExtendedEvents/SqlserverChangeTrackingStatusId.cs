using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002749 RID: 10057
	internal enum SqlserverChangeTrackingStatusId
	{
		// Token: 0x0400F70D RID: 63245
		CleanupStatusChange = 1,
		// Token: 0x0400F70E RID: 63246
		UpdateRetention,
		// Token: 0x0400F70F RID: 63247
		UpdateInvalidCleanup,
		// Token: 0x0400F710 RID: 63248
		UpdateHardenedCleanup,
		// Token: 0x0400F711 RID: 63249
		RowsCleanedUp,
		// Token: 0x0400F712 RID: 63250
		BeginTableCleanup,
		// Token: 0x0400F713 RID: 63251
		EndTableCleanup,
		// Token: 0x0400F714 RID: 63252
		AddChangeTrackDbToQueue,
		// Token: 0x0400F715 RID: 63253
		ProcessNewDatabase,
		// Token: 0x0400F716 RID: 63254
		StartChangeTrackingCleanup,
		// Token: 0x0400F717 RID: 63255
		StopChangeTrackingCleanup
	}
}

using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AA3 RID: 10915
	internal enum SqlserverChangeTrackingStatusId
	{
		// Token: 0x0401134B RID: 70475
		CleanupStatusChange = 1,
		// Token: 0x0401134C RID: 70476
		UpdateRetention,
		// Token: 0x0401134D RID: 70477
		UpdateInvalidCleanup,
		// Token: 0x0401134E RID: 70478
		UpdateHardenedCleanup,
		// Token: 0x0401134F RID: 70479
		RowsCleanedUp,
		// Token: 0x04011350 RID: 70480
		BeginTableCleanup,
		// Token: 0x04011351 RID: 70481
		EndTableCleanup,
		// Token: 0x04011352 RID: 70482
		AddChangeTrackDbToQueue,
		// Token: 0x04011353 RID: 70483
		ProcessNewDatabase,
		// Token: 0x04011354 RID: 70484
		StartChangeTrackingCleanup,
		// Token: 0x04011355 RID: 70485
		StopChangeTrackingCleanup
	}
}

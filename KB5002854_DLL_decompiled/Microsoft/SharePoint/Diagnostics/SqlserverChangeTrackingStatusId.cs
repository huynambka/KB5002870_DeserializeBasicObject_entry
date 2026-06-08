namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverChangeTrackingStatusId
{
	CleanupStatusChange = 1,
	UpdateRetention,
	UpdateInvalidCleanup,
	UpdateHardenedCleanup,
	RowsCleanedUp,
	BeginTableCleanup,
	EndTableCleanup,
	AddChangeTrackDbToQueue,
	ProcessNewDatabase,
	StartChangeTrackingCleanup,
	StopChangeTrackingCleanup
}

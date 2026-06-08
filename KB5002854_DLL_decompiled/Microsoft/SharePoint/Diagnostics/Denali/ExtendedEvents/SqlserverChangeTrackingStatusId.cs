namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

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

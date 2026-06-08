namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverOibLobCleanupResult
{
	CleanupLockAcquireFailed = 0,
	CleanupDataMismatch = 1,
	CleanupBatchComplete = 2,
	CleanupFinished = 4
}

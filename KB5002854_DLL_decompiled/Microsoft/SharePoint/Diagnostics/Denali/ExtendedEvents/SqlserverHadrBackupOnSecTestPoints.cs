namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrBackupOnSecTestPoints
{
	TestPointBackupFileClosed = 4,
	TestPointBeforeCommitOnPrimary = 5,
	TestPointBeforeLockRelease = 6,
	TestPointInitInfoSentFromPrimary = 2,
	TestPointLast = 8,
	TestPointLockTakenOnPrimary = 1,
	TestPointLockTakenOnSecondary = 3,
	TestPointNULL = 0,
	TestPointWithinDataBackup = 7
}

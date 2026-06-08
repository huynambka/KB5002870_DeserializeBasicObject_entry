namespace Microsoft.SharePoint.Administration;

public enum SPMigrateEntityCallbackResult
{
	Failure,
	Success,
	AlreadyMigrated,
	Skipped,
	FailureInvalidContext,
	FailureCorruptEntityData,
	UnmigratedUnhandledEntityData,
	UnmigratedNotInSourceFormat,
	UnmigratedIgnored
}

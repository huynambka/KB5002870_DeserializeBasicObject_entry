namespace Microsoft.Office.Access.Services;

internal enum DatabaseStorageState
{
	Undefined,
	ExcludedFromArchiving,
	Active,
	Cold,
	Archiving,
	Deleting,
	Archived,
	Restoring,
	Restored,
	NonArchivableAppType,
	ExternalConnectivityEnabled,
	ArchivalSizeLimitExceeded
}

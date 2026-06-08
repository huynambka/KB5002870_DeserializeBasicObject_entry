using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
public enum SPAppDatabaseStorageState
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

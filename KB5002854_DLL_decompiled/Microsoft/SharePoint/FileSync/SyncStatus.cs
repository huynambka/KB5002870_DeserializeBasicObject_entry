namespace Microsoft.SharePoint.FileSync;

internal enum SyncStatus
{
	NotSet,
	NoChanges,
	FullData,
	Incremental,
	ResyncNeeded
}

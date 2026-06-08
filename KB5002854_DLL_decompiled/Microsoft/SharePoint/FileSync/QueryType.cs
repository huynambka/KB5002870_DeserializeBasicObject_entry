namespace Microsoft.SharePoint.FileSync;

internal enum QueryType
{
	NotSet,
	RecordQuery,
	ChangesQuery,
	FullEnumerationQuery,
	UnsupportedSyncTokenEnumerationQuery,
	FoldersOnly
}

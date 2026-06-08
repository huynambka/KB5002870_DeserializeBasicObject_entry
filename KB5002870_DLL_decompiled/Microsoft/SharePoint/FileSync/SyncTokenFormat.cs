namespace Microsoft.SharePoint.FileSync;

internal enum SyncTokenFormat
{
	Unknown,
	NoToken,
	ChangeTokenOnly,
	SPQuery,
	SPChangeQuery
}

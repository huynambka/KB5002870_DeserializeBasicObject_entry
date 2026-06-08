namespace Microsoft.SharePoint.FileSync;

internal enum QuotaState
{
	NotSet,
	Normal,
	Nearing,
	Exceeded,
	Unknown
}

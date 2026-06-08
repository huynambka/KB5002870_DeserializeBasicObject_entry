namespace Microsoft.SharePoint.FileSync;

internal enum ResyncNeededType
{
	NotSet,
	Reupload,
	DifferentialUpload,
	ResetReupload
}

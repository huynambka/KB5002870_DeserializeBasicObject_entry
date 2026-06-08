namespace Microsoft.Office.Web.Common;

public enum FileCollectionResult
{
	None,
	Success,
	CachedStateNotFound,
	TargetFolderNotFound,
	FileNotFound,
	IOErrorFound,
	GeneralFileCollectionError,
	Max
}

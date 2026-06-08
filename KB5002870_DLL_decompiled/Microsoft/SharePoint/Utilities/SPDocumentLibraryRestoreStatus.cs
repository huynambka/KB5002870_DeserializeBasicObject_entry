namespace Microsoft.SharePoint.Utilities;

internal enum SPDocumentLibraryRestoreStatus
{
	None,
	Succeeded,
	Failed,
	Noop,
	NoModificationFound,
	NoVersionFound,
	FileCheckedOut,
	NoAttempt,
	ItemNotFound
}

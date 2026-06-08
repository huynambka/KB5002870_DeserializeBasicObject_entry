namespace Microsoft.Office.Web.Common.WebService;

public enum CommonOperationResult
{
	Unknown = -1,
	Success,
	RenameInvalidFileName,
	RenameInCoauthNotSupported,
	RenameNotSupportedInViewMode,
	PermissionDenied,
	ServerCommunicationFailure,
	FileNameTooLong
}

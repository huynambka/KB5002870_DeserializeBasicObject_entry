namespace Microsoft.SharePoint;

public enum IngestionTaskErrorCode
{
	None,
	Unknown,
	MailboxDoesNotExist,
	MailboxIsNotArchive,
	BlobDoesNotExist,
	AuthenticationError,
	FlightNotActive,
	RBACError,
	TooManyBadItemsPermanentException,
	MRSUnknownError,
	ErrorCreatingSharePointJob
}

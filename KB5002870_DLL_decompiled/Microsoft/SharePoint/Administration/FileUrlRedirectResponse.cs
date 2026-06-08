namespace Microsoft.SharePoint.Administration;

internal enum FileUrlRedirectResponse
{
	Success,
	Concurrent,
	Fail,
	FileNotFound,
	FileNameInvalid,
	FileUrlRedirectManagerDisabled,
	NoInput,
	NoWebResponse,
	ParseXMLFail,
	InvalidProofKeyInput,
	ProofKeysError,
	UrlInvalid,
	WOPIApplicationConflict,
	WOPIApplicationNotExist,
	WebRequestNotFound,
	WebRequestUnauthorized
}

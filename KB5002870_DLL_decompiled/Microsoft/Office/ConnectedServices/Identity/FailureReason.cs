namespace Microsoft.Office.ConnectedServices.Identity;

public enum FailureReason
{
	None,
	AppTicketValidationNeeded,
	CertificateOrPolicyMismatch,
	Expired,
	InvalidAudience,
	InvalidIssuer,
	InvalidProxySiteId,
	InvalidSiteId,
	InvalidTokenType,
	MissingClaim,
	MissingCookieOrToken,
	MissingProvider,
	NotAllowed,
	ProviderMismatch,
	SignInRequested,
	ScopeMismatch,
	TokenNotRecognized,
	Unknown,
	UpnMismatch,
	Validation,
	ValidationParameterDelegateIsNull,
	ValidationParameterRetrieval
}

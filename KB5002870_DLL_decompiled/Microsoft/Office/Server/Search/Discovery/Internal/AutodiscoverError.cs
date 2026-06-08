namespace Microsoft.Office.Server.Search.Discovery.Internal;

public enum AutodiscoverError
{
	NoError,
	ExchangeClientNotAvailable,
	UnsupportedVersion,
	InvalidUser,
	UnauthorizedUser,
	ServerBusy,
	UrlNotAvailable,
	OAuthNotSupported,
	OAuthException,
	InvalidAutodiscoverDomain,
	UnknownError
}

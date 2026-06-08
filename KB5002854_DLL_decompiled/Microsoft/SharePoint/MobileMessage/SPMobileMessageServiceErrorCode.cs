namespace Microsoft.SharePoint.MobileMessage;

public enum SPMobileMessageServiceErrorCode
{
	Success,
	WebConnectFailure,
	WebMessageLengthLimitExceeded,
	WebNameResolutionFailure,
	WebProtocolError,
	WebProxyNameResolutionFailure,
	WebReceiveFailure,
	WebRequestProhibitedByProxy,
	WebSecureChannelFailure,
	WebSendFailure,
	WebTimeout,
	WebTrustFailure,
	SoapVersionMismatchFault,
	SoapMustUnderstandFault,
	SoapClientFault,
	SoapServerFault,
	UnknownError,
	InvalidResponse
}

namespace Microsoft.Vroom.Helpers;

public static class ErrorCodes
{
	public static ErrorCode TagNotFoundInSpoGraph = new ErrorCode("TagNotFoundInSpoGraph");

	public static ErrorCode NoSharePointUrl = new ErrorCode("NoSharePointUrl");

	public static ErrorCode TaskCancelled = new ErrorCode("TaskCancelled");

	public static ErrorCode MailboxLocationMissing = new ErrorCode("MailboxLocationMissing");

	public static ErrorCode SecurityTokenException = new ErrorCode("SecurityTokenException");

	public static ErrorCode ClientTypeNotAllowed = new ErrorCode("ClientTypeNotAllowed");

	public static ErrorCode ClientTypeUnknown = new ErrorCode("ClientTypeUnknown");

	public static ErrorCode SecurityTokenExpired = new ErrorCode("SecurityTokenExpired");

	public static ErrorCode InvalidXAnchorMailboxHint = new ErrorCode("InvalidXAnchorMailboxHint");

	public static ErrorCode ResolvingCallsForUserAndGroupFailed = new ErrorCode("ResolvingCallsForUserAndGroupFailed");

	public static ErrorCode ResolvingCallForUserFailed = new ErrorCode("ResolvingCallForUserFailed");

	public static ErrorCode ResolvingCallForGroupFailed = new ErrorCode("ResolvingCallForGroupFailed");

	public static ErrorCode UserNotResolved = new ErrorCode("UserNotResolved");

	public static ErrorCode GroupNotResolved = new ErrorCode("GroupNotResolved");

	public static ErrorCode SmtpAndAadIdMissing = new ErrorCode("SmtpAndAadIdMissing");

	public static ErrorCode InvalidSmtp = new ErrorCode("InvalidSmtp");

	public static ErrorCode InvalidAadObjectId = new ErrorCode("InvalidAadObjectId");

	public static ErrorCode InvalidOlsPersonaId = new ErrorCode("InvalidOlsPersonaId");

	public static ErrorCode InvalidRoute = new ErrorCode("InvalidRoute");

	public static ErrorCode ResolveAadUserCalledForConsumerUser = new ErrorCode("ResolveAadUserCalledForConsumerUser");

	public static ErrorCode LtiFromUnallowedClient = new ErrorCode("LtiFromUnallowedClient");

	public static ErrorCode MetaServerUrlMissing = new ErrorCode("MetaServerUrlMissing");

	public static ErrorCode TargetObjectNotFound = new ErrorCode("TargetObjectNotFound");
}

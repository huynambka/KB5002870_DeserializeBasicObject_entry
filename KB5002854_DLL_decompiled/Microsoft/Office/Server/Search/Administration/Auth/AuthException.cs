using System;
using Microsoft.Ceres.CoreServices.Services.Logging;

namespace Microsoft.Office.Server.Search.Administration.Auth;

public class AuthException : Exception
{
	public enum AuthenticationFailureReason
	{
		InvalidLifetime,
		InvalidToken,
		InvalidSignature,
		UnknownFailure,
		InvalidOAuthTokenException,
		InvalidIdentity
	}

	private readonly string loggableMessage;

	private readonly Exception originalException;

	public AuthenticationFailureReason Reason { get; private set; }

	private AuthException(AuthenticationFailureReason reason, string loggableMessage, Exception originalException)
	{
		this.loggableMessage = loggableMessage;
		this.originalException = originalException;
		Reason = reason;
	}

	public static AuthException WithLoggableMessage(AuthenticationFailureReason reason, string message, Exception originalException = null)
	{
		return new AuthException(reason, message, originalException);
	}

	public static AuthException Create(AuthenticationFailureReason reason, Exception originalException)
	{
		return new AuthException(reason, null, originalException);
	}

	public string GetLoggableMessage()
	{
		return $"Authentication Failed: {Reason}: {loggableMessage}, exceptionInfo = {Logs.ExceptionInfo(originalException)}";
	}
}

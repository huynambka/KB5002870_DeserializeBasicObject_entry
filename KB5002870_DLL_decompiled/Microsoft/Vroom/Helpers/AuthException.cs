using System;
using System.Net;

namespace Microsoft.Vroom.Helpers;

[Serializable]
public sealed class AuthException : AnalyticsException
{
	public AuthException(ErrorCode errorCode, string message = null)
		: base(HttpStatusCode.Unauthorized, errorCode, message)
	{
	}

	public AuthException(Exception exception)
		: base(HttpStatusCode.Unauthorized, new ErrorCode(exception), exception.Message)
	{
	}
}

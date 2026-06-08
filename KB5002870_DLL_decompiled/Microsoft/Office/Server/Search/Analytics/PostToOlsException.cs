using System;
using System.Net;

namespace Microsoft.Office.Server.Search.Analytics;

[Serializable]
internal class PostToOlsException : Exception
{
	internal const string ExceptionMessageFormat = "Response status code does not indicate success: {0}";

	internal HttpStatusCode StatusCode;

	internal OlsDebuggingInfo OlsDebugInfo;

	internal PostToOlsException(HttpStatusCode statusCode, OlsDebuggingInfo olsDebugInfo)
		: base($"Response status code does not indicate success: {statusCode}")
	{
		StatusCode = statusCode;
		OlsDebugInfo = olsDebugInfo;
	}
}

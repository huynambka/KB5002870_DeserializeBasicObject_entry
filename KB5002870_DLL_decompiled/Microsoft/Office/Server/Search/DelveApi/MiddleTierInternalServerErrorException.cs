using System.Net;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi;

internal sealed class MiddleTierInternalServerErrorException : MiddleTierException
{
	public MiddleTierInternalServerErrorException(DelveApiErrorCode errorCode, bool expectedError, string message, params object[] args)
		: base(errorCode, MiddleTierException.SafeFormat(message, args), HttpStatusCode.InternalServerError, expectedError)
	{
	}

	public MiddleTierInternalServerErrorException(DelveApiErrorCode errorCode, string message, params object[] args)
		: base(errorCode, MiddleTierException.SafeFormat(message, args), HttpStatusCode.InternalServerError)
	{
	}
}

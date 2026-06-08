using System.Net;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi;

internal class MiddleTierBadRequestException : MiddleTierException
{
	public MiddleTierBadRequestException(DelveApiErrorCode errorCode, string message, params object[] args)
		: base(errorCode, MiddleTierException.SafeFormat(message, args), HttpStatusCode.BadRequest, expectedError: true)
	{
	}
}

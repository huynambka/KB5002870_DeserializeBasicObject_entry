using System.Net;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi;

internal sealed class MiddleTierNotFoundException : MiddleTierException
{
	public MiddleTierNotFoundException(DelveApiErrorCode errorCode, string message)
		: base(errorCode, message, HttpStatusCode.NotFound, expectedError: true)
	{
	}
}

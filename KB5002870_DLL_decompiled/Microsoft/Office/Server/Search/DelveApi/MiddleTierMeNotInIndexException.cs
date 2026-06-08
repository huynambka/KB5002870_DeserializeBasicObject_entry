using System.Net;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi;

internal sealed class MiddleTierMeNotInIndexException : MiddleTierException
{
	public MiddleTierMeNotInIndexException()
		: base(DelveApiErrorCode.UserNotInIndex, "Current user not found in the index.", HttpStatusCode.NotFound, expectedError: true)
	{
	}
}

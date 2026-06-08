using System.Net;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi;

internal sealed class AadUnexpectedException : MiddleTierException
{
	public AadUnexpectedException()
		: base(DelveApiErrorCode.DelveEnabledAadGraphAuthFailed, "AAD query failed with unauthorized response", HttpStatusCode.InternalServerError)
	{
	}
}

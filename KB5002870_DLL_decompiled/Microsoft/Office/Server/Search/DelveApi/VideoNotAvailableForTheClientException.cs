using System.Net;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi;

internal sealed class VideoNotAvailableForTheClientException : MiddleTierException
{
	public VideoNotAvailableForTheClientException()
		: base(DelveApiErrorCode.VideoNotAvailableForTheClient, "Video is not available for the client", HttpStatusCode.NotFound, expectedError: true)
	{
	}
}

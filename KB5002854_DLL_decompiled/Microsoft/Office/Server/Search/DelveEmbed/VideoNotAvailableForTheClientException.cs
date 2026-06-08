using System.Net;

namespace Microsoft.Office.Server.Search.DelveEmbed;

internal sealed class VideoNotAvailableForTheClientException : DelveEmbedException
{
	public VideoNotAvailableForTheClientException()
		: base(DelveEmbedErrorCode.VideoNotAvailableForTheClient, "Video is not available for the client", HttpStatusCode.NotFound)
	{
	}
}

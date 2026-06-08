using System.Net;

namespace Microsoft.Office.Server.Search.DelveEmbed;

internal class DelveEmbedBadRequestException : DelveEmbedException
{
	public DelveEmbedBadRequestException(DelveEmbedErrorCode errorCode, string message)
		: base(errorCode, message, HttpStatusCode.BadRequest)
	{
	}
}

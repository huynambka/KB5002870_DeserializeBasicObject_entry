using System.Net;

namespace Microsoft.Office.Server.Search.DelveEmbed;

internal sealed class DelveEmbedInternalServerErrorException : DelveEmbedException
{
	public DelveEmbedInternalServerErrorException(DelveEmbedErrorCode errorCode, string message)
		: base(errorCode, message, HttpStatusCode.InternalServerError)
	{
	}
}

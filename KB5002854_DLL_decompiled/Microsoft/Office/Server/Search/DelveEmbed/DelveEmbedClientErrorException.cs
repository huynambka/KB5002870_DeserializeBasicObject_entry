using System.Net;

namespace Microsoft.Office.Server.Search.DelveEmbed;

internal sealed class DelveEmbedClientErrorException : DelveEmbedException
{
	public DelveEmbedClientErrorException(DelveEmbedErrorCode errorCode, string message)
		: base(errorCode, message, HttpStatusCode.NotAcceptable)
	{
	}
}

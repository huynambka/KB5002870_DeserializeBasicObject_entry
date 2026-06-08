using System.Net;

namespace Microsoft.Office.Server.Search.DelveEmbed;

internal sealed class DelveEmbedNotFoundException : DelveEmbedException
{
	public DelveEmbedNotFoundException(DelveEmbedErrorCode errorCode, string message)
		: base(errorCode, message, HttpStatusCode.NotFound)
	{
	}
}

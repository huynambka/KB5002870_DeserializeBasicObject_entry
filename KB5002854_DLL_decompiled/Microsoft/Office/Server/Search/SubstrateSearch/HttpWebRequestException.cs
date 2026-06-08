using System;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class HttpWebRequestException : SubstrateSearchException
{
	public HttpWebRequestException(string message, Exception inner)
		: base(message, inner)
	{
	}
}

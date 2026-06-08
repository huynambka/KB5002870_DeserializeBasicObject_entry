using System;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class ResponseMapperUnableToParseResponseException : SubstrateSearchException
{
	public ResponseMapperUnableToParseResponseException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}

using System;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class SubstrateSearchException : Exception
{
	public SubstrateSearchException(string message)
		: base(message)
	{
	}

	public SubstrateSearchException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class QueryTimeoutException : SubstrateSearchException
{
	public QueryTimeoutException(string message)
		: base(message)
	{
	}
}
